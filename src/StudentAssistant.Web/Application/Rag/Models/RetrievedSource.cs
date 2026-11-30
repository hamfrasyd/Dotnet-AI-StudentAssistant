namespace StudentAssistant.Web.Application.Rag.Models;

/// <summary>A common document chunk with a similarity score for the current question.</summary>
public sealed class RetrievedSource
{
    /// <summary>The chunk.</summary>
    public required DocumentChunk Chunk { get; init; }

    /// <summary>The similarity score.</summary>
    public double Similarity { get; init; }
}
