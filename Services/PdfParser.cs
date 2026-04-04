using SmartDocsRAG.API.Services.Interfaces;
using UglyToad.PdfPig;

namespace SmartDocsRAG.API.Services
{
    public class PdfParser : IPdfParser
    {
        public async Task<string> ExtractTextAsync(Stream pdfStream)
        {
            using var document = PdfDocument.Open(pdfStream);
            var text = "";

            foreach (var page in document.GetPages())
            {
                text += page.Text + "\n";
            }

            return await Task.FromResult(text);
        }
    }
}
