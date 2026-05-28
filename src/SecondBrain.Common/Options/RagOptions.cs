namespace SecondBrain.Common.Options;

public record RagOptions(
    string? RAG_CONNECTION,
    string? OLLAMA_BASE_URL,
    string? RAG_EMBED_MODEL,
    string? RAG_CHAT_MODEL,
    string? RAG_VISION_MODEL
)
{
    public const string SECTIONKEY = "SECTIONKEY";
}
