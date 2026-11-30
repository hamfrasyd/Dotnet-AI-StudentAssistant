namespace StudentAssistant.Web.Application.Rag.Knowledge.Repositories;

/// <summary>Access to teaching documents independent of their physical location.</summary>
public interface IKnowledgeRepository
{
    /// <summary>Finds available teaching documents.</summary>
    /// <returns>Sorted filenames or an empty list if the folder does not exist.</returns>
    List<string> GetFileNames();

    /// <summary>Reads the content of a teaching document.</summary>
    /// <param name="fileName">A filename from the repository's document list.</param>
    /// <param name="cancellationToken">Cancellation of the file read.</param>
    /// <returns>The document's Markdown text.</returns>
    /// <exception cref="ArgumentException">The filename is not a local Markdown filename.</exception>
    /// <exception cref="IOException">The document could not be read.</exception>
    /// <exception cref="UnauthorizedAccessException">There is no read access to the document.</exception>
    Task<string> ReadAsync(string fileName, CancellationToken cancellationToken);
}
