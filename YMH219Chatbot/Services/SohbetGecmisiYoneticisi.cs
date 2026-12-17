using System.Text;
using System.Text.Json;
using YMH219Chatbot.Models;

namespace YMH219Chatbot.Services;

/// <summary>
/// Oturum içi sohbet geçmişini koleksiyon olarak yöneten ve JSON/TXT dosya işlemlerini yürüten sınıf.
/// </summary>
public sealed class SohbetGecmisiYoneticisi
{
    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly List<SohbetMesaji> _mesajlar = [];

    /// <summary>
    /// Geçmişteki tüm mesajların salt okunur listesi.
    /// </summary>
    public IReadOnlyList<SohbetMesaji> Mesajlar => _mesajlar.AsReadOnly();

    /// <summary>
    /// Geçmişteki toplam mesaj sayısı.
    /// </summary>
    public int MesajSayisi => _mesajlar.Count;

    /// <summary>
    /// Yeni bir mesajı konuşma geçmişine ekler.
    /// </summary>
    public void MesajEkle(SohbetMesaji mesaj)
    {
        ArgumentNullException.ThrowIfNull(mesaj);
        _mesajlar.Add(mesaj);
    }

    /// <summary>
    /// Oturumdaki tüm sohbet geçmişini temizler.
    /// </summary>
    public void Temizle()
    {
        _mesajlar.Clear();
    }

    /// <summary>
    /// Konuşma geçmişini JSON dosyası olarak diske kaydeder.
    /// </summary>
    public void JsonOlarakKaydet(string dosyaYolu)
    {
        if (string.IsNullOrWhiteSpace(dosyaYolu))
        {
            throw new ArgumentException("Geçerli bir dosya yolu belirtilmelidir.", nameof(dosyaYolu));
        }

        string json = JsonSerializer.Serialize(_mesajlar, JsonAyarlari);
        File.WriteAllText(dosyaYolu, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    /// <summary>
    /// Daha önce kaydedilmiş JSON sohbet dosyasını okur ve mevcut geçmişi günceller.
    /// </summary>
    public IReadOnlyList<SohbetMesaji> JsonOlarakYukle(string dosyaYolu)
    {
        if (string.IsNullOrWhiteSpace(dosyaYolu) || !File.Exists(dosyaYolu))
        {
            throw new ChatHatasiException("Seçilen sohbet geçmişi dosyası bulunamadı.");
        }

        try
        {
            string json = File.ReadAllText(dosyaYolu, Encoding.UTF8);
            List<SohbetMesaji>? yuklenen = JsonSerializer.Deserialize<List<SohbetMesaji>>(json, JsonAyarlari);
            if (yuklenen is null)
            {
                throw new ChatHatasiException("Sohbet dosyası boş veya geçersiz formatta.");
            }

            _mesajlar.Clear();
            foreach (SohbetMesaji mesaj in yuklenen)
            {
                if (!string.IsNullOrWhiteSpace(mesaj.Icerik) && !string.IsNullOrWhiteSpace(mesaj.Rol))
                {
                    _mesajlar.Add(mesaj);
                }
            }

            return Mesajlar;
        }
        catch (JsonException ex)
        {
            throw new ChatHatasiException("Seçilen dosya geçerli bir sohbet JSON dosyası değil.", ex);
        }
        catch (IOException ex)
        {
            throw new ChatHatasiException($"Sohbet dosyası okunurken hata oluştu: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Konuşma geçmişini okunabilir düz metin (.txt) dosyası olarak kaydeder.
    /// </summary>
    public void MetinOlarakKaydet(string dosyaYolu)
    {
        if (string.IsNullOrWhiteSpace(dosyaYolu))
        {
            throw new ArgumentException("Geçerli bir dosya yolu belirtilmelidir.", nameof(dosyaYolu));
        }

        var sb = new StringBuilder();
        sb.AppendLine("YMH219 - LLM Sohbet Botu Konuşma Geçmişi");
        sb.AppendLine($"Oluşturma Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        sb.AppendLine(new string('=', 60));
        sb.AppendLine();

        foreach (SohbetMesaji mesaj in _mesajlar)
        {
            string etiket = string.Equals(mesaj.Rol, "user", StringComparison.OrdinalIgnoreCase)
                ? "Sen"
                : string.IsNullOrWhiteSpace(mesaj.ModelAdi)
                    ? "Asistan"
                    : $"Asistan ({mesaj.ModelAdi})";

            sb.AppendLine($"[{mesaj.ZamanDamgasi:dd.MM.yyyy HH:mm:ss}] {etiket}:");
            sb.AppendLine(mesaj.Icerik);
            sb.AppendLine(new string('-', 40));
        }

        File.WriteAllText(dosyaYolu, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }
}
