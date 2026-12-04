namespace DocumentRAG.Application.Abstractions;

public interface IEmbeddingGenerator
{
    int Dimensions { get; }

    Task<float[]> GenerateEmbeddingAsync(
        string text,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<float[]>> GenerateEmbeddingsAsync(
        IReadOnlyList<string> texts,
        CancellationToken cancellationToken = default);
}