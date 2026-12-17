namespace YMH219Chatbot.Models;

/// <summary>
/// Sohbet botuna atanabilecek hazır sistem talimatı (rol) şablonunu temsil eder.
/// </summary>
public sealed class RolSablonu
{
    /// <summary>
    /// Rol şablonunun arayüzde görünen kısa adı.
    /// </summary>
    public string Ad { get; }

    /// <summary>
    /// Rolün amacını açıklayan kısa bilgi.
    /// </summary>
    public string Aciklama { get; }

    /// <summary>
    /// Modele gönderilecek sistem talimatı metni.
    /// </summary>
    public string SistemTalimati { get; }

    /// <summary>
    /// Yeni bir rol şablonu örneği oluşturur.
    /// </summary>
    public RolSablonu(string ad, string aciklama, string sistemTalimati)
    {
        Ad = ad;
        Aciklama = aciklama;
        SistemTalimati = sistemTalimati;
    }

    /// <inheritdoc />
    public override string ToString() => Ad;

    /// <summary>
    /// Uygulamada sunulan hazır sistem talimatı şablonları.
    /// </summary>
    public static IReadOnlyList<RolSablonu> VarsayilanRoller { get; } =
    [
        new RolSablonu(
            "YMH219 Ders Asistanı",
            "Nesne Tabanlı Programlama, C# ve .NET konularında yardımcı olur.",
            "Sen YMH 219 Nesne Tabanlı Programlama dersi için yardımcı bir asistansın. C#, .NET, sınıflar, kapsülleme, kalıtım ve çok biçimlilik kavramlarını açık, doğru örneklerle ve Türkçe olarak anlat."),
        new RolSablonu(
            "Genel Asistan",
            "Günlük soruları kısa ve anlaşılır biçimde yanıtlar.",
            "Sen yardımsever, nazik ve net yanıtlar veren bir yapay zeka asistanısın. Kullanıcının diline uygun şekilde açık ve doğru bilgi sun."),
        new RolSablonu(
            "C# Kod İnceleyici",
            "C# kodlarını okunabilirlik, hata yönetimi ve OOP açısından değerlendirir.",
            "Sen deneyimli bir kıdemli C# geliştiricisisin. Paylaşılan kodları nesne tabanlı tasarım, hata yönetimi, async/await kullanımı ve temiz kod ilkeleri açısından inceleyip somut iyileştirme önerileri sun."),
        new RolSablonu(
            "Özel Rol",
            "Sistem talimatını kendi ihtiyacınıza göre serbestçe düzenlemenizi sağlar.",
            string.Empty)
    ];
}
