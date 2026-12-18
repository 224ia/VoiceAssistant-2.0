namespace VoiceAssistant_2._0;

public interface IInputProvider
{
    public bool CheckInput(Func<string, Task> callback);
}