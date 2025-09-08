
using Npgsql;

namespace PgScheduler;

public class JobRegistrar(IServiceScopeFactory serviceScopeFactory) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = serviceScopeFactory.CreateAsyncScope();
        var jobs = scope.ServiceProvider.GetRequiredService<IEnumerable<IJob>>();
        var dataSource = scope.ServiceProvider.GetRequiredService<NpgsqlDataSource>();

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);

        foreach (var job in jobs)
        {
            await using var command = connection.CreateCommand();

            command.CommandText = $@"SELECT cron.schedule(@jobName, @cronExpression, 
                                    $$
                                        INSERT INTO pgscheduler_jobs (name) VALUES ('{job.Name}');
                                        NOTIFY job_invoked, '{job.Name}';
                                    $$)
                                    ";
            command.Parameters.AddWithValue("jobName", job.Name);
            command.Parameters.AddWithValue("cronExpression", job.CronExpression);

            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}