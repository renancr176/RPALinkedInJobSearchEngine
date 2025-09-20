using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using RPALinkedInJobSearchEngine.Options;
using RPALinkedInJobSearchEngine.Scheduler.Jobs;

namespace RPALinkedInJobSearchEngine.Scheduler;

public static class Scheduler
{
    public static void AddJobs(this IServiceCollection services)
    {
        services.AddScoped<LinkedInJobSearchJob>();
    }

    public static void AddScheduler(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddJobs();

        services.Configure<QuartzOptions>(options =>
        {
            options.Scheduling.IgnoreDuplicates = true; // default: false
            options.Scheduling.OverWriteExistingData = true; // default: true
        });

        //See examples here https://www.quartz-scheduler.net/documentation/quartz-3.x/packages/microsoft-di-integration.html#di-aware-job-factories
        //Cron Expressions https://www.quartz-scheduler.net/documentation/quartz-2.x/tutorial/crontriggers.html
        //Cron expression generator https://crontab.cronhub.io/
        services.AddQuartz(q =>
        {
            #region Config

            q.SchedulerId = Assembly.GetCallingAssembly()?.GetName()?.Name ?? "InnokuMailBoxManagement";
            q.UseMicrosoftDependencyInjectionJobFactory();
            q.UseSimpleTypeLoader();
            q.UseInMemoryStore();
            q.UseDefaultThreadPool(tp =>
            {
                tp.MaxConcurrency = 10;
            });
            q.UseTimeZoneConverter();

            #endregion

            var options = configuration.GetSection(SchedulerOptions.sectionKey).Get<SchedulerOptions>();

            foreach (var schedulerJobConfig in options.JobConfigs)
            {
                switch (schedulerJobConfig.JobName)
                {
                    case nameof(LinkedInJobSearchJob):
                        foreach (var triggerConfig in schedulerJobConfig.TriggerConfigs)
                        {
                            var startingDailyAt = TimeSpan.Parse(triggerConfig.StartingDailyAt);
                            var endingDailyAt = TimeSpan.Parse(triggerConfig.EndingDailyAt);
                            q.ScheduleJob<LinkedInJobSearchJob>(trigger => trigger
                                .WithDescription($"{nameof(LinkedInJobSearchJob)} on start")
                                .WithDailyTimeIntervalSchedule(x =>
                                {
                                    x.StartingDailyAt(
                                        new TimeOfDay(
                                            startingDailyAt.Hours,
                                            startingDailyAt.Minutes,
                                            startingDailyAt.Seconds));
                                    x.EndingDailyAt(new TimeOfDay(
                                        endingDailyAt.Hours,
                                        endingDailyAt.Minutes,
                                        endingDailyAt.Seconds));
                                    x.WithInterval(triggerConfig.WithIntervalSeconds, IntervalUnit.Second);
                                    if (triggerConfig.Repeat > -1)
                                        x.WithRepeatCount(triggerConfig.Repeat);
                                    if (triggerConfig.OnDaysOfTheWeek != null && triggerConfig.OnDaysOfTheWeek.Any())
                                        x.OnDaysOfTheWeek(triggerConfig.OnDaysOfTheWeek.Distinct().ToArray());
                                })
                                .StartNow());
                        }
                        break;
                    default:
                        throw new ArgumentException($"Job {schedulerJobConfig.JobName} not exists.", nameof(schedulerJobConfig.JobName));
                }
            }
        });

        services.AddQuartzHostedService(options =>
        {
            // when shutting down we want jobs to complete gracefully
            options.WaitForJobsToComplete = true;
        });
    }
}