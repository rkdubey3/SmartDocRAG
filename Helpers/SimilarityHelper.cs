namespace SmartDocsRAG.API.Helpers
{
    public static class SimilarityHelper
    {
        public static float CosineSimilarity(List<float> v1, List<float> v2)
        {
            float dot = 0, mag1 = 0, mag2 = 0;

            for (int i = 0; i < v1.Count; i++)
            {
                dot += v1[i] * v2[i];
                mag1 += v1[i] * v1[i];
                mag2 += v2[i] * v2[i];
            }

            return dot / (MathF.Sqrt(mag1) * MathF.Sqrt(mag2));
        }
    }
}
