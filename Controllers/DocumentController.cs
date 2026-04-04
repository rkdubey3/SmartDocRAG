using Microsoft.AspNetCore.Mvc;
using SmartDocsRAG.API.Models;
using SmartDocsRAG.API.Services;
using SmartDocsRAG.API.Services.Interfaces;

namespace SmartDocsRAG.API.Controllers
{
    [ApiController]
    [Route("api/document")]
    public class DocumentController : ControllerBase
    {
        private readonly IChunkingService _chunkingService;
        private readonly IEmbeddingService _embeddingService;
        private readonly IVectorStore _vectorStore;
        private readonly IPdfParser _pdfParser;

        public DocumentController(
            IChunkingService chunkingService,
            IEmbeddingService embeddingService,
            IVectorStore vectorStore,
            IPdfParser pdfParser)
        {
            _chunkingService = chunkingService;
            _embeddingService = embeddingService;
            _vectorStore = vectorStore;
            _pdfParser = pdfParser;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            string text;

            if (file.FileName.EndsWith(".pdf"))
            {
                text = await _pdfParser.ExtractTextAsync(file.OpenReadStream());
            }
            else
            {
                using var reader = new StreamReader(file.OpenReadStream());
                text = await reader.ReadToEndAsync();
            }

            var chunks = _chunkingService.Chunk(text);

            foreach (var chunk in chunks)
            {
                var embedding = await _embeddingService.GenerateEmbedding(chunk);

                _vectorStore.Add(new VectorRecord
                {
                    Id = Guid.NewGuid().ToString(),
                    Text = chunk,
                    Embedding = embedding
                });
            }

            return Ok("Processed");
        }
    }
}
