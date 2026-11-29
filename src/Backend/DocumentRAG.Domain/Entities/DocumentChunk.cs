using Pgvector;

namespace DocumentRAG.Domain.Entities;

public sealed class DocumentChunk
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid DocumentId { get; set; }
    public int PageNumber { get; set; }
    public int ChunkIndex { get; set; }
    public required string Content { get; set; }
    public Vector? Embedding { get; set; }

    public Document Document { get; set; } = null!;
}
