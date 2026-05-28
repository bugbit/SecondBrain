namespace SecondBrain.Common.Options;

public sealed record OllamaOptions
{
    public const string SECTIONKEY = "OLLAMA";

    public string? BaseUrl { get; init; }
    public string? EmbedModel { get; init; }
    public string? ChatModel { get; init; }
    public string? VisionModel { get; init; }
    public decimal Temperature { get; init; }
}
