namespace SmartDocsRAG.API.Services.Interfaces
{
    public interface IPdfParser
    {
        Task<string> ExtractTextAsync(Stream pdfStream);
    }
}
