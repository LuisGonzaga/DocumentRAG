namespace DocumentRAG.Domain.Entities;

public enum DocumentStatus
{
    Uploaded = 0,
    Extracting = 1,
    Chunking = 2,
    Embedding = 3,
    Indexed = 4,
    Failed = 5
}
