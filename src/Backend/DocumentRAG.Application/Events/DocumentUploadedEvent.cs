namespace DocumentRAG.Application.Events;

public sealed record DocumentUploadedEvent(
    Guid DocumentId,
    string StoragePath,
    string FileName,
    DateTime UploadedAtUtc);