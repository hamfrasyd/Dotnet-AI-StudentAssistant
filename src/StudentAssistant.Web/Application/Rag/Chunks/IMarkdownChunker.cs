using StudentAssistant.Web.Application.Rag.Models;

namespace StudentAssistant.Web.Application.Rag.Chunks;

/// <summary>Splits teaching documents into text chunks for RAG.</summary>
public interface IMarkdownChunker
{
    /// <summary>Splits after headers and length, with overlap within the same section.</summary>
    /// <param name="markdown">The document's content.</param>
    /// <param name="fileName">The source document's filename.</param>
    /// <returns>Chunks with metadata and any source references.</returns>
    List<DocumentChunk> Split(string markdown, string fileName);
}
