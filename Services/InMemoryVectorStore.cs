using SmartDocsRAG.API.Models;
using SmartDocsRAG.API.Services.Interfaces;

namespace SmartDocsRAG.API.Services
{
    public class InMemoryVectorStore : IVectorStore
    {
        private readonly List<VectorRecord> _store = new();

        public void Add(VectorRecord record)
        {
            _store.Add(record);
        }

        public List<VectorRecord> GetAll()
        {
            return _store;
        }
    }
}
