using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Embeddings;
using RAGAIApp.Providers.OllamaClientProvider;

namespace RAGAIApp.Services;

public class EmbeddingService
{
     private readonly IOpenAIClientProvider _clientProvider;

    public EmbeddingService(IOpenAIClientProvider clientProvider)
    {
        _clientProvider = clientProvider;
    }

    public async Task<float[]> CreateEmbeddingAsync(string text)
    {
        var embeddingClient = _clientProvider.GetEmbeddingClient();
        var result = await embeddingClient.GenerateEmbeddingAsync(text);

        return result.Value.ToFloats().ToArray();
    }
}