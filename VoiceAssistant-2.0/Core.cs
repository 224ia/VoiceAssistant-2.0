using Microsoft.Extensions.AI;

namespace VoiceAssistant_2._0;

public class Core(IInputProvider inputProvider, IChatClient chat)
{
    private const string FirstMessage = """
                                        You are a helpful assistant. Answer briefly.
                                        Your task is to write a cmd command for the request. You return only the command, nothing else
                                        """;

    private readonly List<ChatMessage> _history = [];
    
    public async Task Start()
    {
        _history.Add(new ChatMessage(ChatRole.System, FirstMessage));

        while (true)
        {
            var input = await inputProvider.CheckInput();
            if (input is null) break;
            await ProcessInput(input);
        }
    }

    private async Task ProcessInput(string input)
    {
        _history.Add(new ChatMessage(ChatRole.User, input));
        Logger.Info($"User: {input}");

        var response = await chat.GetResponseAsync(_history);
        Logger.Info($"Assistant: {response.Text}");
        Console.WriteLine(response.Text);

        _history.AddRange(response.Messages);
        Logger.Debug(string.Join("\n\t", _history.Select(message => $"{message.Role}: {message.Text}")));
    }
}