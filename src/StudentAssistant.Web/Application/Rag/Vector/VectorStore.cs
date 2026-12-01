using StudentAssistant.Web.Application.Rag.Models;

namespace StudentAssistant.Web.Application.Rag.Vector;

/// <summary>Stores normalized chunk embeddings in RAM and retrieves relevant chunks. No database or disk persistence.</summary>
public sealed class VectorStore
{
    private readonly List<EmbeddedChunk> _embeddedChunks;

    /// <summary>Builds a searchable collection of chunks with L2-normalized embeddings.</summary>
    public VectorStore(List<Chunk> chunks, List<double[]> embeddings)
    {
        bool hasMatchingEmbeddings = chunks.Count > 0 && chunks.Count == embeddings.Count;

        if (hasMatchingEmbeddings is false)
        {
            throw new InvalidOperationException("Antal embeddings stemmer ikke med antal chunks.");
        }

        _embeddedChunks = new List<EmbeddedChunk>();
        int embeddingDimension = embeddings[0].Length;

        for (int index = 0; index < chunks.Count; index++)
        {
            if (embeddings[index].Length != embeddingDimension)
            {
                throw new InvalidOperationException("Dokument-embeddings har forskellig dimension.");
            }

            double[] normalizedEmbedding = CosineSimilarity.Normalize(embeddings[index]);
            EmbeddedChunk embeddedChunk = new()
            {
                Chunk = chunks[index],
                Embedding = normalizedEmbedding
            };

            _embeddedChunks.Add(embeddedChunk);
        }
    }

    /// <summary>Metadata filter before ranking. Returns up to top-k chunks meeting the similarity threshold.</summary>
    /// <param name="queryEmbedding">The question's numeric embedding.</param>
    /// <param name="fileName">Optional file filter.</param>
    /// <param name="topK">Maximum number of chunks.</param>
    /// <param name="similarityThreshold">Minimum similarity score.</param>
    /// <returns>Relevant chunks in descending score order.</returns>
    public List<RetrievedChunk> RetrieveChunks(double[] queryEmbedding, string? fileName, int topK, double similarityThreshold)
    {
        double[] normalizedQueryEmbedding = CosineSimilarity.Normalize(queryEmbedding);
        List<RetrievedChunk> candidateChunks = new List<RetrievedChunk>();

        foreach (EmbeddedChunk embeddedChunk in _embeddedChunks)
        {
            bool matchesFile = fileName is null || embeddedChunk.Chunk.FileName == fileName;

            if (matchesFile is false)
            {
                continue;
            }

            double similarity = CosineSimilarity.Calculate(embeddedChunk.Embedding, normalizedQueryEmbedding);

            if (similarity >= similarityThreshold)
            {
                // En score tilhører det aktuelle spørgsmål, ikke det fælles dokumentchunk.
                RetrievedChunk retrievedChunk = new RetrievedChunk()
                {
                    Chunk = embeddedChunk.Chunk,
                    Similarity = similarity
                };

                candidateChunks.Add(retrievedChunk);
            }
        }

        List<RetrievedChunk> rankedChunks = candidateChunks.OrderByDescending(retrievedChunk => retrievedChunk.Similarity).Take(topK).ToList();

        return rankedChunks;
    }
}
