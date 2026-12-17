using System.Text;
using Microsoft.Extensions.AI;
using VoiceAssistant_2._0;

Console.OutputEncoding = Encoding.UTF8;

var chat = LlmFactory.Create("openai/gpt-oss-20b");

var history = new List<ChatMessage>
{
    new(ChatRole.System, "You are a helpful assistant. Answer briefly.")
};

const string beforeInput = """
                           Your task is to write a cmd command for the request. You return only the command, nothing else
                           The request: {0}
                           """;

Logger.IsDebug = true;

while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input)) break;
    input = string.Format(beforeInput, input);
    
    history.Add(new ChatMessage(ChatRole.User, input));
    Logger.Info($"User: {input}");

    var response = await chat.GetResponseAsync(history);
    Logger.Info($"Assistant: {response.Text}");
    Console.WriteLine(response.Text);

    history.AddRange(response.Messages);
    Logger.Debug(string.Join("\n\t", history.Select(message => $"{message.Role}: {message.Text}")));
}