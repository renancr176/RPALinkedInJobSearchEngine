using Core.Enums;
using Core.Interfaces.Services;
using Core.Models;
using Quartz;
using RPALinkedInJobSearchEngine.Interfaces.Services;

namespace RPALinkedInJobSearchEngine.Scheduler.Jobs;

[DisallowConcurrentExecution]
public class LinkedInJobSearchJob : IJob
{
    private readonly ILogService _logService;
    private readonly ILinkedInService _linkedInService;

    public LinkedInJobSearchJob(ILogService logService, ILinkedInService linkedInService)
    {
        _logService = logService;
        _linkedInService = linkedInService;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            await _logService.LogAsync(new LogModel($"Started {nameof(LinkedInJobSearchJob)}", LogLevelEnum.INFO));
            await _linkedInService.JobSearchAsync();
            await _logService.LogAsync(new LogModel($"End {nameof(LinkedInJobSearchJob)}", LogLevelEnum.INFO));
        }
        catch (Exception e)
        {
            await _logService.LogAsync(e);
        }
    }
}