using System.Text;

namespace VoiceAssistant_2._0;

public class ConsoleInput : IInputProvider
{
    public ConsoleInput()
    {
        Console.OutputEncoding = Encoding.UTF8;
    }
    
    public async Task<string?> CheckInput(CancellationToken ct = default)
    {
        Console.Write("> ");
        var input = await Task.Run(Console.ReadLine, ct);
        return string.IsNullOrWhiteSpace(input) ? null : input;
    }
}