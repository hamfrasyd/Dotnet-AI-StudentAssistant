using StudentAssistant.Web.Application.Rag.Models;

namespace StudentAssistant.Web.Application.Handlers;

/// <summary>The answer to the question, plus the retrieved chunks that were used.</summary>
public class AskQuestionResponse
{
    /// <summary>The user's question.</summary>
    public string Question { get; init; } = string.Empty;

    /// <summary>The answer to the question.</summary>
    public string Answer { get; init; } = string.Empty;

    /// <summary>Whether RAG was enabled.</summary>
    public bool IsRagEnabled { get; init; }

    /// <summary>Whether at least one relevant chunk was retrieved for this question.</summary>
    public bool HasRelevantChunks
    {
        get
        {
            bool hasRelevantChunks = RetrievedChunks.Count > 0;

            return hasRelevantChunks;
        }
    }

    /// <summary>The retrieved chunks that were found.</summary>
    public List<RetrievedChunk> RetrievedChunks { get; init; } = new();
}
