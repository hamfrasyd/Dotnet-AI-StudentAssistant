using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json;
using StudentAssistant.Web.Application.ErrorHandling;
using StudentAssistant.Web.Application.Ollama.DTOs.Chats;
using StudentAssistant.Web.Application.Ollama.DTOs.Embeddings;
using StudentAssistant.Web.Application.Ollama.DTOs.Models;
using StudentAssistant.Web.Configuration;

namespace StudentAssistant.Web.Application.Ollama.OllamaClients;

/// <summary>Direct local HTTP integration: model discovery, embeddings and chat.</summary>
public sealed class OllamaClient : IOllamaClient
{
    /// <summary>The name of the client.</summary>
    public const string ClientName = "LocalOllama";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly OllamaSettings _settings;

    /// <summary>Initializes the client with an HTTP factory and Ollama settings.</summary>
    /// <param name="httpClientFactory">The HTTP client factory for the Ollama client.</param>
    /// <param name="settings">The Ollama settings for the chat and embedding models.</param>
    public OllamaClient(IHttpClientFactory httpClientFactory, IOptions<OllamaSettings> settings)
    {
        _httpClientFactory = httpClientFactory;
        _settings = settings.Value;
    }

    /// <inheritdoc />
    public async Task VerifyLocalModelsAreInstalledAsync(bool requireEmbeddings, CancellationToken cancellationToken = default)
    {
        using (HttpClient httpClient = _httpClientFactory.CreateClient(ClientName))
        {
            using (HttpRequestMessage request = new (HttpMethod.Get, "api/tags"))
            {
                ModelListResponse response = await SendAsync<ModelListResponse>(httpClient, request, cancellationToken);
                EnsureInstalled(response.Models, _settings.ChatModel);

                if (requireEmbeddings)
                {
                    EnsureInstalled(response.Models, _settings.EmbeddingModel);
                }
            }
        }
    }

    /// <summary>Ensures that a model is installed.</summary>
    private static void EnsureInstalled(List<InstalledModel> installedModels, string settingsModelName)
    {
        InstalledModel? installedModel = installedModels.FirstOrDefault(installedModel => 
                                                                            installedModel.Name == settingsModelName 
                                                                        ||  installedModel.Name == settingsModelName + ":latest" 
                                                                        ||  installedModel.Model == settingsModelName 
                                                                        ||  installedModel.Model == settingsModelName + ":latest");

        if (installedModel is null)
        {
            throw new OllamaException($"Modellen {settingsModelName} mangler. Kør: ollama pull {settingsModelName}");
        }

        bool remoteModelIsNotSet = string.IsNullOrWhiteSpace(installedModel.RemoteModel);
        bool remoteHostIsNotSet = string.IsNullOrWhiteSpace(installedModel.RemoteHost);
        bool isLocalModel = remoteModelIsNotSet && remoteHostIsNotSet;

        if (isLocalModel is false)
        {
            throw new OllamaException($"{settingsModelName} er en fjernmodel. Vælg en lokal model.");
        }
    }

    /// <inheritdoc />
    public async Task<List<double[]>> EmbedAsync(List<string> texts, CancellationToken cancellationToken = default)
    {
        List<double[]> embeddings = new();

        using (HttpClient httpClient = _httpClientFactory.CreateClient(ClientName))
        {
            // Teksterne sendes i mindre portioner, så hvert kald ikke bliver for stort.
            // Truncate er slået fra, så en for lang tekst ikke bliver klippet af i "det stille" ved modtagelse af svaret.
            for (int start = 0; start < texts.Count; start += _settings.EmbeddingBatchSize)
            {
                int batchLength = Math.Min(_settings.EmbeddingBatchSize, texts.Count - start);
                List<string> batch = texts.GetRange(start, batchLength);

                EmbeddingRequest payload = new EmbeddingRequest()
                { 
                    Model = _settings.EmbeddingModel,
                    Input = batch,
                    Truncate = false 
                };

                using (HttpRequestMessage request = new (HttpMethod.Post, "api/embed") { Content = JsonContent.Create(payload) })
                {
                    // Send til Embeddings modellen.
                    EmbeddingResponse response = await SendAsync<EmbeddingResponse>(httpClient, request, cancellationToken);

                    if (response.Embeddings.Count != batchLength)
                    {
                        throw new OllamaException("Ollama returnerede ikke én embedding pr. tekst.");
                    }

                    embeddings.AddRange(response.Embeddings);
                }
            }

            return embeddings;
        }
    }

