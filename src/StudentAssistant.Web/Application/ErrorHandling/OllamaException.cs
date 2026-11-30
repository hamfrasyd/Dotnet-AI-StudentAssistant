namespace StudentAssistant.Web.Application.ErrorHandling;

/// <summary>Something went wrong talking to the local AI model.</summary>
public sealed class OllamaException : Exception
{
    /// <summary>Creates the error, optionally wrapping another exception.</summary>
    public OllamaException(string message, Exception? innerException = null) : base(message, innerException)
    {
    }
}
