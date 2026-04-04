using SmartDocsRAG.API.Services.Interfaces;

namespace SmartDocsRAG.API.Services
{
    public class ChunkingService : IChunkingService
    {
        public List<string> Chunk(string text)
        {
            return Chunk(text, 300, 50);
        }

        public List<string> Chunk(string text, int chunkSize = 300, int overlap = 50)
        {
            var words = text.Split(' ');
            var chunks = new List<string>();

            for (int i = 0; i < words.Length; i += (chunkSize - overlap))
            {
                var chunk = words.Skip(i).Take(chunkSize);
                chunks.Add(string.Join(" ", chunk));
            }

            return chunks;
        }
    }
}
