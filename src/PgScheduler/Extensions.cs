using Npgsql;

namespace PgScheduler;

public static class Extensions
{
    public static IServiceCollection AddPgScheduler(this IServiceCollection services)
    {
        services.AddScoped(_ => NpgsqlDataSource.Create("Host=localhost;Username=postgres;Password=postgres;Database=postgres"));
        services.AddHostedService<JobRegistrar>();
        services.AddHostedService<JobListener>();
        return services;
    }
}