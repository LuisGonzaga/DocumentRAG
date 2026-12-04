using DocumentRAG.Application.Abstractions;
using DocumentRAG.Application.Events;
using DocumentRAG.Domain.Entities;
using DocumentRAG.Infrastructure.Persistence;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DocumentRAG.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DocumentsController(
    DocumentRagDbContext dbContext,
    IFileStorageService fileStorageService,
    IPublishEndpoint publishEndpoint,
    ILogger<DocumentsController> logger) : ControllerBase
{
    private const long MaxFileSizeBytes = 50L * 1024 * 1024; // 50 MB

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf",
        ".txt",
        ".md",
        ".docx"
    };

    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxFileSizeBytes)]
    public async Task<IActionResult> UploadAsync(
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new { message = "A non-empty file is required." });
        }

        if (file.Length > MaxFileSizeBytes)
        {
            return BadRequest(new { message = "File size exceeds the 50 MB limit." });
        }

        var safeFileName = Path.GetFileName(file.FileName);
        var extension = Path.GetExtension(safeFileName);

        if (string.IsNullOrWhiteSpace(safeFileName) || !AllowedExtensions.Contains(extension))
        {
            return BadRequest(new
            {
                message = "Unsupported file extension. Allowed types: .pdf, .txt, .md, .docx."
            });
        }

        var contentType = string.IsNullOrWhiteSpace(file.ContentType)
            ? "application/octet-stream"
            : file.ContentType;

        string storagePath;
        await using var stream = file.OpenReadStream();
        storagePath = await fileStorageService.SaveAsync(stream, safeFileName, cancellationToken);

        var document = new Document
        {
            FileName = safeFileName,
            StoragePath = storagePath,
            ContentType = contentType,
            FileSizeBytes = file.Length,
            Status = DocumentStatus.Uploaded
        };

        dbContext.Documents.Add(document);
        await dbContext.SaveChangesAsync(cancellationToken);

        await publishEndpoint.Publish(
            new DocumentUploadedEvent(
                document.Id,
                document.StoragePath,
                document.FileName,
                document.CreatedAtUtc),
            cancellationToken);

        logger.LogInformation(
            "Uploaded document {DocumentId} ({FileName}) to {StoragePath} and published DocumentUploadedEvent.",
            document.Id,
            document.FileName,
            document.StoragePath);

        return Accepted(new
        {
            document.Id,
            document.FileName,
            document.StoragePath,
            document.ContentType,
            document.FileSizeBytes,
            document.Status,
            document.CreatedAtUtc
        });
    }
    [HttpGet]
    public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
    {
        var documents = await dbContext.Documents
            .AsNoTracking()
            .OrderByDescending(d => d.CreatedAtUtc)
            .Select(d => new
            {
                d.Id,
                d.FileName,
                d.ContentType,
                d.FileSizeBytes,
                d.Status,
                d.CreatedAtUtc,
                ChunkCount = dbContext.DocumentChunks.Count(c => c.DocumentId == d.Id)
            })
            .ToListAsync(cancellationToken);

        return Ok(documents);
    }
}
