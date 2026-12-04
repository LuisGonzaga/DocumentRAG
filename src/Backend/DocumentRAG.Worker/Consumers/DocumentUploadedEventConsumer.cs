using DocumentRAG.Application.Abstractions;
using DocumentRAG.Application.Events;
using DocumentRAG.Domain.Entities;
using DocumentRAG.Infrastructure.Persistence;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Pgvector;

namespace DocumentRAG.Worker.Consumers;

public sealed class DocumentUploadedEventConsumer(
    DocumentRagDbContext dbContext,
    IFileStorageService fileStorageService,
    IDocumentTextExtractor textExtractor,
    ITextChunker textChunker,
    IEmbeddingGenerator embeddingGenerator,
    ILogger<DocumentUploadedEventConsumer> logger) : IConsumer<DocumentUploadedEvent>
{
    public async Task Consume(ConsumeContext<DocumentUploadedEvent> context)
    {
        var message = context.Message;
        var ct = context.CancellationToken;

        var document = await dbContext.Documents
            .Include(d => d.Chunks)
            .FirstOrDefaultAsync(d => d.Id == message.DocumentId, ct);

        if (document is null)
        {
            logger.LogWarning(
                "Document {DocumentId} not found when consuming DocumentUploadedEvent.",
                message.DocumentId);
            return;
        }

        try
        {
            document.Status = DocumentStatus.Extracting;
            document.ErrorMessage = null;
            await dbContext.SaveChangesAsync(ct);

            IReadOnlyList<ExtractedSection> sections;
            await using (var stream = await fileStorageService.OpenReadAsync(document.StoragePath, ct))
            {
                sections = await textExtractor.ExtractAsync(
                    stream,
                    document.FileName,
                    document.ContentType,
                    ct);
            }

            document.Status = DocumentStatus.Chunking;
            await dbContext.SaveChangesAsync(ct);

            if (document.Chunks.Count > 0)
            {
                dbContext.DocumentChunks.RemoveRange(document.Chunks);
                await dbContext.SaveChangesAsync(ct);
            }

            var chunkDrafts = new List<(int PageNumber, int ChunkIndex, string Content)>();
            var globalChunkIndex = 0;

            foreach (var section in sections)
            {
                var pieces = textChunker.ChunkText(section.Text);
                foreach (var piece in pieces)
                {
                    if (!string.IsNullOrWhiteSpace(piece))
                    {
                        chunkDrafts.Add((section.PageNumber, globalChunkIndex++, piece));
                    }
                }
            }

            document.Status = DocumentStatus.Embedding;
            await dbContext.SaveChangesAsync(ct);

            var newChunks = new List<DocumentChunk>(chunkDrafts.Count);
            foreach (var draft in chunkDrafts)
            {
                var embeddingArray = await embeddingGenerator.GenerateEmbeddingAsync(draft.Content, ct);
                newChunks.Add(new DocumentChunk
                {
                    DocumentId = document.Id,
                    PageNumber = draft.PageNumber,
                    ChunkIndex = draft.ChunkIndex,
                    Content = draft.Content,
                    Embedding = new Vector(embeddingArray)
                });
            }

            await dbContext.DocumentChunks.AddRangeAsync(newChunks, ct);

            document.Status = DocumentStatus.Indexed;
            document.ProcessedAtUtc = DateTime.UtcNow;
            document.ErrorMessage = null;

            await dbContext.SaveChangesAsync(ct);

            logger.LogInformation(
                "Indexed document {DocumentId} ({FileName}) into {ChunkCount} chunks.",
                document.Id,
                document.FileName,
                newChunks.Count);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed processing document {DocumentId} ({FileName}).",
                document.Id,
                document.FileName);

            document.Status = DocumentStatus.Failed;
            document.ErrorMessage = Truncate(ex.Message, 2000);

            try
            {
                await dbContext.SaveChangesAsync(CancellationToken.None);
            }
            catch (Exception saveEx)
            {
                logger.LogError(
                    saveEx,
                    "Failed persisting Failed status for document {DocumentId}.",
                    document.Id);
            }

            throw;
        }
    }

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];
}