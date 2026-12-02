using System.Text;
using DocumentRAG.Application.Abstractions;

namespace DocumentRAG.Infrastructure.Processing;

public sealed class BasicDocumentTextExtractor : IDocumentTextExtractor
{
    private static readonly HashSet<string> PlainTextExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".txt",
        ".md"
    };

    public async Task<IReadOnlyList<ExtractedSection>> ExtractAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        var ext = Path.GetExtension(fileName);
        if (!PlainTextExtensions.Contains(ext))
        {
            throw new NotSupportedException(
                $"Text extraction for '{ext}' ({fileName}) is not implemented yet. Supported: .txt, .md.");
        }

        using var reader = new StreamReader(content, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, leaveOpen: true);
        var text = await reader.ReadToEndAsync(cancellationToken);

        return string.IsNullOrWhiteSpace(text)
            ? []
            : [new ExtractedSection(1, text)];
    }
}