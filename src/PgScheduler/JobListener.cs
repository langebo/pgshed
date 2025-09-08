
using Npgsql;

namespace PgScheduler;

public class JobListener(IServiceScopeFactory serviceScopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await WaitForNextJob(stoppingToken);
        }
    }

    public async Task WaitForNextJob(CancellationToken cancellationToken)
    {
        await using var scope = serviceScopeFactory.CreateAsyncScope();
        var jobs = scope.ServiceProvider.GetRequiredService<IEnumerable<IJob>>();
        var dataSource = scope.ServiceProvider.GetRequiredService<NpgsqlDataSource>();

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var listenCommand = connection.CreateCommand();
        listenCommand.CommandText = "LISTEN job_invoked;";

        connection.Notification += async (o, e) =>
        {
            var job = jobs.FirstOrDefault(j => !string.IsNullOrEmpty(j?.Name) && j.Name.Equals(e.Payload));
            if (job is not null)
            {
                // TODO: lock job row

                await job.ExecuteAsync(cancellationToken);
            }
        };

        await listenCommand.ExecuteNonQueryAsync(cancellationToken);
        await connection.WaitAsync(cancellationToken);
    }
}