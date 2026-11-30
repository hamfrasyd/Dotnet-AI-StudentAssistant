using Microsoft.Extensions.Options;
using StudentAssistant.Web.Configuration;

namespace StudentAssistant.Web.Application.Rag.Knowledge.Repositories;

/// <summary>Finds and reads the local Markdown files. No external data access.</summary>
public sealed class MarkdownKnowledgeRepository : IKnowledgeRepository
{
    private readonly string _knowledgeDirectory;

    /// <summary>Finds the configured folder with teaching documents.</summary>
    public MarkdownKnowledgeRepository(IWebHostEnvironment environment, IOptions<RagSettings> settings)
    {
        string configuredDirectory = settings.Value.KnowledgeDirectory;

        string sourceDirectory = Path.GetFullPath(configuredDirectory, environment.ContentRootPath);
        string bundledDirectory = Path.GetFullPath(settings.Value.BundledKnowledgeDirectory, environment.ContentRootPath);
        bool useBundledDirectory = Directory.Exists(sourceDirectory) is false && Directory.Exists(bundledDirectory); // Ved dotnet run læses repository-noterne direkte. Ved publish bruges den kopierede mappe.

        _knowledgeDirectory = useBundledDirectory ? bundledDirectory : sourceDirectory;
    }

    /// <inheritdoc />
    public List<string> GetFileNames()
    {
        if (Directory.Exists(_knowledgeDirectory) is false)
        {
            List<string> emptyFileNames = new();

            return emptyFileNames;
        }

        // Iterer gennem alle markdown-filer i mappen og returnerer de filnavne, som er sorteret alfabetisk.
        List<string> fileNames = Directory.EnumerateFiles(_knowledgeDirectory, "*.md").Select(filePath => Path.GetFileName(filePath)).OfType<string>().OrderBy(name => name, StringComparer.Ordinal).ToList();

        return fileNames;
    }

    /// <inheritdoc />
    public async Task<string> ReadAsync(string fileName, CancellationToken cancellationToken)
    {
        bool fileNameIsNotEmpty = string.IsNullOrWhiteSpace(fileName) is false;
        bool fileNameMatchesPath = Path.GetFileName(fileName) == fileName;
        bool fileNameEndsWithMd = fileName.EndsWith(".md", StringComparison.OrdinalIgnoreCase);
        bool fileNameIsNotRooted = Path.IsPathRooted(fileName) is false;
        bool isValidFileName = fileNameIsNotEmpty && fileNameMatchesPath && fileNameEndsWithMd && fileNameIsNotRooted;

        if (isValidFileName is false)
        {
            throw new ArgumentException("Vælg et lokalt Markdown-filnavn.", nameof(fileName));
        }

        string filePath = Path.Combine(_knowledgeDirectory, fileName);
        string markdown = await File.ReadAllTextAsync(filePath, cancellationToken);

        return markdown;
    }
}
