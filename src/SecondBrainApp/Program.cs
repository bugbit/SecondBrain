using SecondBrainApp.Components;
using SecondBrain.Common.Options;
using Microsoft.Extensions.Options;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<OllamaOptions>(builder.Configuration.GetSection(OllamaOptions.SECTIONKEY));
builder.Services.Configure<RagOptions>(builder.Configuration.GetSection(RagOptions.SECTIONKEY));

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

var ollamaOptions = app.Services.GetRequiredService<IOptions<OllamaOptions>>().Value;
var serializedOllamaOptions = JsonSerializer.Serialize(ollamaOptions, new JsonSerializerOptions
{
    WriteIndented = true
});
var ragOptions = app.Services.GetRequiredService<IOptions<RagOptions>>().Value;
var serializedRagOptions = JsonSerializer.Serialize(ragOptions, new JsonSerializerOptions
{
    WriteIndented = true
});
app.Logger.LogInformation("Ollama settings loaded: {OllamaOptions}", serializedOllamaOptions);
app.Logger.LogInformation("Rag settings loaded: {RagOptions}", serializedRagOptions);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
