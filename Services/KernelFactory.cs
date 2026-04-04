using Microsoft.SemanticKernel;

namespace SmartDocsRAG.API.Services
{
    public static class KernelFactory
    {
        public static Kernel CreateKernel(string apiKey)
        {
            var builder = Kernel.CreateBuilder();

            builder.AddOpenAIChatCompletion(
                modelId: "gpt-4o-mini", // placeholder if you want fallback
                apiKey: "dummy"
            );

            return builder.Build();
        }
    }
}
