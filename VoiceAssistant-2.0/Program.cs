using VoiceAssistant_2._0;

Logger.IsDebug = true;

IInputProvider inputProvider = new ConsoleInput();
var chat = LlmFactory.Create("openai/gpt-oss-120b");

var core = new Core(inputProvider, chat);

await core.Start();