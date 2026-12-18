using VoiceAssistant_2._0;

IInputProvider inputProvider = new ConsoleInput();
var core = new Core(inputProvider, "openai/gpt-oss-120b");
core.Start();