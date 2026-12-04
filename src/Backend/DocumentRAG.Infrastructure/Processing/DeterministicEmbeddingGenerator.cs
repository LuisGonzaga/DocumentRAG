using System.Security.Cryptography;
using System.Text;
using DocumentRAG.Application.Abstractions;

namespace DocumentRAG.Infrastructure.Processing;

public sealed class DeterministicEmbeddingGenerator : IEmbeddingGenerator
{
    public int Dimensions => 768;

    public Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken cancellationToken = default)
    {
        var vector = new float[Dimensions];
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(text));

        for (var i = 0; i < Dimensions; i++)
        {
            var b = hash[i % hash.Length];
            vector[i] = (b / 127.5f) - 1.0f;
        }

        return Task.FromResult(vector);
    }

    public async Task<IReadOnlyList<float[]>> GenerateEmbeddingsAsync(
        IReadOnlyList<string> texts,
        CancellationToken cancellationToken = default)
    {
        var results = new List<float[]>(texts.Count);
        foreach (var text in texts)
        {
            results.Add(await GenerateEmbeddingAsync(text, cancellationToken));
        }

        return results;
    }
}