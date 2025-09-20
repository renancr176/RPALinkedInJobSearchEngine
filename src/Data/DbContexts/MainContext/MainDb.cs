using Data.DbContexts.MainContext.Interfaces.Repositories;
using Data.DbContexts.MainContext.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Data.DbContexts.MainContext;

public static class MainDb
{
    public static void AddMainDb(this IServiceCollection services, IConfiguration configuration)
    {
        if (string.IsNullOrEmpty(configuration.GetConnectionString(MainDbContext.ConnectionStringKey))
            || configuration.GetConnectionString(MainDbContext.ConnectionStringKey).Split(";").Select(x => x.Split("=").LastOrDefault()).Any(val => val.Contains("$DB_")))
            throw new Exception("Connection string is not set");

        services.AddDbContext<MainDbContext>(dbContextOptions =>
            dbContextOptions.UseSqlite(configuration.GetConnectionString(MainDbContext.ConnectionStringKey), options =>
            {
                options.TranslateParameterizedCollectionsToConstants();
            }));

        #region Repositories

        services.AddScoped<IQuestionResponseRepository, QuestionResponseRepository>();

        #endregion
    }

    public static void MainDbMigrate(this IServiceProvider serviceProvider)
    {
        var dbContext = serviceProvider.GetService<MainDbContext>();
        dbContext.Database.Migrate();

        #region Seeders

        //Task.Run(async () =>
        //{
            
        //}).Wait();

        #endregion
    }
}