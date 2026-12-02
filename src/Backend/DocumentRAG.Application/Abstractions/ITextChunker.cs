namespace DocumentRAG.Application.Abstractions;

public interface ITextChunker
{
    IReadOnlyList<string> ChunkText(string text, int chunkSize = 1000, int overlap = 150);
}