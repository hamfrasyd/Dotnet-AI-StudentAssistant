namespace StudentAssistant.Web.Configuration;

/// <summary>Indstillinger for dokumentindlæsning, chunking og retrieval.</summary>
public sealed class RagSettings
{
    public string KnowledgeDirectory { get; set; } = string.Empty;
    public string BundledKnowledgeDirectory { get; set; } = string.Empty;
    public int ChunkSize { get; set; }
    public int ChunkOverlap { get; set; }
    public int TopK { get; set; }
    public double MinSimilarity { get; set; }
}
