using Microsoft.Extensions.AI;

namespace VoiceAssistant_2._0;

public class Core(IInputProvider inputProvider, string model)
{
    private const string BeforeInput = """
                                       Your task is to write a cmd command for the request. You return only the command, nothing else
                                       The request: {0}
                                       """;

    private readonly IChatClient _chat = LlmFactory.Create(model);
    private readonly List<ChatMessage> _history = [];
    
    public void Start()
    {
        Logger.IsDebug = true;
        
        _history.Add(new ChatMessage(ChatRole.System, "You are a helpful assistant. Answer briefly."));

        while (true)
        {
            var result = inputProvider.CheckInput(async s => await ProcessInput(s));
            if (!result) break;
        }
    }

    private async Task ProcessInput(string input)
    {
        input = string.Format(BeforeInput, input);
    
        _history.Add(new ChatMessage(ChatRole.User, input));
        Logger.Info($"User: {input}");

        var response = await _chat.GetResponseAsync(_history);
        Logger.Info($"Assistant: {response.Text}");
        Console.WriteLine(response.Text);

        _history.AddRange(response.Messages);
        Logger.Debug(string.Join("\n\t", _history.Select(message => $"{message.Role}: {message.Text}")));
    }
}