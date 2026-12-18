namespace VoiceAssistant_2._0;

public interface IInputProvider
{
    public Task<string?> CheckInput(CancellationToken ct = default);
}