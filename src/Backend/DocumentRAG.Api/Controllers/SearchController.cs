using DocumentRAG.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pgvector;
using Pgvector.EntityFrameworkCore;

namespace DocumentRAG.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class SearchController(
    DocumentRagDbContext dbContext,
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration) : ControllerBase
{
    public sealed record SearchRequest(
        string Query,
        int TopK = 5,
        Guid? DocumentId = null);

    public sealed record SearchResultItem(
        Guid ChunkId,
        Guid DocumentId,
        string FileName,
        int PageNumber,
        int ChunkIndex,
        string Content,
        double CosineDistance,
        double SimilarityScore);

    [HttpPost]
    public async Task<IActionResult> SearchAsync(
        [FromBody] SearchRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Query))
        {
            return BadRequest(new { message = "Query text is required." });
        }

        var topK = Math.Clamp(request.TopK, 1, 25);
        var queryVector = await GenerateQueryEmbeddingAsync(request.Query, cancellationToken);

        var baseQuery =
            from chunk in dbContext.DocumentChunks.AsNoTracking()
            join doc in dbContext.Documents.AsNoTracking()
                on chunk.DocumentId equals doc.Id
            where chunk.Embedding != null
                && (!request.DocumentId.HasValue || chunk.DocumentId == request.DocumentId.Value)
            let distance = chunk.Embedding!.CosineDistance(queryVector)
            orderby distance
            select new
            {
                chunk.Id,
                chunk.DocumentId,
                doc.FileName,
                chunk.PageNumber,
                chunk.ChunkIndex,
                chunk.Content,
                Distance = (double)distance
            };

        var rows = await baseQuery.Take(topK).ToListAsync(cancellationToken);

        var results = rows.Select(r => new SearchResultItem(
            r.Id,
            r.DocumentId,
            r.FileName,
            r.PageNumber,
            r.ChunkIndex,
            r.Content,
            r.Distance,
            Math.Round(1.0 - r.Distance, 4))).ToList();

        return Ok(results);
    }

    private async Task<Vector> GenerateQueryEmbeddingAsync(
        string prompt,
        CancellationToken cancellationToken)
    {
        var baseUrl = configuration["Ollama:BaseUrl"] ?? "http://localhost:11434";
        var model = configuration["Ollama:EmbeddingModel"] ?? "nomic-embed-text";

        var client = httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(baseUrl);

        using var response = await client.PostAsJsonAsync(
            "/api/embeddings",
            new { model, prompt },
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<OllamaEmbeddingResponse>(cancellationToken);
        if (payload?.Embedding is null || payload.Embedding.Length == 0)
        {
            throw new InvalidOperationException("Ollama returned an empty embedding vector.");
        }

        return new Vector(payload.Embedding);
    }

    private sealed record OllamaEmbeddingResponse(float[]? Embedding);
}