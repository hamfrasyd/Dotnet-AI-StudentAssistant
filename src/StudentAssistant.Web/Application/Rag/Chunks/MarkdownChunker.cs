using Microsoft.Extensions.Options;
using System.Text.RegularExpressions;
using StudentAssistant.Web.Application.Rag.Models;
using StudentAssistant.Web.Configuration;

namespace StudentAssistant.Web.Application.Rag.Chunks;

/// <summary>Transfer of the existing Markdown-aware chunking: first academic sections, then length.</summary>
public sealed partial class MarkdownChunker : IMarkdownChunker
{
    private readonly RagSettings _settings;

    /// <summary>Initializes chunking with the configured lengths and overlap.</summary>
    public MarkdownChunker(IOptions<RagSettings> settings)
    {
        _settings = settings.Value;
    }

    /// <inheritdoc />
    public List<Chunk> ChunkText(string markdown, string fileName)
    {
        string fileStem = Path.GetFileNameWithoutExtension(fileName);

        List<MarkdownSection> sections = ExtractMarkdownSections(markdown, fileStem);

        List<Chunk> chunks = new List<Chunk>();
        int chunkNumber = 0;

        // Iterer gennem sections og opretter chunks.
        foreach (MarkdownSection section in sections)
        {
            // Får kildelinjerne, som faktisk står i afsnittet. Ingen opfundne slidehenvisninger.
            string references = string.Join(" | ", section.Body.Split('\n').Where(line => Regex.IsMatch(line, @"^\s*\*?Kilder?:", RegexOptions.IgnoreCase)).Select(line => line.Trim()));

            List<string> sectionChunks = ChunkSection(section.Body);

            foreach (string chunkText in sectionChunks)
            {
                chunkNumber++;
                Chunk chunk = new Chunk()
                {
                    Text = chunkText,
                    FileName = fileName,
                    Topic = section.Topic,
                    Section = section.Title,
                    ChunkId = $"{fileStem}:{chunkNumber:D3}",
                    References = references
                };

                chunks.Add(chunk);
            }
        }

        return chunks;
    }

    /// <summary>Extracts Markdown sections while preserving the heading hierarchy and fenced code.</summary>
    private static List<MarkdownSection> ExtractMarkdownSections(string markdown, string fallbackTopic)
    {
        // SortedDictionary bevarer overskriftshierarkiet, ikke bare den seneste overskrift.
        SortedDictionary<int, string> headings = new SortedDictionary<int, string>();
        List<MarkdownSection> sections = new List<MarkdownSection>();
        List<string> bodyLines = new();
        string? activeFence = null;

        string normalizedMarkdown = markdown.Replace("\r\n", "\n").Replace('\r', '\n');

        foreach (string line in normalizedMarkdown.Split('\n'))
        {
            // fence er f.eks. ``` eller ~~~.
            Match fenceMatch = Regex.Match(line, @"^\s*(`{3,}|~{3,})(.*)$");

            if (fenceMatch.Success)
            {
                string fence = fenceMatch.Groups[1].Value;

                if (activeFence is null)
                {
                    activeFence = fence;
                }
                else
                {
                    bool closesFence = fence[0] == activeFence[0] && fence.Length >= activeFence.Length && string.IsNullOrWhiteSpace(fenceMatch.Groups[2].Value);

                    if (closesFence)
                    {
                        activeFence = null;
                    }
                }

                bodyLines.Add(line);
                continue;
            }

            // # i et kodeeksempel er ikke en Markdown-overskrift.
            Match headingMatch = Regex.Match(line, @"^\s{0,3}(#{1,6})\s+(.+?)\s*$");
            bool isMarkdownHeading = activeFence is null && headingMatch.Success;

            if (isMarkdownHeading)
            {
                AddSection(sections, headings, bodyLines, fallbackTopic);
                int level = headingMatch.Groups[1].Length;
                List<int> obsoleteLevels = headings.Keys.Where(existingLevel => existingLevel >= level).ToList();

                foreach (int obsoleteLevel in obsoleteLevels)
                {
                    headings.Remove(obsoleteLevel);
                }

                headings[level] = headingMatch.Groups[2].Value.TrimEnd('#', ' ');
            }
            else
            {
                bodyLines.Add(line);
            }
        }

        AddSection(sections, headings, bodyLines, fallbackTopic);

        return sections;
    }

    /// <summary>Adds a section to the list of sections.</summary>
    private static void AddSection(List<MarkdownSection> sections, SortedDictionary<int, string> headings, List<string> bodyLines, string fallbackTopic)
    {
        string body = string.Join("\n", bodyLines).Trim();

        if (body.Length > 0)
        {
            string topic = headings.GetValueOrDefault(1, fallbackTopic);
            string sectionTitle = string.Join(" > ", headings.Where(heading => heading.Key > 1).Select(heading => heading.Value));
            MarkdownSection section = new(topic, sectionTitle.Length > 0 ? sectionTitle : topic, body);
            sections.Add(section);
        }

        bodyLines.Clear();
    }

    /// <summary>Splits a long section into chunks.</summary>
    private List<string> ChunkSection(string text)
    {
        List<string> sectionChunks = new List<string>();
        int start = 0;

        while (start < text.Length)
        {
            int end = Math.Min(start + _settings.ChunkSize, text.Length);

            if (end < text.Length)
            {
                // Prioritér afsnit, linje, ord. Hård grænse er fallback. Overlap giver kontekst ved overgangen.
                int minimum = start + Math.Max(_settings.ChunkOverlap + 1, _settings.ChunkSize / 2);

                foreach (string separator in new List<string> { "\n\n", "\n", " " })
                {
                    int searchLength = end - minimum;

                    if (searchLength <= 0)
                    {
                        break;
                    }

                    string searchRegion = text.Substring(minimum, searchLength);
                    int boundary = searchRegion.LastIndexOf(separator, StringComparison.Ordinal);

                    if (boundary >= 0)
                    {
                        end = minimum + boundary + separator.Length;
                        break;
                    }
                }
            }
            // [start..end] er en C# range operator, der skærer strengen fra start til end (eksklusiv end).
            string chunkText = text[start..end].Trim();

            if (chunkText.Length > 0)
            {
                sectionChunks.Add(chunkText);
            }

            if (end == text.Length)
            {
                break;
            }

            // Overlap bevarer kontekst mellem tilstødende chunks.
            start = end - _settings.ChunkOverlap;
        }

        return sectionChunks;
    }
}
