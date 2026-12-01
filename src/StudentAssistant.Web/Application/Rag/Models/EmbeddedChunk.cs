namespace StudentAssistant.Web.Application.Rag.Models;

/// <summary>A chunk with its L2-normalized numeric embedding.</summary>
public sealed class EmbeddedChunk
{
    /// <summary>The chunk.</summary>
    public required Chunk Chunk { get; init; }

    /// <summary>The normalized embedding of the chunk.</summary>
    public required double[] Embedding { get; init; }
}
