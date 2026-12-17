namespace YMH219Chatbot.Models;

/// <summary>
/// Desteklenen büyük dil modeli (LLM) sağlayıcı türlerini tanımlar.
/// </summary>
public enum LlmSaglayiciTuru
{
    /// <summary>
    /// Bilgisayarda yerel olarak çalışan Ollama servisi.
    /// </summary>
    Ollama,

    /// <summary>
    /// OpenAI sohbet tamamlama (Chat Completions) standardıyla uyumlu bulut API servisi.
    /// </summary>
    OpenAiUyumlu
}
