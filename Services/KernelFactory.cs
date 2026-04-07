using System;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace SmartDocsRAG.API.Services
{
    /// <summary>
    /// Small factory helper to create a Semantic Kernel instance.
    /// Note: the project currently does not use the kernel; either remove this class
    /// or wire it into DI (e.g. register a singleton Kernel created from configuration).
    /// </summary>
    public static class KernelFactory
    {
        public static Kernel CreateKernel(string apiKey, string? modelId = null)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new ArgumentException("A non-empty apiKey is required to create the kernel.", nameof(apiKey));
            }

            if (string.IsNullOrWhiteSpace(modelId))
            {
                modelId = "gemini-2.5-flash";
            }

            var builder = Kernel.CreateBuilder();

            // Register custom GeminiChatCompletionService as the chat completion provider
            builder.Services.AddSingleton<IChatCompletionService>(_ => new GeminiChatCompletionService(apiKey, modelId));
            return builder.Build();
        }
    }
}
