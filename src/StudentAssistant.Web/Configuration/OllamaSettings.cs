namespace StudentAssistant.Web.Configuration;

/// <summary>Settings for the local chat and embedding model.</summary>
public sealed class OllamaSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string ChatModel { get; set; } = string.Empty;
    public string EmbeddingModel { get; set; } = string.Empty;
    public int ContextWindow { get; set; }
    public double Temperature { get; set; }
    public int RequestTimeoutSeconds { get; set; }
    public int EmbeddingBatchSize { get; set; }
    public int MaxOutputTokens { get; set; }
}