    /// <inheritdoc />
    public async Task<string> ChatAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
    {
        // Setup chat request payload.
        ChatRequest payload = new ChatRequest()
        {
            Model = _settings.ChatModel,
            Stream = false,
            Messages = new List<ChatMessageDTO>()
            {
                new() { Role = "system", Content = systemPrompt },
                new() { Role = "user", Content = userPrompt }
            },
            Options = new ChatOptionsDTO()
            {
                Temperature = _settings.Temperature,
                ContextWindow = _settings.ContextWindow,
                MaxOutputTokens = _settings.MaxOutputTokens
            }
        };

        // Send chat request payload til Ollama API.
        using (HttpClient httpClient = _httpClientFactory.CreateClient(ClientName))
        {
            using (HttpRequestMessage request = new (HttpMethod.Post, "api/chat") { Content = JsonContent.Create(payload) })
            {
                // Send til Chat modellen.
                ChatResponse response = await SendAsync<ChatResponse>(httpClient, request, cancellationToken);

                string? answer = response.Message?.Content;
                if (string.IsNullOrWhiteSpace(answer))
                {
                    throw new OllamaException("Den lokale model returnerede et tomt svar.");
                }

                string trimmedAnswer = answer.Trim();

                return trimmedAnswer;
            }
        }
    }

    /// <summary>Sends a request to the Ollama API and returns the response.</summary>
    /// <typeparam name="T">The type of the response to return. E.g. ModelListResponse, EmbeddingResponse or ChatResponse</typeparam>
    /// <returns>The response from the Ollama API.</returns>
    private static async Task<T> SendAsync<T>(HttpClient httpClient, HttpRequestMessage request, CancellationToken cancellationToken) where T : class
    {
        try
        {
            using (HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken))
            {
                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    throw new OllamaException("Model eller endpoint mangler. Kontrollér ollama list og Ollama-versionen.");
                }

                if (response.IsSuccessStatusCode is false)
                {
                    string errorBody = await response.Content.ReadAsStringAsync(cancellationToken);

                    // errorBody[..Math.Min(errorBody.Length, 300)] tager de første tegn af fejlteksten, men aldrig mere end 300.
                    // .. er et udsnit. errorBody[..n] betyder "fra starten og frem til tegn nummer n".
                    // Så en fejltekst på 50 tegn bruges det hele, men en på 2.000 tegn klippes ned til de første 300, før den sættes ind i undtagelsen.
                    string errorSummary = errorBody[..Math.Min(errorBody.Length, 300)];
                    throw new OllamaException($"Ollama returnerede HTTP {(int)response.StatusCode}: {errorSummary}");
                }

                T? parsedResponse = await response.Content.ReadFromJsonAsync<T>(cancellationToken);
                if (parsedResponse is null)
                {
                    throw new OllamaException("Ollama returnerede et tomt JSON-svar.");
                }

                return parsedResponse;
            }
        }
        catch (OperationCanceledException error) when (cancellationToken.IsCancellationRequested is false)
        {
            throw new OllamaException("Ollama svarede ikke i tide. Prøv en mindre model.", error);
        }
        catch (HttpRequestException error)
        {
            throw new OllamaException($"Kan ikke kontakte Ollama på {httpClient.BaseAddress}. Start Ollama og kontrollér adressen.", error);
        }
        catch (JsonException error)
        {
            throw new OllamaException("Ollama returnerede et uventet JSON-svar.", error);
        }
    }
}
