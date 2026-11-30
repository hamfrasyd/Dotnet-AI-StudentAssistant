namespace StudentAssistant.Web.Application.Ollama.DTOs.Chats;

/// <summary>A message with a role and content, reused in chat requests and responses.</summary>
public sealed class ChatMessageDTO
{
    /// <summary>The role of the message.</summary>
    public string Role { get; set; } = string.Empty;

    /// <summary>The content of the message.</summary>
    public string Content { get; set; } = string.Empty;
}
