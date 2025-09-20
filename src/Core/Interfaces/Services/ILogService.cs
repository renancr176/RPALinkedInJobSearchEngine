using Core.Models;

namespace Core.Interfaces.Services;

public interface ILogService
{
    Task LogAsync(LogModel message);
    Task LogAsync(Exception ex);
}