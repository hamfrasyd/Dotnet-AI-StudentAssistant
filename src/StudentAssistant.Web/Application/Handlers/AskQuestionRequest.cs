namespace StudentAssistant.Web.Application.Handlers;

/// <summary>The question to ask, plus options for how to search for sources.</summary>
public class AskQuestionRequest
{
    /// <summary>The user's question.</summary>
    public string Question { get; init; } = string.Empty;

    /// <summary>Whether to look up sources before answering.</summary>
    public bool IsRagEnabled { get; init; } = true;

    /// <summary>Optional file name to limit the search to one document.</summary>
    public string? SelectedFileName { get; init; }

    /// <summary>How closely a source must match to be included (from -1 to 1).</summary>
    public double SimilarityThreshold { get; init; }
}
