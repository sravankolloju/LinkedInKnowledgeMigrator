namespace LinkedInKnowledgeMigrator.Services;

using LinkedInKnowledgeMigrator.Configuration;

public static class Logger
{
    private static string? _logDir;
    private static string? _logFile;

    private static string LogDir
    {
        get
        {
            if (_logDir == null)
            {
                var config = ConfigLoader.Current;
                string logDirName = config.Paths?.LogDirectory ?? "Logs";
                _logDir = Path.Combine(AppContext.BaseDirectory, logDirName);
                Directory.CreateDirectory(_logDir);
            }
            return _logDir;
        }
    }

    private static string LogFile
    {
        get
        {
            if (_logFile == null)
            {
                var config = ConfigLoader.Current;
                string logFileName = config.Paths?.LogFileName ?? "migration.log";
                _logFile = Path.Combine(LogDir, logFileName);
            }
            return _logFile;
        }
    }

    static Logger()
    {
        try
        {
            Directory.CreateDirectory(LogDir);
        }
        catch { }
    }

    public static void Info(string message)
    {
        Write("INFO", message);
    }

    public static void Warn(string message)
    {
        Write("WARN", message);
    }

    public static void Error(string message)
    {
        Write("ERROR", message);
    }

    private static void Write(string level, string message)
    {
        try
        {
            File.AppendAllText(
                LogFile,
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {level}  {message}\n");
        }
        catch
        {
            // never block app due to logging
        }
    }
}
