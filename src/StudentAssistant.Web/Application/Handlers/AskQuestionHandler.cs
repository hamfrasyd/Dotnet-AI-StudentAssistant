using StudentAssistant.Web.Application.Ollama.OllamaClients;
using StudentAssistant.Web.Application.Prompts;
using StudentAssistant.Web.Application.Rag.Knowledge.Services;
using StudentAssistant.Web.Application.Rag.Models;

namespace StudentAssistant.Web.Application.Handlers;

/// <summary>Handles asking a question: retrieves chunks, builds a prompt, and gets a local AI answer.</summary>
public class AskQuestionHandler
{
    private readonly IKnowledgeRetrievalService _knowledgeRetrievalService;
    private readonly IOllamaClient _ollamaClient;

    /// <summary>Sets up the handler with knowledge search and the local AI client.</summary>
    /// <param name="knowledgeRetrievalService">The knowledge retrieval service.</param>
    /// <param name="ollamaClient">The Ollama client for the chat and embedding models.</param>
    public AskQuestionHandler(IKnowledgeRetrievalService knowledgeRetrievalService, IOllamaClient ollamaClient)
    {
        _knowledgeRetrievalService = knowledgeRetrievalService;
        _ollamaClient = ollamaClient;
    }

    /// <summary>Answers a question and returns any retrieved chunks that were used.</summary>
    /// <param name="request">The question and search settings.</param>
    /// <param name="cancellationToken">Lets the caller cancel the request.</param>
    /// <returns>The answer and the retrieved chunks that were found.</returns>
    /// <exception cref="ArgumentException">Thrown when the question or similarity threshold is invalid.</exception>
    public async Task<AskQuestionResponse> ExecuteAsync(AskQuestionRequest request, CancellationToken cancellationToken = default)
    {
        string question = request.Question.Trim();

        // 1. Tjek spørgsmålets længde
        if (question.Length == 0)
        {
            throw new ArgumentException("Skriv et spørgsmål først.");
        }

        if (question.Length > 1500)
        {
            throw new ArgumentException("Spørgsmålet må højst være 1500 tegn.");
        }

        // 2. Tjek similarity threshold
        bool isRealNumber = double.IsFinite(request.SimilarityThreshold);
        bool isGreaterThanOrEqualToMinusOne = request.SimilarityThreshold >= -1;
        bool isLessThanOrEqualToOne = request.SimilarityThreshold <= 1;

        bool isValidRange = isRealNumber && isGreaterThanOrEqualToMinusOne && isLessThanOrEqualToOne;
        if (isValidRange is false)
        {
            throw new ArgumentException("Similarity threshold skal være mellem -1 og 1.");
        }

        await _ollamaClient.VerifyLocalModelsAreInstalledAsync(request.IsRagEnabled, cancellationToken);

        List<RetrievedChunk> retrievedChunks = new();

        // 3. Hvis RAG er slået til, søg efter kilder, eller returner no-answer hvis ingen kilder findes
        if (request.IsRagEnabled)
        {
            retrievedChunks = await _knowledgeRetrievalService.RetrieveChunksAsync(question, request.SelectedFileName, request.SimilarityThreshold, cancellationToken);

            if (retrievedChunks.Count == 0)
            {
                // No-answer før chatkaldet. Uden relevante chunks må RAG ikke falde tilbage på fri modelviden.
                AskQuestionResponse noAnswerResponse = new()
                {
                    Question = question,
                    Answer = StudyAssistantPrompt.NoAnswer,
                    IsRagEnabled = true,
                    RetrievedChunks = retrievedChunks
                };

                return noAnswerResponse;
            }
        }

        // 4. Byg prompten og hent svaret
        // Augmentation: det samme systemprompt anvendes i begge tilstande.
        string userPrompt = StudyAssistantPrompt.BuildUserPrompt(question, retrievedChunks);

        string answer = await _ollamaClient.ChatAsync(StudyAssistantPrompt.SystemPrompt, userPrompt, cancellationToken);

        AskQuestionResponse response = new()
        {
            Question = question,
            Answer = answer,
            IsRagEnabled = request.IsRagEnabled,
            RetrievedChunks = retrievedChunks
        };

        return response;
    }
}
