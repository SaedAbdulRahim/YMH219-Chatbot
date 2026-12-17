using YMH219Chatbot.Models;

namespace YMH219Chatbot.Services;

/// <summary>
/// Büyük dil modeli (LLM) sohbet ve model listeleme servisi sözleşmesini tanımlar.
/// </summary>
public interface IChatServisi
{
    /// <summary>
    /// Konuşma geçmişini ve yeni kullanıcı mesajını LLM servisine asenkron olarak gönderir.
    /// </summary>
    Task<SohbetYaniti> MesajGonderAsync(
        IReadOnlyList<SohbetMesaji> gecmis,
        string yeniMesaj,
        LlmAyarlari ayarlar,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Seçili sağlayıcıda kullanılabilir modellerin listesini getirir.
    /// </summary>
    Task<IReadOnlyList<string>> ModelleriGetirAsync(
        LlmAyarlari ayarlar,
        CancellationToken cancellationToken = default);
}
