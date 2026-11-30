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
    private InMemoryVectorSearch? _vectorSearch;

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
    public async Task<List<RetrievedSource>> SearchAsync(string question, string? fileName, double threshold, CancellationToken cancellationToken = default)
    {
        // Får vector search eller opretter den, hvis den ikke eksisterer.
        InMemoryVectorSearch vectorSearch = await GetOrBuildVectorSearchAsync(cancellationToken);

        // Embedder spørgsmålet.
        List<double[]> queryEmbeddings = await _ollamaClient.EmbedAsync(new List<string> { question }, cancellationToken);

        // Søger efter relevante kilder.
        List<RetrievedSource> sources = vectorSearch.Search(queryEmbeddings[0], fileName, _settings.TopK, threshold);

        return sources;
    }

    /// <summary>Gets the vector search or builds it if it does not exist.</summary>
    private async Task<InMemoryVectorSearch> GetOrBuildVectorSearchAsync(CancellationToken cancellationToken)
    {
        // Én ingestion ad gangen. Andre brugere kan aldrig se et halvt opbygget indeks.
        await _ingestionLock.WaitAsync(cancellationToken);

        try
        {
            // Hvis vector search allerede eksisterer, returnerer den.
            // Dette sikrer, at vi ikke opretter en ny vector search hver gang.
            if (_vectorSearch is not null)
            {
                return _vectorSearch;
            }

            List<DocumentChunk> chunks = new List<DocumentChunk>();

            // Iterer gennem alle markdown-filer i mappen og chunker dem i DocumentChunks.
            foreach (string fileName in _knowledgeRepository.GetFileNames())
            {
                // Læser markdown-filen.
                string markdown = await _knowledgeRepository.ReadAsync(fileName, cancellationToken);

                // Chunker markdown-filen i DocumentChunks.
                List<DocumentChunk> documentChunks = _chunker.Split(markdown, fileName);

                // Tilføjer DocumentChunks til listen.
                chunks.AddRange(documentChunks);
            }

            if (chunks.Count == 0)
            {
                throw new InvalidOperationException("Ingen Markdown-filer med indhold i knowledge-mappen.");
            }

            // Iterer gennem alle DocumentChunks og får embedding-teksterne.
            List<string> embeddingTexts = chunks.Select(chunk => chunk.GetEmbeddingText()).ToList();

            // Embedder embedding-teksterne.
            List<double[]> embeddings = await _ollamaClient.EmbedAsync(embeddingTexts, cancellationToken);

            // Opretter ny vector search.
            InMemoryVectorSearch newVectorSearch = new(chunks, embeddings);

            // Tilføjer vector search til feltet.
            _vectorSearch = newVectorSearch;

            return newVectorSearch;
        }
        finally
        {
            _ingestionLock.Release();
        }
    }

    /// <inheritdoc />
    public async Task ResetAsync(CancellationToken cancellationToken = default)
    {
        await _ingestionLock.WaitAsync(cancellationToken);

        try
        {
            _vectorSearch = null;
        }
        finally
        {
            _ingestionLock.Release();
        }
    }
}
