namespace SecondBrain.Common.Options;

public sealed record RagOptions
{
    public const string SECTIONKEY = "Rag";

    public int ChunkSize { get; init; }
    public int ChunkOverlarp { get; init; }
    public int TopK { get; init; }
}
