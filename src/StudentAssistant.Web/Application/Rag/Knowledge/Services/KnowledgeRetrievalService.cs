using Microsoft.Extensions.Options;
using StudentAssistant.Web.Application.Ollama.OllamaClients;
using StudentAssistant.Web.Application.Rag.Chunks;
using StudentAssistant.Web.Application.Rag.Knowledge.Repositories;
using StudentAssistant.Web.Application.Rag.Models;
using StudentAssistant.Web.Application.Rag.Vector;
using StudentAssistant.Web.Configuration;

namespace StudentAssistant.Web.Application.Rag.Knowledge.Services;

/// <summary>Coordinates ingestion and retrieval; the index is built once and reused.</summary>
public sealed class KnowledgeRetrievalService : IKnowledgeRetrievalService
{
    /// <summary>The repository of knowledge documents.</summary>
    private readonly IKnowledgeRepository _knowledgeRepository;
    private readonly IMarkdownChunker _chunker;
    private readonly IOllamaClient _ollamaClient;
    private readonly RagSettings _settings;

    /// <summary>Semaphore for ingestion lock.</summary>
    /// <remarks>SemaphoreSlim is used to ensure that only one ingestion process runs at a time.</remarks>
    private readonly SemaphoreSlim _ingestionLock = new(1, 1);
    private VectorStore? _vectorStore;

    /// <summary>Initializes retrieval with document access, chunking, model access and settings.</summary>
    /// <param name="knowledgeRepository">The repository of knowledge documents.</param>
    /// <param name="chunker">The chunker of knowledge documents.</param>
    /// <param name="ollamaClient">The Ollama client.</param>
    /// <param name="settings">The settings for the RAG system.</param>
    public KnowledgeRetrievalService(IKnowledgeRepository knowledgeRepository, IMarkdownChunker chunker, IOllamaClient ollamaClient, IOptions<RagSettings> settings)
    {
        _knowledgeRepository = knowledgeRepository;
        _chunker = chunker;
        _ollamaClient = ollamaClient;
        _settings = settings.Value;
    }

    /// <inheritdoc />
    public List<string> GetFileNames()
    {
        List<string> fileNames = _knowledgeRepository.GetFileNames();

        return fileNames;
    }

    /// <inheritdoc />
    public async Task<List<RetrievedChunk>> RetrieveChunksAsync(string question, string? fileName, double similarityThreshold, CancellationToken cancellationToken = default)
    {
        VectorStore vectorStore = await GetOrBuildVectorStoreAsync(cancellationToken);

        List<double[]> queryEmbeddings = await _ollamaClient.EmbedAsync(new List<string> { question }, cancellationToken);
        double[] queryEmbedding = queryEmbeddings[0];

        List<RetrievedChunk> retrievedChunks = vectorStore.RetrieveChunks(queryEmbedding, fileName, _settings.TopK, similarityThreshold);

        return retrievedChunks;
    }

    /// <summary>Builds the in-memory vector store on first use and reuses it until reset.</summary>
    private async Task<VectorStore> GetOrBuildVectorStoreAsync(CancellationToken cancellationToken)
    {
        // Én ingestion ad gangen. Andre brugere kan aldrig se et halvt opbygget indeks.
        await _ingestionLock.WaitAsync(cancellationToken);

        try
        {
            if (_vectorStore is not null)
            {
                return _vectorStore;
            }

            List<Chunk> chunks = new();

            foreach (string fileName in _knowledgeRepository.GetFileNames())
            {
                string markdown = await _knowledgeRepository.ReadAsync(fileName, cancellationToken);

                List<Chunk> fileChunks = _chunker.ChunkText(markdown, fileName);

                chunks.AddRange(fileChunks);
            }

            if (chunks.Count == 0)
            {
                throw new InvalidOperationException("Ingen Markdown-filer med indhold i knowledge-mappen.");
            }

            List<string> embeddingTexts = chunks.Select(chunk => chunk.GetEmbeddingText()).ToList();

            List<double[]> chunkEmbeddings = await _ollamaClient.EmbedAsync(embeddingTexts, cancellationToken);

            VectorStore newVectorStore = new(chunks, chunkEmbeddings);

            _vectorStore = newVectorStore;

            return newVectorStore;
        }
        finally
        {
            _ingestionLock.Release();
        }
    }

    /// <inheritdoc />
    public async Task ResetVectorStoreAsync(CancellationToken cancellationToken = default)
    {
        await _ingestionLock.WaitAsync(cancellationToken);

        try
        {
            _vectorStore = null;
        }
        finally
        {
            _ingestionLock.Release();
        }
    }
}
