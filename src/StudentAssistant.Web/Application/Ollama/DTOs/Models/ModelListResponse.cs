namespace StudentAssistant.Web.Application.Ollama.DTOs.Models;

/// <summary>The response from Ollama's model list endpoint.</summary>
public sealed class ModelListResponse
{
    /// <summary>The models that are installed.</summary>
    public List<InstalledModel> Models { get; set; } = new();
}
