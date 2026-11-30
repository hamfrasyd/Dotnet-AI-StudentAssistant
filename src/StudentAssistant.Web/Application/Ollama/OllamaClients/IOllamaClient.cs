using StudentAssistant.Web.Application.ErrorHandling;

namespace StudentAssistant.Web.Application.Ollama.OllamaClients;

/// <summary>The application's contract for the local modelserver, independent of HTTP format.</summary>
public interface IOllamaClient
{
    /// <summary>Checks that the necessary models are installed locally.</summary>
    /// <param name="requireEmbeddings">Also checks the embedding model when RAG is enabled.</param>
    /// <param name="cancellationToken">Cancellation of the model check.</param>
    /// <exception cref="OllamaException">The model is missing, is remote, or the server cannot be contacted.</exception>
    Task VerifyLocalModelsAreInstalledAsync(bool requireEmbeddings, CancellationToken cancellationToken = default);

    /// <summary>Generates one numeric embedding per text in the same order.</summary>
    /// <param name="texts">Texts to convert to vectors.</param>
    /// <param name="cancellationToken">Cancellation of the request.</param>
    /// <returns>A list of vectors; arrays are used for their fixed dimension.</returns>
    /// <exception cref="OllamaException">The model cannot generate valid embeddings.</exception>
    Task<List<double[]>> EmbedAsync(List<string> texts, CancellationToken cancellationToken = default);

    /// <summary>Generates a local answer without tools or chat history.</summary>
    /// <param name="systemPrompt">Instructions for the language model.</param>
    /// <param name="userPrompt">Question and optional context.</param>
    /// <param name="cancellationToken">Cancellation of the request.</param>
    /// <returns>The generated answer text.</returns>
    /// <exception cref="OllamaException">The answer generation fails, or the answer is empty.</exception>
    Task<string> ChatAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default);
}
