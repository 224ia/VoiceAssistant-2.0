namespace VoiceAssistant_2._0;

public static class Logger
{
    public static bool IsDebug { get; set; }

    private static readonly string ProjectPath = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
    private const string LogFolderName = "log";
    private static readonly string LogFolderPath = Path.Combine(ProjectPath, LogFolderName); 
    
    private static void Log(LogLevel level, string message)
    {
        if (!Directory.Exists(LogFolderPath))
        {
            Directory.CreateDirectory(LogFolderPath);
        }
        
        var time = DateTime.Now.ToString("HH:mm:ss.fff");
        var output = $"[{time}] [{level}]: {message}\n";

        // if (level == LogLevel.Error)
        // {
        //     Console.ForegroundColor = ConsoleColor.Red;
        //     Console.Error.Write(output);
        //     Console.ResetColor();
        // }
        // else
        // {
        //     Console.Write(output);
        // }

        var date = DateTime.Today.ToString("dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
        var logPath = Path.Combine(LogFolderPath, $"{date}.txt");
        File.AppendAllText(logPath, output);
    }
    
    public static void Info(string message)
    {
        Log(LogLevel.Info, message);
    }
    
    public static void Warn(string message)
    {
        Log(LogLevel.Warn, message);
    }
    
    public static void Error(string message)
    {
        Log(LogLevel.Error, message);
    }
    
    // public static void Error(Exception exception)
    // {
    //     Log(LogLevel.Error, exception.Message);
    //     throw exception;
    // }
    
    public static void Debug(string message)
    {
        if (IsDebug) Log(LogLevel.Debug, message);
    }
    
    private enum LogLevel
    {
        Info, Warn, Error, Debug
    }
}