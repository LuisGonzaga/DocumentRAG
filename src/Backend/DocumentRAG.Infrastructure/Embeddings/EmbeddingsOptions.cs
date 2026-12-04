namespace DocumentRAG.Infrastructure.Embeddings;

public sealed class EmbeddingsOptions
{
    public const string SectionName = "Embeddings";

    public string Provider { get; init; } = "Ollama";
    public string BaseUrl { get; init; } = "http://localhost:11434";
    public string Model { get; init; } = "nomic-embed-text";
    public int Dimensions { get; init; } = 768;
    public int TimeoutSeconds { get; init; } = 60;
}