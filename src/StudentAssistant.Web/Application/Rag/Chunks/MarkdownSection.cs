namespace StudentAssistant.Web.Application.Rag.Chunks;

/// <summary>A section of the markdown document.</summary>
/// <param name="Topic">The topic of the section.</param>
/// <param name="Title">The title of the section.</param>
/// <param name="Body">The body of the section.</param>
public record MarkdownSection(string Topic, string Title, string Body);