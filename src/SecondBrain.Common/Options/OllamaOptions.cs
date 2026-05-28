namespace SecondBrain.Common.Options;

public record OllamaOptions(
    string? BaseUrl,
    string? EmbedModel,
    string? ChatModel,
    string? VisionModel
)
{
    public const string SECTIONKEY = "OLLAMA";
}
