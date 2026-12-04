using DocumentRAG.Infrastructure.Processing;
using Xunit;

namespace DocumentRAG.UnitTests;

public sealed class DeterministicEmbeddingGeneratorTests
{
    [Fact]
    public async Task GenerateEmbeddingAsync_SameInputTwice_ReturnsIdenticalVector()
    {
        var generator = new DeterministicEmbeddingGenerator();
        const string sampleText = "Vector similarity search with PostgreSQL and pgvector.";

        var first = await generator.GenerateEmbeddingAsync(sampleText);
        var second = await generator.GenerateEmbeddingAsync(sampleText);

        Assert.NotEmpty(first);
        Assert.Equal(first.Length, second.Length);
        Assert.Equal(first, second);
    }

    [Fact]
    public async Task GenerateEmbeddingAsync_DifferentInputs_ReturnsDifferentVectors()
    {
        var generator = new DeterministicEmbeddingGenerator();

        var vectorA = await generator.GenerateEmbeddingAsync("First distinct paragraph.");
        var vectorB = await generator.GenerateEmbeddingAsync("Completely different second paragraph.");

        Assert.NotEqual(vectorA, vectorB);
    }

    [Fact]
    public async Task GenerateEmbeddingsAsync_MultipleInputs_ReturnsMatchingCountAndVectors()
    {
        var generator = new DeterministicEmbeddingGenerator();
        string[] inputs = ["Alpha text", "Beta text", "Gamma text"];

        var results = await generator.GenerateEmbeddingsAsync(inputs);

        Assert.Equal(inputs.Length, results.Count);
        Assert.All(results, vector => Assert.NotEmpty(vector));
    }
}
