namespace DocumentRAG.Application.Abstractions;

public sealed record ExtractedSection(int PageNumber, string Text);

public interface IDocumentTextExtractor
{
    Task<IReadOnlyList<ExtractedSection>> ExtractAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default);
}