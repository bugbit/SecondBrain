using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SecondBrain.Application.Services;
using SecondBrain.Common.Options;
using Xunit;

namespace SecondBrain.Application.Tests;

public sealed class ConfigureServicesTests
{
    [Fact]
    public void GetOllamaAndGetRag_ReturnCurrentValues()
    {
        var ollamaOptions = new OllamaOptions
        {
            BaseUrl = "http://localhost:11434",
            ChatModel = "qwen3",
            EmbedModel = "mxbai-embed-large",
            VisionModel = "gemma4:latest",
            Temperature = 0.2m
        };

        var ragOptions = new RagOptions
        {
            ChunkSize = 800,
            ChunkOverlarp = 120,
            TopK = 5
        };

        var sut = new ConfigureServices(
            new TestOptionsMonitor<OllamaOptions>(ollamaOptions),
            new TestOptionsMonitor<RagOptions>(ragOptions));

        Assert.Same(ollamaOptions, sut.GetOllama());
        Assert.Same(ragOptions, sut.GetRag());
    }

    [Fact]
    public void LogLoadedSettings_WritesSerializedOllamaAndRagSettings()
    {
        var ollamaOptions = new OllamaOptions
        {
            BaseUrl = "http://localhost:11434",
            ChatModel = "qwen3",
            EmbedModel = "mxbai-embed-large",
            VisionModel = "gemma4:latest",
            Temperature = 0.2m
        };

        var ragOptions = new RagOptions
        {
            ChunkSize = 800,
            ChunkOverlarp = 120,
            TopK = 5
        };

        var sink = new TestLoggerSink();
        var sut = new ConfigureServices(
            new TestOptionsMonitor<OllamaOptions>(ollamaOptions),
            new TestOptionsMonitor<RagOptions>(ragOptions));

        sut.LogLoadedSettings(new TestLogger(sink));

        Assert.Equal(2, sink.Messages.Count);
        Assert.Contains("Ollama settings loaded:", sink.Messages[0]);
        Assert.Contains("\"BaseUrl\": \"http://localhost:11434\"", sink.Messages[0]);
        Assert.Contains("\"ChatModel\": \"qwen3\"", sink.Messages[0]);
        Assert.Contains("Rag settings loaded:", sink.Messages[1]);
        Assert.Contains("\"ChunkSize\": 800", sink.Messages[1]);
        Assert.Contains("\"ChunkOverlarp\": 120", sink.Messages[1]);
        Assert.Contains("\"TopK\": 5", sink.Messages[1]);
    }

    private sealed class TestOptionsMonitor<T>(T currentValue) : IOptionsMonitor<T>
    {
        private readonly T _currentValue = currentValue;

        public T CurrentValue => _currentValue;

        public T Get(string? name) => _currentValue;

        public IDisposable OnChange(Action<T, string> listener) => NullScope.Instance;
    }

    private sealed class TestLogger(TestLoggerSink sink) : ILogger
    {
        private readonly TestLoggerSink _sink = sink;

        public IDisposable BeginScope<TState>(TState state) where TState : notnull => NullScope.Instance;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            _sink.Messages.Add(formatter(state, exception));
        }
    }

    private sealed class TestLoggerSink
    {
        public List<string> Messages { get; } = [];
    }

    private sealed class NullScope : IDisposable
    {
        public static readonly NullScope Instance = new();

        public void Dispose()
        {
        }
    }
}


