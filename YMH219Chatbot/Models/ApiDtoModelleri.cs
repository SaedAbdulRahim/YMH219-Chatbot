using System.Text.Json.Serialization;

namespace YMH219Chatbot.Models;

/// <summary>
/// Ollama <c>/api/chat</c> isteği için JSON gövde modeli.
/// </summary>
public sealed class OllamaChatRequest
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    [JsonPropertyName("messages")]
    public List<OllamaMessage> Messages { get; set; } = [];

    [JsonPropertyName("stream")]
    public bool Stream { get; set; }
}

/// <summary>
/// Ollama sohbet mesajı DTO modeli.
/// </summary>
public sealed class OllamaMessage
{
    [JsonPropertyName("role")]
    public string Role { get; set; } = string.Empty;

    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;
}

/// <summary>
/// Ollama <c>/api/chat</c> yanıtı için JSON DTO modeli.
/// </summary>
public sealed class OllamaChatResponse
{
    [JsonPropertyName("model")]
    public string? Model { get; set; }

    [JsonPropertyName("message")]
    public OllamaMessage? Message { get; set; }

    [JsonPropertyName("done")]
    public bool Done { get; set; }

    [JsonPropertyName("error")]
    public string? Error { get; set; }
}

/// <summary>
/// Ollama <c>/api/tags</c> yüklü model listesi yanıt modeli.
/// </summary>
public sealed class OllamaTagsResponse
{
    [JsonPropertyName("models")]
    public List<OllamaModelInfo>? Models { get; set; }
}

/// <summary>
/// Ollama model özet bilgisi DTO modeli.
/// </summary>
public sealed class OllamaModelInfo
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }
}

/// <summary>
/// OpenAI uyumlu <c>/chat/completions</c> isteği için JSON gövde modeli.
/// </summary>
public sealed class OpenAiChatRequest
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    [JsonPropertyName("messages")]
    public List<OpenAiMessage> Messages { get; set; } = [];
}

/// <summary>
/// OpenAI uyumlu sohbet mesajı DTO modeli.
/// </summary>
public sealed class OpenAiMessage
{
    [JsonPropertyName("role")]
    public string Role { get; set; } = string.Empty;

    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;
}

/// <summary>
/// OpenAI uyumlu sohbet tamamlama yanıtı için JSON DTO modeli.
/// </summary>
public sealed class OpenAiChatResponse
{
    [JsonPropertyName("model")]
    public string? Model { get; set; }

    [JsonPropertyName("choices")]
    public List<OpenAiChoice>? Choices { get; set; }

    [JsonPropertyName("error")]
    public OpenAiError? Error { get; set; }
}

/// <summary>
/// OpenAI yanıtındaki seçenek öğesi.
/// </summary>
public sealed class OpenAiChoice
{
    [JsonPropertyName("message")]
    public OpenAiMessage? Message { get; set; }
}

/// <summary>
/// OpenAI hata yanıtı nesnesi.
/// </summary>
public sealed class OpenAiError
{
    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }
}
