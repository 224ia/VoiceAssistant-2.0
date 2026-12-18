using System.ClientModel;
using Microsoft.Extensions.AI;
using OpenAI;

namespace VoiceAssistant_2._0;

public static class LlmFactory
{
    public static IChatClient Create(string model)
    {
        var apiKey = Environment.GetEnvironmentVariable("GROQ_API_KEY");
        if (apiKey is null)
        {
            Logger.Error("GROQ_API_KEY is not set");
            throw new InvalidOperationException("GROQ_API_KEY is not set");
        }

        var client = new OpenAIClient(
            new ApiKeyCredential(apiKey),
            new OpenAIClientOptions { Endpoint = new Uri("https://api.groq.com/openai/v1") });

        Logger.Info("LLM Client created");
        return client.GetChatClient(model).AsIChatClient();
    }
}