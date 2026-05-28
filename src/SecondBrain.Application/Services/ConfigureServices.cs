using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SecondBrain.Application.Interfaces;
using SecondBrain.Common.Options;
using System.Text.Json;

namespace SecondBrain.Application.Services;

public sealed class ConfigureServices(
    IOptionsMonitor<OllamaOptions> ollamaOptions,
    IOptionsMonitor<RagOptions> ragOptions) : IConfigureServices
{
    private readonly IOptionsMonitor<OllamaOptions> _ollamaOptions = ollamaOptions;
    private readonly IOptionsMonitor<RagOptions> _ragOptions = ragOptions;

    public OllamaOptions GetOllama() => _ollamaOptions.CurrentValue;

    public RagOptions GetRag() => _ragOptions.CurrentValue;

    public void LogLoadedSettings(ILogger logger)
    {
        var serializedOllamaOptions = JsonSerializer.Serialize(GetOllama(), new JsonSerializerOptions
        {
            WriteIndented = true
        });

        var serializedRagOptions = JsonSerializer.Serialize(GetRag(), new JsonSerializerOptions
        {
            WriteIndented = true
        });

        logger.LogInformation("Ollama settings loaded: {OllamaOptions}", serializedOllamaOptions);
        logger.LogInformation("Rag settings loaded: {RagOptions}", serializedRagOptions);
    }
}

