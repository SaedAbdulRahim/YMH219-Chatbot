using System.Text.Json.Serialization;

namespace YMH219Chatbot.Models;

/// <summary>
/// Sohbet geçmişindeki tek bir kullanıcı veya asistan mesajını temsil eder.
/// </summary>
public sealed class SohbetMesaji
{
    /// <summary>
    /// Mesajı gönderen rol ("system", "user" veya "assistant").
    /// </summary>
    [JsonPropertyName("rol")]
    public string Rol { get; set; } = "user";

    /// <summary>
    /// Mesajın metin içeriği.
    /// </summary>
    [JsonPropertyName("icerik")]
    public string Icerik { get; set; } = string.Empty;

    /// <summary>
    /// Mesajın oluşturulduğu yerel tarih ve saat.
    /// </summary>
    [JsonPropertyName("zamanDamgasi")]
    public DateTime ZamanDamgasi { get; set; } = DateTime.Now;

    /// <summary>
    /// Yanıtı üreten modelin adı (yalnızca asistan mesajları için doldurulur).
    /// </summary>
    [JsonPropertyName("modelAdi")]
    public string? ModelAdi { get; set; }

    /// <summary>
    /// JSON serileştirme için parametresiz kurucu.
    /// </summary>
    public SohbetMesaji()
    {
    }

    /// <summary>
    /// Belirtilen rol ve içerikle yeni bir sohbet mesajı oluşturur.
    /// </summary>
    public SohbetMesaji(string rol, string icerik, string? modelAdi = null)
    {
        Rol = rol;
        Icerik = icerik;
        ZamanDamgasi = DateTime.Now;
        ModelAdi = modelAdi;
    }
}
