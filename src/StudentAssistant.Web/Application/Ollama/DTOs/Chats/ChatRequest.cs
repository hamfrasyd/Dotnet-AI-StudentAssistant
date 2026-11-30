namespace StudentAssistant.Web.Application.Ollama.DTOs.Chats;

/// <summary>Request to Ollama's chat endpoint.</summary>
public sealed class ChatRequest
{
    /// <summary>The model to use.</summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>Whether to stream the response.</summary>
    public bool Stream { get; set; }

    /// <summary>The messages to send to the model.</summary>
    public List<ChatMessageDTO> Messages { get; set; } = new();

    /// <summary>The options for the chat.</summary>
    public ChatOptionsDTO Options { get; set; } = new();
}
