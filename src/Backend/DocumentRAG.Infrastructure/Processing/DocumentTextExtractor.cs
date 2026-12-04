using System.Text;
using DocumentRAG.Application.Abstractions;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace DocumentRAG.Infrastructure.Processing;

public sealed class DocumentTextExtractor : IDocumentTextExtractor
{
    private static readonly HashSet<string> PlainTextExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".txt", ".md", ".markdown", ".csv", ".log", ".json", ".xml"
    };

    public async Task<IReadOnlyList<ExtractedSection>> ExtractAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);

        var extension = Path.GetExtension(fileName);
        var isPdf = string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase)
                 || string.Equals(contentType, "application/pdf", StringComparison.OrdinalIgnoreCase);

        if (isPdf)
        {
            return ExtractPdfSections(content, fileName, cancellationToken);
        }

        var isPlainText = PlainTextExtensions.Contains(extension)
                       || (!string.IsNullOrWhiteSpace(contentType)
                           && contentType.StartsWith("text/", StringComparison.OrdinalIgnoreCase));

        if (!isPlainText)
        {
            throw new NotSupportedException(
                $"Unsupported document format '{fileName}' (Content-Type: '{contentType}').");
        }

        return await ExtractPlainTextSectionAsync(content, cancellationToken);
    }

    private static IReadOnlyList<ExtractedSection> ExtractPdfSections(
        Stream content,
        string fileName,
        CancellationToken cancellationToken)
    {
        using var memoryStream = new MemoryStream();
        content.CopyTo(memoryStream);
        memoryStream.Position = 0;

        using var document = PdfDocument.Open(memoryStream);
        var sections = new List<ExtractedSection>(document.NumberOfPages);

        foreach (var page in document.GetPages())
        {
            cancellationToken.ThrowIfCancellationRequested();

            var rawText = ContentOrderTextExtractor.GetText(page) ?? string.Empty;
            var normalized = rawText.Replace("\r\n", "\n").Trim();

            if (!string.IsNullOrWhiteSpace(normalized))
            {
                sections.Add(new ExtractedSection(page.Number, normalized));
            }
        }

        if (sections.Count == 0)
        {
            throw new InvalidOperationException(
                $"No extractable text found in '{fileName}'. The PDF may be scanned/image-only or empty.");
        }

        return sections;
    }

    private static async Task<IReadOnlyList<ExtractedSection>> ExtractPlainTextSectionAsync(
        Stream content,
        CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(
            content,
            Encoding.UTF8,
            detectEncodingFromByteOrderMarks: true,
            leaveOpen: true);

        var text = (await reader.ReadToEndAsync(cancellationToken))
            .Replace("\r\n", "\n")
            .Trim();

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new InvalidOperationException("Document contains no extractable text.");
        }

        return [new ExtractedSection(PageNumber: 1, Text: text)];
    }
}