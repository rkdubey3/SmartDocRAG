using SmartDocsRAG.API.Services.Interfaces;
using System.Text;
using System.Text.Json;

namespace SmartDocsRAG.API.Services
{
    public class GeminiLlmService : ILlmService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GeminiLlmService(IConfiguration config)
        {
            _httpClient = new HttpClient();
            _apiKey = config["Gemini:ApiKey"];
        }

        public async Task<string> GenerateAsync(string prompt)
        {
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
                $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}",
                new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
            );

            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            return doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();
        }
    }
}
