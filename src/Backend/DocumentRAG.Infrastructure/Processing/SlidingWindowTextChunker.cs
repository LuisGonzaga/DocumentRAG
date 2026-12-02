using DocumentRAG.Application.Abstractions;

namespace DocumentRAG.Infrastructure.Processing;

public sealed class SlidingWindowTextChunker : ITextChunker
{
    public IReadOnlyList<string> ChunkText(string text, int chunkSize = 1000, int overlap = 150)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(chunkSize);
        ArgumentOutOfRangeException.ThrowIfNegative(overlap);
        if (overlap >= chunkSize)
        {
            throw new ArgumentException("Overlap must be smaller than chunkSize.", nameof(overlap));
        }

        var normalized = text.Replace("\r\n", "\n").Trim();
        if (normalized.Length <= chunkSize)
        {
            return [normalized];
        }

        var chunks = new List<string>();
        var step = chunkSize - overlap;
        var start = 0;

        while (start < normalized.Length)
        {
            var length = Math.Min(chunkSize, normalized.Length - start);
            var end = start + length;

            if (end < normalized.Length)
            {
                var lastSpace = normalized.LastIndexOfAny([' ', '\n', '\t'], end - 1, Math.Min(100, length));
                if (lastSpace > start + (chunkSize / 2))
                {
                    end = lastSpace;
                }
            }

            var slice = normalized[start..end].Trim();
            if (!string.IsNullOrWhiteSpace(slice))
            {
                chunks.Add(slice);
            }

            if (end >= normalized.Length)
            {
                break;
            }

            start = Math.Max(start + 1, end - overlap);
            if (start + step <= end && end - start < step)
            {
                start = Math.Max(start + 1, normalized.Length - chunkSize);
            }
        }

        return chunks;
    }
}