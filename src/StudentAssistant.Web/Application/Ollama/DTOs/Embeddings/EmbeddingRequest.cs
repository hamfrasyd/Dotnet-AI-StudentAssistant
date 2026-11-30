namespace StudentAssistant.Web.Application.Ollama.DTOs.Embeddings;

/// <summary>Texts and model choices to Ollama's embedding endpoint.</summary>
public sealed class EmbeddingRequest
{
    /// <summary>The model to use.</summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>The texts to embed.</summary>
    public List<string> Input { get; set; } = new();

    /// <summary>Whether to truncate the input.</summary>
    public bool Truncate { get; set; }
}
