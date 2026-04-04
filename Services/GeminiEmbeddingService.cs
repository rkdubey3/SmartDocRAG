namespace SmartDocsRAG.API.Services
{
    using SmartDocsRAG.API.Services.Interfaces;
    using System.Text;
    using System.Text.Json;

    public class GeminiEmbeddingService : IEmbeddingService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GeminiEmbeddingService(IConfiguration config)
        {
            _httpClient = new HttpClient();
            _apiKey = config["Gemini:ApiKey"];
        }

        public async Task<List<float>> GenerateEmbedding(string text)
        {
            var body = new
            {
                content = new
                {
                    parts = new[] { new { text = text } }
                }
            };

            var response = await _httpClient.PostAsync(
                $"https://generativelanguage.googleapis.com/v1beta/models/gemini-embedding-001:embedContent?key={_apiKey}",
                new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
            );

            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            var values = doc.RootElement
                .GetProperty("embedding")
                .GetProperty("values");

            return values.EnumerateArray().Select(x => x.GetSingle()).ToList();
        }
    }
}
