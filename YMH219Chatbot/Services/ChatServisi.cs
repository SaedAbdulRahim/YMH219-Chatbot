using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using YMH219Chatbot.Models;

namespace YMH219Chatbot.Services;

/// <summary>
/// <see cref="HttpClient"/> ve <see cref="System.Text.Json"/> kullanarak yerel (Ollama) veya
/// OpenAI uyumlu bulut LLM API'leriyle asenkron iletişim kuran servis sınıfı.
/// </summary>
public sealed class ChatServisi : IChatServisi, IDisposable
{
    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly bool _httpClientSahibi;

    /// <summary>
    /// Varsayılan <see cref="HttpClient"/> örneği ile servisi başlatır.
    /// </summary>
    public ChatServisi() : this(new HttpClient(), httpClientSahibi: true)
    {
    }

    /// <summary>
    /// Test ve bağımlılık enjeksiyonu için dışarıdan <see cref="HttpClient"/> kabul eden kurucu.
    /// </summary>
    public ChatServisi(HttpClient httpClient, bool httpClientSahibi = false)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _httpClientSahibi = httpClientSahibi;
        _httpClient.Timeout = Timeout.InfiniteTimeSpan;
    }

    /// <inheritdoc />
    public async Task<SohbetYaniti> MesajGonderAsync(
        IReadOnlyList<SohbetMesaji> gecmis,
        string yeniMesaj,
        LlmAyarlari ayarlar,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(gecmis);
        ArgumentNullException.ThrowIfNull(ayarlar);

        if (string.IsNullOrWhiteSpace(yeniMesaj))
        {
            throw new ChatHatasiException("Lütfen göndermek için bir mesaj yazın.");
        }

        Uri endpoint = DogrulaVeUriOlustur(ayarlar.ApiUrl);

        if (string.IsNullOrWhiteSpace(ayarlar.Model))
        {
            throw new ChatHatasiException("Lütfen kullanılacak bir model adı seçin veya yazın.");
        }

        if (ayarlar.Saglayici == LlmSaglayiciTuru.OpenAiUyumlu &&
            string.IsNullOrWhiteSpace(ayarlar.ApiAnahtari))
        {
            throw new ChatHatasiException(
                "Bulut API seçiliyken geçerli bir API anahtarı girilmelidir. " +
                "Yerel ve ücretsiz kullanım için Ollama sağlayıcısını seçebilirsiniz.");
        }

        var tamMesajListesi = MesajListesiniHazirla(gecmis, yeniMesaj.Trim(), ayarlar.SistemTalimati);
        string govdeJson = IstekGovdesiOlustur(ayarlar.Saglayici, ayarlar.Model.Trim(), tamMesajListesi);

        using var istek = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = new StringContent(govdeJson, Encoding.UTF8, "application/json")
        };

        if (ayarlar.Saglayici == LlmSaglayiciTuru.OpenAiUyumlu)
        {
            istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ayarlar.ApiAnahtari.Trim());
        }

        int zamanAsimi = Math.Clamp(ayarlar.ZamanAsimiSaniye, 5, 300);
        using var zamanAsimiCts = new CancellationTokenSource(TimeSpan.FromSeconds(zamanAsimi));
        using var bagliCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, zamanAsimiCts.Token);

        var kronometre = Stopwatch.StartNew();

        try
        {
            using HttpResponseMessage yanit = await _httpClient
                .SendAsync(istek, HttpCompletionOption.ResponseHeadersRead, bagliCts.Token)
                .ConfigureAwait(false);

            string yanitMetni = await yanit.Content
                .ReadAsStringAsync(bagliCts.Token)
                .ConfigureAwait(false);

            kronometre.Stop();

            if (!yanit.IsSuccessStatusCode)
            {
                throw HttpHatasiOlustur(yanit.StatusCode, yanitMetni, ayarlar);
            }

            return YanitiCozumle(yanitMetni, ayarlar, kronometre.ElapsedMilliseconds);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw new ChatHatasiException("İstek kullanıcı tarafından iptal edildi.");
        }
        catch (OperationCanceledException ex)
        {
            throw new ChatHatasiException(
                $"LLM servisi {zamanAsimi} saniye içinde yanıt vermedi (zaman aşımı). " +
                "Model ilk kez yükleniyorsa daha küçük bir model seçebilir veya tekrar deneyebilirsiniz.",
                ex);
        }
        catch (HttpRequestException ex)
        {
            throw BaglantiHatasiOlustur(ayarlar, ex);
        }
        catch (JsonException ex)
        {
            throw new ChatHatasiException(
                "Servisten gelen JSON yanıtı çözümlenemedi. API adresinin doğru olduğundan emin olun.",
                ex);
        }
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<string>> ModelleriGetirAsync(
        LlmAyarlari ayarlar,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ayarlar);

        if (ayarlar.Saglayici == LlmSaglayiciTuru.OpenAiUyumlu)
        {
            return LlmAyarlari.VarsayilanOpenAiModelleri;
        }

        Uri chatUri = DogrulaVeUriOlustur(ayarlar.ApiUrl);
        Uri tagsUri = OllamaTagsUriOlustur(chatUri);

        using var zamanAsimiCts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        using var bagliCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, zamanAsimiCts.Token);

        try
        {
            using HttpResponseMessage yanit = await _httpClient
                .GetAsync(tagsUri, bagliCts.Token)
                .ConfigureAwait(false);

            string json = await yanit.Content.ReadAsStringAsync(bagliCts.Token).ConfigureAwait(false);

            if (!yanit.IsSuccessStatusCode)
            {
                throw HttpHatasiOlustur(yanit.StatusCode, json, ayarlar);
            }

            OllamaTagsResponse? tags = JsonSerializer.Deserialize<OllamaTagsResponse>(json, JsonAyarlari);
            List<string> modeller = tags?.Models?
                .Select(m => m.Name?.Trim())
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Cast<string>()
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList() ?? [];

            if (modeller.Count == 0)
            {
                throw new ChatHatasiException(
                    "Ollama çalışıyor ancak yüklü model bulunamadı. Terminalden 'ollama pull llama3.2' çalıştırın.");
            }

            return modeller;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw new ChatHatasiException("Model listeleme isteği iptal edildi.");
        }
        catch (OperationCanceledException ex)
        {
            throw new ChatHatasiException("Ollama model listesi alınırken zaman aşımı oluştu.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw BaglantiHatasiOlustur(ayarlar, ex);
        }
        catch (JsonException ex)
        {
            throw new ChatHatasiException("Ollama model listesi JSON formatı okunamadı.", ex);
        }
    }

    private static List<SohbetMesaji> MesajListesiniHazirla(
        IReadOnlyList<SohbetMesaji> gecmis,
        string yeniMesaj,
        string sistemTalimati)
    {
        var mesajlar = new List<SohbetMesaji>(gecmis.Count + 2);

        if (!string.IsNullOrWhiteSpace(sistemTalimati))
        {
            mesajlar.Add(new SohbetMesaji("system", sistemTalimati.Trim()));
        }

        foreach (SohbetMesaji mesaj in gecmis)
        {
            if (!string.IsNullOrWhiteSpace(mesaj.Icerik) &&
                !string.Equals(mesaj.Rol, "system", StringComparison.OrdinalIgnoreCase))
            {
                mesajlar.Add(mesaj);
            }
        }

        mesajlar.Add(new SohbetMesaji("user", yeniMesaj));
        return mesajlar;
    }

    private static string IstekGovdesiOlustur(
        LlmSaglayiciTuru saglayici,
        string model,
        IReadOnlyList<SohbetMesaji> mesajlar)
    {
        if (saglayici == LlmSaglayiciTuru.Ollama)
        {
            var istek = new OllamaChatRequest
            {
                Model = model,
                Stream = false,
                Messages = mesajlar.Select(m => new OllamaMessage
                {
                    Role = m.Rol,
                    Content = m.Icerik
                }).ToList()
            };

            return JsonSerializer.Serialize(istek, JsonAyarlari);
        }

        var openAiIstek = new OpenAiChatRequest
        {
            Model = model,
            Messages = mesajlar.Select(m => new OpenAiMessage
            {
                Role = m.Rol,
                Content = m.Icerik
            }).ToList()
        };

        return JsonSerializer.Serialize(openAiIstek, JsonAyarlari);
    }

    private static SohbetYaniti YanitiCozumle(string yanitMetni, LlmAyarlari ayarlar, long sureMs)
    {
        if (string.IsNullOrWhiteSpace(yanitMetni))
        {
            throw new ChatHatasiException("LLM servisi boş bir yanıt döndürdü.");
        }

        if (ayarlar.Saglayici == LlmSaglayiciTuru.Ollama)
        {
            OllamaChatResponse? ollamaYanit = JsonSerializer.Deserialize<OllamaChatResponse>(yanitMetni, JsonAyarlari);
            if (!string.IsNullOrWhiteSpace(ollamaYanit?.Error))
            {
                throw new ChatHatasiException($"Ollama hatası: {ollamaYanit.Error}");
            }

            string? icerik = ollamaYanit?.Message?.Content?.Trim();
            if (string.IsNullOrWhiteSpace(icerik))
            {
                throw new ChatHatasiException("Ollama yanıtında mesaj içeriği bulunamadı.");
            }

            return new SohbetYaniti
            {
                Icerik = icerik,
                ModelAdi = string.IsNullOrWhiteSpace(ollamaYanit?.Model) ? ayarlar.Model : ollamaYanit.Model,
                SureMs = sureMs,
                Saglayici = ayarlar.Saglayici
            };
        }

        OpenAiChatResponse? openAiYanit = JsonSerializer.Deserialize<OpenAiChatResponse>(yanitMetni, JsonAyarlari);
        if (!string.IsNullOrWhiteSpace(openAiYanit?.Error?.Message))
        {
            throw new ChatHatasiException($"API hatası: {openAiYanit.Error.Message}");
        }

        string? bulutIcerik = openAiYanit?.Choices?.FirstOrDefault()?.Message?.Content?.Trim();
        if (string.IsNullOrWhiteSpace(bulutIcerik))
        {
            throw new ChatHatasiException("API yanıtında geçerli bir asistan mesajı bulunamadı.");
        }

        return new SohbetYaniti
        {
            Icerik = bulutIcerik,
            ModelAdi = string.IsNullOrWhiteSpace(openAiYanit?.Model) ? ayarlar.Model : openAiYanit.Model,
            SureMs = sureMs,
            Saglayici = ayarlar.Saglayici
        };
    }

    private static Uri DogrulaVeUriOlustur(string apiUrl)
    {
        if (string.IsNullOrWhiteSpace(apiUrl) ||
            !Uri.TryCreate(apiUrl.Trim(), UriKind.Absolute, out Uri? uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ChatHatasiException(
                "Geçerli bir HTTP/HTTPS API adresi girin (ör. http://localhost:11434/api/chat).");
        }

        return uri;
    }

    private static Uri OllamaTagsUriOlustur(Uri chatUri)
    {
        var builder = new UriBuilder(chatUri)
        {
            Path = "/api/tags",
            Query = string.Empty
        };

        return builder.Uri;
    }

    private static ChatHatasiException HttpHatasiOlustur(
        HttpStatusCode durumKodu,
        string yanitMetni,
        LlmAyarlari ayarlar)
    {
        string? ayrintiliMesaj = HataDetayiAyikla(yanitMetni);
        string aciklama = durumKodu switch
        {
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                "API anahtarı geçersiz veya yetkisiz (401/403). Lütfen anahtarınızı kontrol edin.",
            HttpStatusCode.NotFound =>
                ayarlar.Saglayici == LlmSaglayiciTuru.Ollama
                    ? $"Model veya uç nokta bulunamadı (404). '{ayarlar.Model}' modeli yüklü değilse 'ollama pull {ayarlar.Model}' komutunu çalıştırın."
                    : "API uç noktası veya seçilen model bulunamadı (404). URL ve model adını kontrol edin.",
            HttpStatusCode.TooManyRequests =>
                "İstek sınırı aşıldı (429). Kısa bir süre bekleyip tekrar deneyin.",
            _ when (int)durumKodu >= 500 =>
                $"LLM sunucusunda iç hata oluştu ({(int)durumKodu}). Daha sonra tekrar deneyin.",
            _ =>
                $"LLM servisi beklenmeyen HTTP kodu döndürdü: {(int)durumKodu} ({durumKodu})."
        };

        if (!string.IsNullOrWhiteSpace(ayrintiliMesaj))
        {
            aciklama = $"{aciklama} Ayrıntı: {ayrintiliMesaj}";
        }

        return new ChatHatasiException(aciklama, durumKodu);
    }

    private static string? HataDetayiAyikla(string yanitMetni)
    {
        if (string.IsNullOrWhiteSpace(yanitMetni))
        {
            return null;
        }

        try
        {
            using JsonDocument doc = JsonDocument.Parse(yanitMetni);
            if (doc.RootElement.TryGetProperty("error", out JsonElement errorProp))
            {
                if (errorProp.ValueKind == JsonValueKind.String)
                {
                    return errorProp.GetString();
                }

                if (errorProp.ValueKind == JsonValueKind.Object &&
                    errorProp.TryGetProperty("message", out JsonElement msgProp))
                {
                    return msgProp.GetString();
                }
            }
        }
        catch (JsonException)
        {
            // JSON olmayan hata gövdesini yoksay.
        }

        return null;
    }

    private static ChatHatasiException BaglantiHatasiOlustur(LlmAyarlari ayarlar, HttpRequestException ex)
    {
        string mesaj = ayarlar.Saglayici == LlmSaglayiciTuru.Ollama
            ? $"Yerel Ollama servisine ({ayarlar.ApiUrl}) bağlanılamadı. Ollama'nın açık ve çalışır durumda olduğundan emin olun."
            : $"Bulut API servisine ({ayarlar.ApiUrl}) ulaşılamadı. İnternet bağlantınızı ve API adresini kontrol edin.";

        return new ChatHatasiException(mesaj, ex);
    }

    /// <summary>
    /// İç <see cref="HttpClient"/> nesnesini serbest bırakır.
    /// </summary>
    public void Dispose()
    {
        if (_httpClientSahibi)
        {
            _httpClient.Dispose();
        }
    }
}
