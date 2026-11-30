using StudentAssistant.Web.Configuration;

namespace StudentAssistant.Web.Configuration.DependencyInjection;

/// <summary>Registrerer og validerer Ollama- og RAG-indstillinger.</summary>
public static class SetttingsServiceRegistration
{
    /// <summary>Binder indstillingerne og kræver, at de er gyldige ved opstart.</summary>
    /// <param name="services">Applikationens services.</param>
    /// <param name="configuration">Indstillinger indlæst af .NET fra appsettings.json.</param>
    public static void RegisterSettings(this IServiceCollection services, IConfiguration configuration)
    {
        IConfigurationSection ollamaSection = configuration.GetRequiredSection("Ollama");
        IConfigurationSection ragSection = configuration.GetRequiredSection("Rag");

        // Også værdier hvor nul er gyldigt (fx temperature) skal stå i konfigurationen.
        List<string> ollamaSettingNames = new()
        {
            // nameof(..) laver en streng, der svarer til et feltnavn i klassen.
            nameof(OllamaSettings.BaseUrl),
            nameof(OllamaSettings.ChatModel),
            nameof(OllamaSettings.EmbeddingModel),
            nameof(OllamaSettings.ContextWindow),
            nameof(OllamaSettings.Temperature),
            nameof(OllamaSettings.RequestTimeoutSeconds),
            nameof(OllamaSettings.EmbeddingBatchSize),
            nameof(OllamaSettings.MaxOutputTokens)
        };

        // Konfigurationskontrakten beskriver navnene; værdierne findes kun i konfigurationen.
        foreach (string ollamaSettingName in ollamaSettingNames)
        {
            IConfigurationSection propertySection = ollamaSection.GetRequiredSection(ollamaSettingName);

            if (propertySection.Value is null)
            {
                throw new InvalidOperationException($"Konfigurationsværdien {propertySection.Path} mangler.");
            }
        }

        List<string> ragSettingNames = new()
        {
            nameof(RagSettings.KnowledgeDirectory),
            nameof(RagSettings.BundledKnowledgeDirectory),
            nameof(RagSettings.ChunkSize),
            nameof(RagSettings.ChunkOverlap),
            nameof(RagSettings.TopK),
            nameof(RagSettings.MinSimilarity)
        };

        foreach (string ragSettingName in ragSettingNames)
        {
            IConfigurationSection propertySection = ragSection.GetRequiredSection(ragSettingName);

            if (propertySection.Value is null)
            {
                throw new InvalidOperationException($"Konfigurationsværdien {propertySection.Path} mangler.");
            }
        }

        services.AddOptions<OllamaSettings>().Bind(ollamaSection).Validate(AreOllamaSettingsValid, "Ollama skal være en lokal HTTP-server med lokale modeller og gyldige indstillinger.").ValidateOnStart();
        services.AddOptions<RagSettings>().Bind(ragSection).Validate(AreRagSettingsValid, "Ugyldige RAG-indstillinger.").ValidateOnStart();
    }

    private static bool AreOllamaSettingsValid(OllamaSettings settings)
    {
        Uri.TryCreate(settings.BaseUrl, UriKind.Absolute, out Uri? uri);

        if (uri is null)
        {
            return false;
        }

        bool isLocalHost = uri.Host == "127.0.0.1" || uri.Host == "localhost";
        bool isLocalHttpEndpoint = uri.Scheme == "http" && isLocalHost && uri.AbsolutePath == "/" && string.IsNullOrEmpty(uri.UserInfo) && string.IsNullOrEmpty(uri.Query) && string.IsNullOrEmpty(uri.Fragment);
        bool hasValidRequestSettings = settings.RequestTimeoutSeconds > 0 && settings.EmbeddingBatchSize > 0 && settings.ContextWindow > 0 && settings.MaxOutputTokens > 0 && double.IsFinite(settings.Temperature) && settings.Temperature >= 0;
        bool hasLocalModelNames = IsLocalModelName(settings.ChatModel) && IsLocalModelName(settings.EmbeddingModel);

        bool areSettingsValid = isLocalHttpEndpoint && hasValidRequestSettings && hasLocalModelNames;

        return areSettingsValid;
    }

    private static bool IsLocalModelName(string modelName)
    {
        bool isLocalModel = string.IsNullOrWhiteSpace(modelName) is false && modelName.Contains("cloud", StringComparison.OrdinalIgnoreCase) is false;

        return isLocalModel;
    }

    private static bool AreRagSettingsValid(RagSettings settings)
    {
        bool hasValidChunkSettings = settings.ChunkSize > 0 && settings.ChunkOverlap >= 0 && settings.ChunkOverlap < settings.ChunkSize;
        bool hasValidRetrievalSettings = settings.TopK > 0 && double.IsFinite(settings.MinSimilarity) && settings.MinSimilarity >= -1 && settings.MinSimilarity <= 1;
        bool hasKnowledgeDirectories = string.IsNullOrWhiteSpace(settings.KnowledgeDirectory) is false && string.IsNullOrWhiteSpace(settings.BundledKnowledgeDirectory) is false;

        bool areSettingsValid = hasValidChunkSettings && hasValidRetrievalSettings && hasKnowledgeDirectories;

        return areSettingsValid;
    }
}
