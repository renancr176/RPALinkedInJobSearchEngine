using System.Reflection;

namespace Core.Options;

public class LogServiceOptions
{
    public static string sectionKey = "LogService";
    public bool LogToFile { get; set; }
    public string? LogFileName { get; set; } = $"LOG_{Assembly.GetExecutingAssembly().GetName().Name}.log";
    public string? LogFilePath { get; set; } = Directory.GetCurrentDirectory();
    public string FullFilePath => $"{(!string.IsNullOrEmpty(LogFilePath) ? LogFilePath : Directory.GetCurrentDirectory())}{Path.DirectorySeparatorChar}{LogFileName}";
}