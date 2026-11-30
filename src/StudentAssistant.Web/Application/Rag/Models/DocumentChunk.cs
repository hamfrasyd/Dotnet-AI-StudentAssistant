namespace StudentAssistant.Web.Application.Rag.Models;

/// <summary>A text chunk with academic context and traceability to the teaching notes.</summary>
public sealed class DocumentChunk
{
    /// <summary>The text of the chunk.</summary>
    public string Text { get; init; } = string.Empty;

    /// <summary>The filename of the source document.</summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>The topic of the chunk.</summary>
    public string Topic { get; init; } = string.Empty;

    /// <summary>The section of the chunk.</summary>
    public string Section { get; init; } = string.Empty;

    /// <summary>The ID of the chunk.</summary>
    public string ChunkId { get; init; } = string.Empty;

    /// <summary>The references to the chunk.</summary>
    public string References { get; init; } = string.Empty;

    /// <summary>The same textual representation for embeddings and prompt context.</summary>
    public string GetEmbeddingText()
    {
        string embeddingText = $"{Topic} | {Section}\n{Text}";

        if (References.Length > 0)
        {
            embeddingText += $"\nAfsnittets kildereferencer: {References}";
        }

        return embeddingText;
    }
}
