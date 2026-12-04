using DocumentRAG.Domain.Entities;
using Xunit;

namespace DocumentRAG.UnitTests;

public sealed class DocumentDomainTests
{
    [Fact]
    public void DocumentStatus_ExpectedMembersExist()
    {
        var values = Enum.GetValues<DocumentStatus>();

        Assert.Contains(DocumentStatus.Uploaded, values);
        Assert.Contains(DocumentStatus.Indexed, values);
        Assert.Contains(DocumentStatus.Failed, values);
    }

    [Fact]
    public void DocumentAndChunk_CanAssignProperties()
    {
        var docId = Guid.NewGuid();
        var document = new Document
        {
            Id = docId,
            FileName = "notes.pdf",
            StoragePath = "storage/notes.pdf",
            ContentType = "application/pdf",
            Status = DocumentStatus.Uploaded
        };

        var chunk = new DocumentChunk
        {
            DocumentId = docId,
            Content = "Sample chunk text"
        };

        Assert.Equal(docId, document.Id);
        Assert.Equal("notes.pdf", document.FileName);
        Assert.Equal("storage/notes.pdf", document.StoragePath);
        Assert.Equal("application/pdf", document.ContentType);
        Assert.Equal(DocumentStatus.Uploaded, document.Status);
        Assert.Equal(docId, chunk.DocumentId);
        Assert.Equal("Sample chunk text", chunk.Content);
    }
}
