using System.ClientModel;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;
using OpenAI.Embeddings;

namespace RAGAIApp.Providers.OllamaClientProvider;

public class OpenAIClientProvider : IOpenAIClientProvider
{

    private readonly OpenAIClient _openAIClient;
    private readonly IOptions<OpenAISettings> _options;

    private ChatClient? _chatClient;
    private EmbeddingClient? _embeddingClient;

    public OpenAIClientProvider(IOptions<OpenAISettings> options)
    {
        _options = options;
        if (string.IsNullOrWhiteSpace(_options?.Value?.BaseUrl))
            throw new InvalidOperationException("OpenAI BaseUrl is missing");

        _options = options;
        _openAIClient = new OpenAIClient(
             new ApiKeyCredential(_options.Value.ApiKey),
             new OpenAIClientOptions
             {
                 Endpoint = new Uri(_options.Value.BaseUrl)
             });
    }

    public ChatClient GetChatClient()
    {
        if (string.IsNullOrWhiteSpace(_options?.Value?.Model))
            throw new InvalidOperationException("OpenAI Model is missing.");
        return _chatClient ??= _openAIClient.GetChatClient(_options.Value.Model);
    }

    public EmbeddingClient GetEmbeddingClient()
    {
        if (string.IsNullOrWhiteSpace(_options?.Value?.EmbeddingModel))
            throw new InvalidOperationException("OpenAI Embedding model is missing.");
        return _embeddingClient ??= _openAIClient.GetEmbeddingClient(_options.Value.EmbeddingModel);
    }
}