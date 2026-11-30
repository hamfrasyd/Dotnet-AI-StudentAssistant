namespace StudentAssistant.Web.Application.Rag.Models;

/// <summary>A chunk with its L2-normalized numeric embedding.</summary>
public sealed class EmbeddedChunk
{
    /// <summary>The chunk.</summary>
    public required DocumentChunk Chunk { get; init; }

    /// <summary>The vector of the chunk.</summary>
    public required double[] Vector { get; init; }
}
