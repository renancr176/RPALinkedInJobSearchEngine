using Data.DbContexts.MainContext.Mappings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Data.DbContexts.MainContext;

public class MainDbContext : DbContext
{
    public static string ConnectionStringKey = "Main";

    public MainDbContext(DbContextOptions<MainDbContext> options)
        : base(options)
    {
    }

    #region DbSets

    #endregion

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            optionsBuilder.UseSqlite(config.GetConnectionString(ConnectionStringKey),
                options =>
                {
                    options.TranslateParameterizedCollectionsToConstants();
                });
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        #region Mappings

        builder.ApplyConfiguration(new QuestionResponseMapping());

        #endregion
    }
}