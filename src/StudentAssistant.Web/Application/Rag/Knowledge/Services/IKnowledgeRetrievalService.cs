using StudentAssistant.Web.Application.Rag.Models;

namespace StudentAssistant.Web.Application.Rag.Knowledge.Services;

/// <summary>Finds relevant chunks in the teaching material and manages the common retrieval collection.</summary>
public interface IKnowledgeRetrievalService
{
    /// <summary>Finds available files for the subject filter.</summary>
    /// <returns>Sorted filenames or an empty list.</returns>
    List<string> GetFileNames();

    /// <summary>Retrieves the most relevant chunks using embeddings and cosine similarity.</summary>
    /// <param name="question">The user's question.</param>
    /// <param name="fileName">Optional file filter; null searches in all subjects.</param>
    /// <param name="similarityThreshold">Minimum cosine similarity.</param>
    /// <param name="cancellationToken">Cancellation of the retrieval.</param>
    /// <returns>Up to top-k chunks, sorted by score; empty list when none meet the threshold.</returns>
    /// <exception cref="InvalidOperationException">The teaching material or embeddings are invalid.</exception>
    Task<List<RetrievedChunk>> RetrieveChunksAsync(string question, string? fileName, double similarityThreshold, CancellationToken cancellationToken = default);

    /// <summary>Resets the common collection, so it is rebuilt with the next RAG question.</summary>
    /// <param name="cancellationToken">Cancellation of the reset.</param>
    Task ResetVectorStoreAsync(CancellationToken cancellationToken = default);
}
