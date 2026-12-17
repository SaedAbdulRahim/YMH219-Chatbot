using System.Text.Json;
using YMH219Chatbot.Models;

namespace YMH219Chatbot.Services;

/// <summary>
/// İsteğe bağlı yerel yapılandırma dosyasından (git dışı) ve ortam değişkenlerinden
/// varsayılan LLM ayarlarını güvenli biçimde yükler.
/// </summary>
public static class AyarYukleyici
{
    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Uygulama başlangıcı için ayarları oluşturur; gizli anahtarları kaynak kod yerine
    /// yerel config veya ortam değişkenlerinden okur.
    /// </summary>
    public static LlmAyarlari VarsayilanAyarlariYukle()
    {
        var ayarlar = new LlmAyarlari();

        string yerelAyarYolu = Path.Combine(AppContext.BaseDirectory, "appsettings.Local.json");
        if (File.Exists(yerelAyarYolu))
        {
            try
            {
                string json = File.ReadAllText(yerelAyarYolu);
                YerelAyarDto? dto = JsonSerializer.Deserialize<YerelAyarDto>(json, JsonAyarlari);
                if (dto is not null)
                {
                    if (Enum.TryParse<LlmSaglayiciTuru>(dto.Saglayici, ignoreCase: true, out var saglayici))
                    {
                        ayarlar.Saglayici = saglayici;
                    }

                    if (!string.IsNullOrWhiteSpace(dto.ApiUrl))
                    {
                        ayarlar.ApiUrl = dto.ApiUrl.Trim();
                    }

                    if (!string.IsNullOrWhiteSpace(dto.Model))
                    {
                        ayarlar.Model = dto.Model.Trim();
                    }

                    if (!string.IsNullOrWhiteSpace(dto.ApiAnahtari))
                    {
                        ayarlar.ApiAnahtari = dto.ApiAnahtari.Trim();
                    }

                    if (!string.IsNullOrWhiteSpace(dto.SistemTalimati))
                    {
                        ayarlar.SistemTalimati = dto.SistemTalimati.Trim();
                    }

                    if (dto.ZamanAsimiSaniye is > 0)
                    {
                        ayarlar.ZamanAsimiSaniye = dto.ZamanAsimiSaniye.Value;
                    }
                }
            }
            catch
            {
                // Bozuk yerel ayar dosyası uygulama açılışını engellememelidir.
            }
        }

        string? ollamaHost = Environment.GetEnvironmentVariable("OLLAMA_HOST");
        if (!string.IsNullOrWhiteSpace(ollamaHost) && ayarlar.Saglayici == LlmSaglayiciTuru.Ollama)
        {
            string temizHost = ollamaHost.Trim().TrimEnd('/');
            if (!temizHost.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !temizHost.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                temizHost = "http://" + temizHost;
            }

            ayarlar.ApiUrl = $"{temizHost}/api/chat";
        }

        if (string.IsNullOrWhiteSpace(ayarlar.ApiAnahtari))
        {
            ayarlar.ApiAnahtari =
                Environment.GetEnvironmentVariable("LLM_API_KEY")
                ?? Environment.GetEnvironmentVariable("GROQ_API_KEY")
                ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY")
                ?? string.Empty;
        }

        return ayarlar;
    }

    private sealed class YerelAyarDto
    {
        public string? Saglayici { get; set; }
        public string? ApiUrl { get; set; }
        public string? Model { get; set; }
        public string? ApiAnahtari { get; set; }
        public string? SistemTalimati { get; set; }
        public int? ZamanAsimiSaniye { get; set; }
    }
}
