namespace SmartDocsRAG.API.Services.Interfaces
{
    public interface IEmbeddingService
    {
        Task<List<float>> GenerateEmbedding(string text);
    }
}
