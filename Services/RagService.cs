using SmartDocsRAG.API.Helpers;
using SmartDocsRAG.API.Services.Interfaces;
using System.Text;
using System.Text.Json;

namespace SmartDocsRAG.API.Services
{
    public class RagService : IRagService
    {
        private readonly IEmbeddingService _embeddingService;
        private readonly IVectorStore _vectorStore;
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly CacheService _cacheService;
        private readonly ILlmService _llmService;

        public RagService(IEmbeddingService embeddingService, IVectorStore vectorStore, IConfiguration config, CacheService cacheService, ILlmService llmService)
        {
            _embeddingService = embeddingService;
            _vectorStore = vectorStore;
            _httpClient = new HttpClient();
            _apiKey = config["Gemini:ApiKey"];
            _cacheService = cacheService;
            _llmService = llmService;
        }

        public async Task<string> AskAsync(string query)
        {
            var queryEmbedding = _cacheService.GetOrCreate(
                             $"embed_{query}",
                             () => _embeddingService.GenerateEmbedding(query).Result
                         );

            var topChunks = _vectorStore.GetAll()
                .Select(x => new
                {
                    x.Text,
                    Score = SimilarityHelper.CosineSimilarity(queryEmbedding, x.Embedding)
                })
                .OrderByDescending(x => x.Score)
                .Take(3)
                .Select(x => x.Text);

            var context = string.Join("\n", topChunks);

            var promptTemplate = await File.ReadAllTextAsync("Prompts/rag-prompt.txt");

            var prompt = promptTemplate
                .Replace("{{$context}}", context)
                .Replace("{{$question}}", query);

            var body = new
            {
                contents = new[]
                {
                new {
                    parts = new[] { new { text = prompt } }
                }
            }
            };

            var answer = await _llmService.GenerateAsync(prompt);
            return answer;
        }
    }
}
