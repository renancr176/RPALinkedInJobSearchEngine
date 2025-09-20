using System.ComponentModel.DataAnnotations;

namespace RPALinkedInJobSearchEngine.Options;

public class SchedulerOptions
{
    public static string sectionKey = "Scheduler";

    public IEnumerable<SchedulerJobConfig> JobConfigs { get; set; } = new List<SchedulerJobConfig>();
}

public class SchedulerJobConfig
{
    [Required]
    public string JobName { get; set; }

    [Required]
    public IEnumerable<SchedulerJobTriggerConfig> TriggerConfigs { get; set; } = new List<SchedulerJobTriggerConfig>();
}

public class SchedulerJobTriggerConfig
{
    [Required]
    public string StartingDailyAt { get; set; } = "0:00:00:00,0000000";

    [Required]
    public string EndingDailyAt { get; set; } = "0:23:59:59,4775807";

    /// <summary>
    /// Default -1 = repeat forever
    /// </summary>
    [Required]
    [Range(-1, int.MaxValue)]
    public int Repeat { get; set; } = -1;

    [Required]
    [Range(1, int.MaxValue)]
    public int WithIntervalSeconds { get; set; } = 60;

    public IEnumerable<DayOfWeek>? OnDaysOfTheWeek { get; set; }
}