using Core.Enums;

namespace Core.Models;

public class LogModel
{
    public string Message { get; set; }
    public LogLevelEnum? LogLevel { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;

    public LogModel(string message, LogLevelEnum? logLevel = null)
    {
        Message = message;
        LogLevel = logLevel;
    }
}