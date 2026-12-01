namespace StudentAssistant.Web.Application.Rag.Models;

/// <summary>A common document chunk with a similarity score for the current question.</summary>
public sealed class RetrievedChunk
{
    /// <summary>The chunk.</summary>
    public required Chunk Chunk { get; init; }

    /// <summary>The similarity score.</summary>
    public double Similarity { get; init; }
}
