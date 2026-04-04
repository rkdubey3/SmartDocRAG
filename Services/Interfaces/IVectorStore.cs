using SmartDocsRAG.API.Models;

namespace SmartDocsRAG.API.Services.Interfaces
{
    public interface IVectorStore
    {
        void Add(VectorRecord record);
        List<VectorRecord> GetAll();
    }
}
