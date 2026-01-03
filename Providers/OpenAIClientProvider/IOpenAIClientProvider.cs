using OpenAI;
using OpenAI.Chat;
using OpenAI.Embeddings;

namespace RAGAIApp.Providers.OllamaClientProvider;

public interface IOpenAIClientProvider
{
    ChatClient GetChatClient();

    EmbeddingClient GetEmbeddingClient();

}