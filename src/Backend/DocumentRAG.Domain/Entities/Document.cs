namespace DocumentRAG.Domain.Entities;

public sealed class Document
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string FileName { get; set; }
    public required string StoragePath { get; set; }
    public required string ContentType { get; set; }
    public long FileSizeBytes { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Uploaded;
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
    public DateTime? ProcessedAtUtc { get; set; }

    public ICollection<DocumentChunk> Chunks { get; init; } = [];
}
