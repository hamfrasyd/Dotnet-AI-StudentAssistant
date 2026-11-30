using StudentAssistant.Web.Application.Rag.Models;

namespace StudentAssistant.Web.Application.Rag.Vector;

/// <summary>Searches a collection of normalized document embeddings in RAM. No database or disk persistence.</summary>
public sealed class InMemoryVectorSearch
{
    private readonly List<EmbeddedChunk> _embeddedChunks;

    /// <summary>Builds a searchable collection of chunks with L2-normalized embeddings.</summary>
    public InMemoryVectorSearch(List<DocumentChunk> chunks, List<double[]> embeddings)
    {
        bool hasMatchingEmbeddings = chunks.Count > 0 && chunks.Count == embeddings.Count;

        if (hasMatchingEmbeddings is false)
        {
            throw new InvalidOperationException("Antal embeddings stemmer ikke med antal chunks.");
        }

        _embeddedChunks = new List<EmbeddedChunk>();
        int dimensions = embeddings[0].Length;

        for (int index = 0; index < chunks.Count; index++)
        {
            if (embeddings[index].Length != dimensions)
            {
                throw new InvalidOperationException("Dokument-embeddings har forskellig dimension.");
            }

            double[] normalizedVector = CosineSimilarity.Normalize(embeddings[index]);
            EmbeddedChunk embeddedChunk = new()
            {
                Chunk = chunks[index],
                Vector = normalizedVector
            };
            _embeddedChunks.Add(embeddedChunk);
        }
    }

    /// <summary>Metadata filter before ranking. Return the most top-k chunks over similarity threshold.</summary>
    /// <param name="queryEmbedding">The question's numeric embedding.</param>
    /// <param name="fileName">Optional file filter.</param>
    /// <param name="topK">Maximum number of sources.</param>
    /// <param name="threshold">Minimum similarity score.</param>
    /// <returns>Relevant sources in descending score order.</returns>
    public List<RetrievedSource> Search(double[] queryEmbedding, string? fileName, int topK, double threshold)
    {
        double[] normalizedQuery = CosineSimilarity.Normalize(queryEmbedding);
        List<RetrievedSource> candidates = new();

        foreach (EmbeddedChunk embeddedChunk in _embeddedChunks)
        {
            bool matchesFile = fileName is null || embeddedChunk.Chunk.FileName == fileName;

            if (matchesFile is false)
            {
                continue;
            }

            double similarity = CosineSimilarity.Calculate(embeddedChunk.Vector, normalizedQuery);

            if (similarity >= threshold)
            {
                // En score tilhører det aktuelle spørgsmål, ikke det fælles dokumentchunk.
                RetrievedSource source = new()
                {
                    Chunk = embeddedChunk.Chunk,
                    Similarity = similarity
                };
                candidates.Add(source);
            }
        }

        List<RetrievedSource> rankedSources = candidates.OrderByDescending(source => source.Similarity).Take(topK).ToList();

        return rankedSources;
    }
}
