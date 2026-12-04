using DocumentRAG.Infrastructure.Processing;
using Xunit;

namespace DocumentRAG.UnitTests;

public sealed class SlidingWindowTextChunkerTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\r\n\t")]
    public void ChunkText_NullOrWhitespace_ReturnsEmptyList(string input)
    {
        var chunker = new SlidingWindowTextChunker();

        var chunks = chunker.ChunkText(input);

        Assert.Empty(chunks);
    }

    [Fact]
    public void ChunkText_ShorterThanChunkSize_ReturnsSingleChunk()
    {
        var chunker = new SlidingWindowTextChunker();
        const string text = "Short document content for semantic search.";

        var chunks = chunker.ChunkText(text, chunkSize: 100, overlap: 20);

        Assert.Single(chunks);
        Assert.Equal(text, chunks[0]);
    }

    [Fact]
    public void ChunkText_LongerThanChunkSize_ProducesOverlappingChunks()
    {
        var chunker = new SlidingWindowTextChunker();
        const string text = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

        var chunks = chunker.ChunkText(text, chunkSize: 20, overlap: 5);

        Assert.True(chunks.Count > 1);
        Assert.Equal(text[..20], chunks[0]);

        for (var i = 1; i < chunks.Count; i++)
        {
            var previousTail = chunks[i - 1][^5..];
            Assert.StartsWith(previousTail, chunks[i]);
        }
    }
}
