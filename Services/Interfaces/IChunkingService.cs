namespace SmartDocsRAG.API.Services.Interfaces
{
    public interface IChunkingService
    {
        List<string> Chunk(string text);
    }
}
