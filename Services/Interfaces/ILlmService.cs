namespace SmartDocsRAG.API.Services.Interfaces
{
    public interface ILlmService
    {
        Task<string> GenerateAsync(string prompt);
    }
}
