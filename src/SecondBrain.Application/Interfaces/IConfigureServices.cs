using Microsoft.Extensions.Logging;
using SecondBrain.Common.Options;

namespace SecondBrain.Application.Interfaces;

public interface IConfigureServices
{
    OllamaOptions GetOllama();
    RagOptions GetRag();
    void LogLoadedSettings(ILogger logger);
}

