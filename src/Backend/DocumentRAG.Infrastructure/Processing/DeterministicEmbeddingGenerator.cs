using System.Security.Cryptography;
using System.Text;
using DocumentRAG.Application.Abstractions;

namespace DocumentRAG.Infrastructure.Processing;

public sealed class DeterministicEmbeddingGenerator : IEmbeddingGenerator
{
    public const int Dimensions = 768;

    public Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var vector = new float[Dimensions];
        var seedInput = Encoding.UTF8.GetBytes(text);
        var hash = SHA256.HashData(seedInput);

        double normSq = 0;
        for (var i = 0; i < Dimensions; i++)
        {
            var block = SHA256.HashData([.. hash, .. BitConverter.GetBytes(i)]);
            var raw = BitConverter.ToUInt32(block, 0);
            var val = (raw / (double)uint.MaxValue) * 2.0 - 1.0;
            vector[i] = (float)val;
            normSq += val * val;
        }

        var norm = Math.Sqrt(normSq);
        if (norm > 0)
        {
            for (var i = 0; i < Dimensions; i++)
            {
                vector[i] = (float)(vector[i] / norm);
            }
        }

        return Task.FromResult(vector);
    }
}