namespace SmartDocsRAG.API.Services.Interfaces
{
    public interface IRagService
    {
        Task<string> AskAsync(string query);
    }
}
