using Ganss.Xss;
using Markdig;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;
using StudentAssistant.Web.Application.ErrorHandling;
using StudentAssistant.Web.Application.Handlers;
using StudentAssistant.Web.Application.Ollama.OllamaClients;
using StudentAssistant.Web.Application.Rag.Knowledge.Services;
using StudentAssistant.Web.Configuration;

namespace StudentAssistant.Web.Components.Pages;

/// <summary>UI-tilstand og hændelser. Retrieval og promptlogik ligger uden for komponenten.</summary>
public partial class StudyAssistant : ComponentBase
{
    [Inject] private AskQuestionHandler AskQuestionHandler { get; set; } = default!;
    [Inject] private IKnowledgeRetrievalService KnowledgeRetrievalService { get; set; } = default!;
    [Inject] private IOllamaClient OllamaClient { get; set; } = default!;
    [Inject] private IOptions<OllamaSettings> OllamaSettings { get; set; } = default!;
    [Inject] private IOptions<RagSettings> RagSettings { get; set; } = default!;

    private string _question = string.Empty;
    private string _selectedFile = string.Empty;
    private bool _isRagEnabled = true;
    private double _similarityThreshold;
    private bool _isBusy;
    private string _busyMessage = string.Empty;
    private string? _error;
    private string? _notice;
    private List<string> _fileNames = new();
    private AskQuestionResponse? _response;

    private static readonly MarkdownPipeline AnswerPipeline = new MarkdownPipelineBuilder().UsePipeTables().DisableHtml().Build();

    private bool AreRetrievalControlsDisabled
    {
        get
        {
            bool areControlsDisabled = _isBusy || _isRagEnabled is false;

            return areControlsDisabled;
        }
    }

    protected override void OnInitialized()
    {
        _similarityThreshold = RagSettings.Value.MinSimilarity;
        RefreshFileNames();
    }

    private void RefreshFileNames()
    {
        try
        {
            _fileNames = KnowledgeRetrievalService.GetFileNames();
            bool hasUnavailableSelectedFile = _selectedFile.Length > 0 && _fileNames.Contains(_selectedFile) is false;

            if (hasUnavailableSelectedFile)
            {
                _selectedFile = string.Empty;
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            _error = $"Undervisningsmaterialet kunne ikke læses: {error.Message}";
        }
    }

    private async Task AskAsync()
    {
        _response = null;
        _error = null;
        _notice = null;

        if (string.IsNullOrWhiteSpace(_question))
        {
            _error = "Skriv et spørgsmål først.";
            return;
        }

        _isBusy = true;
        _busyMessage = _isRagEnabled ? "Henter kilder og genererer lokalt svar …" : "Genererer lokalt svar uden RAG …";

        try
        {
            AskQuestionRequest request = new()
            {
                Question = _question,
                IsRagEnabled = _isRagEnabled,
                SelectedFileName = _selectedFile.Length == 0 ? null : _selectedFile,
                SimilarityThreshold = _similarityThreshold
            };

            _response = await AskQuestionHandler.ExecuteAsync(request);
        }
        catch (Exception error) when (error is OllamaException or ArgumentException or InvalidOperationException or IOException or UnauthorizedAccessException)
        {
            _error = error.Message;
        }
        finally
        {
            _isBusy = false;
        }
    }

    private async Task CheckModelsAsync()
    {
        _isBusy = true;
        _error = null;
        _notice = null;
        _busyMessage = "Kontrollerer de lokale modeller …";

        try
        {
            await OllamaClient.VerifyLocalModelsAreInstalledAsync(true);
            _notice = "Begge modeller er tilgængelige via localhost.";
        }
        catch (OllamaException error)
        {
            _notice = error.Message;
        }
        finally
        {
            _isBusy = false;
        }
    }

    private async Task ReloadKnowledgeAsync()
    {
        _isBusy = true;
        _busyMessage = "Genindlæser knowledge base …";
        _error = null;

        try
        {
            await KnowledgeRetrievalService.ResetVectorStoreAsync();
            _response = null;
            RefreshFileNames();
            _notice = "Indekset genopbygges ved næste RAG-spørgsmål.";
        }
        finally
        {
            _isBusy = false;
        }
    }

    private static string GetTopicLabel(string fileName)
    {
        string topicName = Path.GetFileNameWithoutExtension(fileName).Replace('_', ' ');
        string label = topicName.Length == 0 ? topicName : char.ToUpperInvariant(topicName[0]) + topicName[1..];

        return label;
    }

    private static MarkupString RenderAnswer(string answer)
    {
        // Modeloutput er ikke betroet HTML. Bevar faglig Markdown, men fjern alle attributter
        // og tags der kan aktivere scripts, links eller eksterne billedkald.
        string html = Markdown.ToHtml(answer, AnswerPipeline);
        HtmlSanitizerOptions sanitizerOptions = new();
        sanitizerOptions.AllowedTags.Clear();

        foreach (string tag in new List<string> { "p", "br", "hr", "h1", "h2", "h3", "h4", "h5", "h6", "strong", "em", "blockquote", "pre", "code", "ul", "ol", "li", "table", "thead", "tbody", "tr", "th", "td", "a" })
        {
            sanitizerOptions.AllowedTags.Add(tag);
        }
        sanitizerOptions.AllowedAttributes.Clear(); // a-tags bliver almindelig tekst uden href.
        HtmlSanitizer sanitizer = new(sanitizerOptions);
        string sanitizedHtml = sanitizer.Sanitize(html);
        MarkupString markup = new(sanitizedHtml);

        return markup;
    }
}
