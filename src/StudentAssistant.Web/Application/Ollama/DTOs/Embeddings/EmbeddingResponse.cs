namespace StudentAssistant.Web.Application.Ollama.DTOs.Embeddings;

/// <summary>Embedding vectors in the same order as input.</summary>
public sealed class EmbeddingResponse
{
    /// <summary>The embedding vectors.</summary>
    public List<double[]> Embeddings { get; set; } = new();
}
