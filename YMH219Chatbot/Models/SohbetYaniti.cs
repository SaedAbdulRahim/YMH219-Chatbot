namespace YMH219Chatbot.Models;

/// <summary>
/// LLM servisinden başarıyla alınan sohbet yanıtını ve ölçüm bilgilerini kapsüller.
/// </summary>
public sealed class SohbetYaniti
{
    /// <summary>
    /// Modelin ürettiği yanıt metni.
    /// </summary>
    public string Icerik { get; init; } = string.Empty;

    /// <summary>
    /// Yanıtı üreten modelin adı.
    /// </summary>
    public string ModelAdi { get; init; } = string.Empty;

    /// <summary>
    /// İsteğin gönderilmesinden yanıtın alınmasına kadar geçen süre (milisaniye).
    /// </summary>
    public long SureMs { get; init; }

    /// <summary>
    /// Yanıtın alındığı sağlayıcı türü.
    /// </summary>
    public LlmSaglayiciTuru Saglayici { get; init; }
}
