using StudentAssistant.Web.Components;
using StudentAssistant.Web.Configuration.DependencyInjection;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();

// Register services
// -- From: "Configuration\DependencyInjection\SetttingsServiceRegistration.cs"
builder.Services.RegisterSettings(builder.Configuration);
// -- From: "Configuration\DependencyInjection\OllamaServiceRegistration.cs"
builder.Services.RegisterOllamaClient();
// -- From: "Configuration\DependencyInjection\ApplicaitonServiceRegistration.cs"
builder.Services.RegisterApplicationServices();

WebApplication app = builder.Build();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
