using Microsoft.Extensions.Options;
using StudentAssistant.Web.Application.Ollama.OllamaClients;
using StudentAssistant.Web.Configuration;

namespace StudentAssistant.Web.Configuration.DependencyInjection;

/// <summary>Registrerer den lokale Ollama HTTP-klient.</summary>
public static class OllamaServiceRegistration
{
    /// <summary>Tilføjer en named HttpClient og <see cref="IOllamaClient"/>.</summary>
    /// <param name="services">Applikationens services.</param>
    public static void RegisterOllamaClient(this IServiceCollection services)
    {
        // En named HttpClient kan bruges fra den fælles retrieval-service uden at fastholde en kortlivet klient.
        services.AddHttpClient(OllamaClient.ClientName, ConfigureOllamaHttpClient).ConfigurePrimaryHttpMessageHandler(CreateLocalHttpHandler);
        services.AddSingleton<IOllamaClient, OllamaClient>();
    }

    private static void ConfigureOllamaHttpClient(IServiceProvider serviceProvider, HttpClient httpClient)
    {
        OllamaSettings settings = serviceProvider.GetRequiredService<IOptions<OllamaSettings>>().Value;

        httpClient.BaseAddress = new Uri(settings.BaseUrl.TrimEnd('/') + "/");
        httpClient.Timeout = TimeSpan.FromSeconds(settings.RequestTimeoutSeconds);
    }

    private static HttpClientHandler CreateLocalHttpHandler()
    {
        // Ingen proxy eller redirect til en ekstern server.
        HttpClientHandler httpHandler = new() { UseProxy = false, AllowAutoRedirect = false };

        return httpHandler;
    }
}
