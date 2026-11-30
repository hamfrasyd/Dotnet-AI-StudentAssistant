namespace StudentAssistant.Web.Application.Ollama.DTOs.Chats;

/// <summary>The response from Ollama's chat endpoint.</summary>
public sealed class ChatResponse
{
    /// <summary>The message from the model.</summary>
    public ChatMessageDTO? Message { get; set; }
}
