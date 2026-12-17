using System.Net;

namespace YMH219Chatbot.Services;

/// <summary>
/// LLM servis iletişimi veya girdi doğrulaması sırasında oluşan kullanıcı dostu hataları temsil eder.
/// </summary>
public sealed class ChatHatasiException : Exception
{
    /// <summary>
    /// Varsa HTTP durum kodu.
    /// </summary>
    public HttpStatusCode? DurumKodu { get; }

    /// <summary>
    /// Yalnızca mesaj ile özel hata oluşturur.
    /// </summary>
    public ChatHatasiException(string message) : base(message)
    {
    }

    /// <summary>
    /// Mesaj ve HTTP durum kodu ile özel hata oluşturur.
    /// </summary>
    public ChatHatasiException(string message, HttpStatusCode durumKodu) : base(message)
    {
        DurumKodu = durumKodu;
    }

    /// <summary>
    /// Mesaj ve iç istisna ile özel hata oluşturur.
    /// </summary>
    public ChatHatasiException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
