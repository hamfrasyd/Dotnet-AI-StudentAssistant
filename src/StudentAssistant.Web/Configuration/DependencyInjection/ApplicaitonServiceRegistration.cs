using StudentAssistant.Web.Application.Handlers;
using StudentAssistant.Web.Application.Rag.Chunks;
using StudentAssistant.Web.Application.Rag.Knowledge.Repositories;
using StudentAssistant.Web.Application.Rag.Knowledge.Services;

namespace StudentAssistant.Web.Configuration.DependencyInjection;

/// <summary>Registrerer vidensbase, chunking, retrieval og spørgsmålshåndtering.</summary>
public static class ApplicaitonServiceRegistration
{
    /// <summary>Tilføjer applikationens services til DI-containeren.</summary>
    /// <param name="services">Applikationens services.</param>
    public static void RegisterApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<IKnowledgeRepository, MarkdownKnowledgeRepository>();
        services.AddSingleton<IMarkdownChunker, MarkdownChunker>();
        services.AddSingleton<IKnowledgeRetrievalService, KnowledgeRetrievalService>();
        services.AddTransient<AskQuestionHandler>();
    }
}
