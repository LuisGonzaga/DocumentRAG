using System.Net.Http.Json;
using System.Text.Json.Serialization;
using DocumentRAG.Application.Abstractions;
using Microsoft.Extensions.Options;

namespace DocumentRAG.Infrastructure.Embeddings;

public sealed class OllamaEmbeddingGenerator(
    HttpClient httpClient,
    IOptions<EmbeddingsOptions> optionsAccessor) : IEmbeddingGenerator
{
    private readonly EmbeddingsOptions _options = optionsAccessor.Value;

    public int Dimensions => _options.Dimensions;

    public async Task<float[]> GenerateEmbeddingAsync(
        string text,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Cannot generate an embedding for empty or whitespace text.", nameof(text));
        }

        var results = await GenerateEmbeddingsAsync([text], cancellationToken);
        return results[0];
    }

    public async Task<IReadOnlyList<float[]>> GenerateEmbeddingsAsync(
        IReadOnlyList<string> texts,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(texts);
        if (texts.Count == 0)
        {
            return [];
        }

        var request = new OllamaEmbedRequest(_options.Model, texts);
        using var response = await httpClient.PostAsJsonAsync("/api/embed", request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<OllamaEmbedResponse>(cancellationToken)
                      ?? throw new InvalidOperationException("Embedding provider returned an empty response.");

        if (payload.Embeddings is null || payload.Embeddings.Count != texts.Count)
        {
            throw new InvalidOperationException(
                $"Embedding provider returned {payload.Embeddings?.Count ?? 0} vectors for {texts.Count} inputs.");
        }

        foreach (var vector in payload.Embeddings)
        {
            if (vector.Length != _options.Dimensions)
            {
                throw new InvalidOperationException(
                    $"Expected {_options.Dimensions}-dimension embedding, but received {vector.Length} dimensions from model '{_options.Model}'.");
            }
        }

        return payload.Embeddings;
    }

    private sealed record OllamaEmbedRequest(
        [property: JsonPropertyName("model")] string Model,
        [property: JsonPropertyName("input")] IReadOnlyList<string> Input);

    private sealed record OllamaEmbedResponse(
        [property: JsonPropertyName("embeddings")] List<float[]>? Embeddings);
}