using OpenAI;
using OpenAI.Chat;
using Microsoft.Extensions.Options;
using RAGAIApp.Providers.OllamaClientProvider;

namespace RAGAIApp.Services;

public class RagService
{
    private readonly EmbeddingService _embeddingService;
    private readonly VectorStoreService _store;

    private readonly IOpenAIClientProvider _clientProvider;

    public RagService(
        EmbeddingService embedding,
        VectorStoreService store,
        IOpenAIClientProvider clientProvider)
    {
        _embeddingService = embedding;
        _store = store;
        _clientProvider = clientProvider;
    }

    public async Task<string> AskAsync(string question)
    {
        // 1. Embed question
        var qEmbed = await _embeddingService.CreateEmbeddingAsync(question);

        // 2. Vector search
        var matches = await _store.SearchAsync(qEmbed);

        var context = string.Join("\n\n", matches.Select(m => m.content));

        // Build messages: system instructions + context + user question
        var messages = new ChatMessage[]
        {
        new SystemChatMessage(
            "ONLY use the exact text in the provided context. " +
    "Do NOT add explanations, examples, or information not in the context. " +
    "If the answer cannot be formed from the context, reply 'I don't know'."),

        new SystemChatMessage($"Context:\n<<<\n{context}\n>>>"),

        new UserChatMessage(question)
        };

        // Call the correct method on ChatClient
        var chatClient = _clientProvider.GetChatClient();
        var response = await chatClient.CompleteChatAsync(messages);


        return response.Value.Content[0].Text;
    }
}
