namespace SmartDocsRAG.API.Models
{
    public class VectorRecord
    {
        public string Id { get; set; }
        public string Text { get; set; }
        public List<float> Embedding { get; set; }
    }
}
