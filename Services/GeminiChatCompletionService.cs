using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using System.Text;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.SemanticKernel.Services;

namespace SmartDocsRAG.API.Services
{
    public class GeminiChatCompletionService : IChatCompletionService
    {
        private readonly string _apiKey;
        private readonly string _modelId;
        private readonly HttpClient _httpClient;

        public GeminiChatCompletionService(string apiKey, string modelId = "gemini-2.5-flash")
        {
            _apiKey = apiKey;
            _modelId = modelId;
            _httpClient = new HttpClient();
        }

        IReadOnlyDictionary<string, object?> IAIService.Attributes => throw new NotImplementedException();

        public async Task<ChatMessageContent> GetChatMessageContentAsync(ChatHistory chat, Kernel? kernel = null, PromptExecutionSettings? settings = null, CancellationToken cancellationToken = default)
        {
            var prompt = chat.LastOrDefault()?.Content ?? string.Empty;
            var body = new
            {
                contents = new[]
                {
                    new {
                        parts = new[] { new { text = prompt } }
                    }
                }
            };

            var response = await _httpClient.PostAsync(
                $"https://generativelanguage.googleapis.com/v1beta/models/{_modelId}:generateContent?key={_apiKey}",
                new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json"),
                cancellationToken
            );

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            using var doc = JsonDocument.Parse(json);
            var text = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return new ChatMessageContent(AuthorRole.Assistant, text);
        }

        public async Task<IReadOnlyList<ChatMessageContent>> GetChatMessageContentsAsync(ChatHistory chatHistory, PromptExecutionSettings? executionSettings = null, Kernel? kernel = null, CancellationToken cancellationToken = default)
        {
            var content = await GetChatMessageContentAsync(chatHistory, kernel, executionSettings, cancellationToken);
            return new List<ChatMessageContent> { content };
        }

        public IAsyncEnumerable<StreamingChatMessageContent> GetStreamingChatMessageContentsAsync(ChatHistory chatHistory, PromptExecutionSettings? executionSettings = null, Kernel? kernel = null, CancellationToken cancellationToken = default)
        {
            // Streaming is not implemented for this service.
            throw new NotSupportedException("Streaming chat completion is not supported by GeminiChatCompletionService.");
        }
    }
}
