using System.Text.Json.Serialization;

namespace StudentAssistant.Web.Application.Ollama.DTOs.Models;

/// <summary>Installed model and any remote model information.</summary>
public sealed class InstalledModel
{
    /// <summary>The name of the model.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The model to use.</summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>The remote model to use.</summary>
    [JsonPropertyName("remote_model")]
    public string? RemoteModel { get; set; }

    /// <summary>The remote host to use.</summary>
    [JsonPropertyName("remote_host")]
    public string? RemoteHost { get; set; }
}
