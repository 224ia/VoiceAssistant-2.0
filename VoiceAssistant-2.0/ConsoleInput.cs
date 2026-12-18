using System.Text;

namespace VoiceAssistant_2._0;

public class ConsoleInput : IInputProvider
{
    public ConsoleInput()
    {
        Console.OutputEncoding = Encoding.UTF8;
    }
    
    public bool CheckInput(Func<string, Task> callback)
    {
        Console.Write("> ");
        var input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input)) return false;
        callback.Invoke(input);
        return true;
    }
}