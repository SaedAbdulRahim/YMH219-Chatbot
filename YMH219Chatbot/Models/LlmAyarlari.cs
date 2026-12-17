namespace YMH219Chatbot.Models;

/// <summary>
/// LLM bağlantısı ve sohbet isteği için gerekli yapılandırma ayarlarını kapsüller.
/// </summary>
public sealed class LlmAyarlari
{
    /// <summary>
    /// Yerel Ollama sohbet uç noktası için varsayılan adres.
    /// </summary>
    public const string VarsayilanOllamaUrl = "http://localhost:11434/api/chat";

    /// <summary>
    /// OpenAI uyumlu bulut servisi (ör. Groq) için varsayılan sohbet tamamlama adresi.
    /// </summary>
    public const string VarsayilanOpenAiUrl = "https://api.groq.com/openai/v1/chat/completions";

    /// <summary>
    /// Ollama sağlayıcısı için önerilen hazır model adları.
    /// </summary>
    public static IReadOnlyList<string> VarsayilanOllamaModelleri { get; } =
    [
        "llama3.2",
        "llama3.1",
        "qwen2.5:7b",
        "mistral",
        "gemma2:9b"
    ];

    /// <summary>
    /// OpenAI uyumlu bulut sağlayıcısı için önerilen hazır model adları.
    /// </summary>
    public static IReadOnlyList<string> VarsayilanOpenAiModelleri { get; } =
    [
        "llama-3.3-70b-versatile",
        "llama-3.1-8b-instant",
        "gpt-4o-mini",
        "qwen-2.5-32b"
    ];

    /// <summary>
    /// Kullanılacak LLM sağlayıcı türü.
    /// </summary>
    public LlmSaglayiciTuru Saglayici { get; set; } = LlmSaglayiciTuru.Ollama;

    /// <summary>
    /// İsteklerin gönderileceği sohbet API adresi.
    /// </summary>
    public string ApiUrl { get; set; } = VarsayilanOllamaUrl;

    /// <summary>
    /// Sohbette kullanılacak modelin adı.
    /// </summary>
    public string Model { get; set; } = VarsayilanOllamaModelleri[0];

    /// <summary>
    /// Bulut tabanlı API servisleri için gizli erişim anahtarı (yerel Ollama için boş bırakılabilir).
    /// </summary>
    public string ApiAnahtari { get; set; } = string.Empty;

    /// <summary>
    /// Bota davranış biçimini ve rolünü belirleyen sistem talimatı.
    /// </summary>
    public string SistemTalimati { get; set; } = RolSablonu.VarsayilanRoller[0].SistemTalimati;

    /// <summary>
    /// HTTP istekleri için saniye cinsinden zaman aşımı süresi.
    /// </summary>
    public int ZamanAsimiSaniye { get; set; } = 60;
}
