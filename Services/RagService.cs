using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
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
        private readonly Kernel _kernel;

        public RagService(IEmbeddingService embeddingService, IVectorStore vectorStore, IConfiguration config, CacheService cacheService, ILlmService llmService, Kernel kernel)
        {
            _embeddingService = embeddingService;
            _vectorStore = vectorStore;
            _httpClient = new HttpClient();
            _apiKey = config["Gemini:ApiKey"];
            _cacheService = cacheService;
            _llmService = llmService;
            _kernel = kernel;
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

            // Use Semantic Kernel for LLM call
            try
            {
                var chat = _kernel.GetRequiredService<IChatCompletionService>();
                var history = new ChatHistory();
                history.AddUserMessage(prompt);
                var result = await chat.GetChatMessageContentAsync(history);
                return result?.Content ?? string.Empty;
            }
            catch
            {
                // fallback to existing LLM service if kernel fails
                var answer = await _llmService.GenerateAsync(prompt);
                return answer;
            }
        }
    }
}
