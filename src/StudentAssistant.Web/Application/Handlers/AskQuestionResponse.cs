    using StudentAssistant.Web.Application.Rag.Models;

    namespace StudentAssistant.Web.Application.Handlers;

    /// <summary>The answer to the question, plus the sources that were used.</summary>
    public class AskQuestionResponse
    {
        /// <summary>The user's question.</summary>
        public string Question { get; init; } = string.Empty;

        /// <summary>The answer to the question.</summary>
        public string Answer { get; init; } = string.Empty;

        /// <summary>Whether RAG was enabled.</summary>
        public bool IsRagEnabled { get; init; }

        /// <summary>Whether no relevant sources were found.</summary>
        public bool IsMissingRelevantSources { get; init; }

        /// <summary>The sources that were found.</summary>
        public List<RetrievedSource> Sources { get; init; } = new();
    }
