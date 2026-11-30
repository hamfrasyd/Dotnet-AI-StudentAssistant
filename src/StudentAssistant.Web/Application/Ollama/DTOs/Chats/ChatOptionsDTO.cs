using System.Text.Json.Serialization;

namespace StudentAssistant.Web.Application.Ollama.DTOs.Chats;

/// <summary>Ollama's options for inference.</summary>
public sealed class ChatOptionsDTO
{
    /// <summary>The temperature of the inference.</summary>
    public double Temperature { get; set; }

    /// <summary>The context window size.</summary>
    [JsonPropertyName("num_ctx")]
    public int ContextWindow { get; set; }

    /// <summary>The maximum number of output tokens.</summary>
    [JsonPropertyName("num_predict")]
    public int MaxOutputTokens { get; set; }
}
