
using Npgsql;

namespace PgScheduler;

public class JobListener(IServiceScopeFactory serviceScopeFactory, ILogger<JobListener> logger) : BackgroundService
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

        await using var listenConnection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var listenCommand = listenConnection.CreateCommand();
        listenCommand.CommandText = "LISTEN job_invoked;";

        listenConnection.Notification += async (_, notification) =>
        {
            var payload = notification.Payload ?? string.Empty;
            var separatorIdx = payload.IndexOf(':');
            if (separatorIdx <= 0) return;

            var name = payload[..separatorIdx];
            if (!long.TryParse(payload[(separatorIdx + 1)..], out var id)) return;

            var job = jobs.FirstOrDefault(j => !string.IsNullOrEmpty(j?.Name) && j.Name == name);
            if (job is null) return;

            logger.LogDebug($"Received job notification '{name}' with id '{id}'");
            await using var jobConnection = await dataSource.OpenConnectionAsync(cancellationToken);
            await using var tx = await jobConnection.BeginTransactionAsync(cancellationToken);
            try
            {
                await using var selectCmd = jobConnection.CreateCommand();
                selectCmd.Transaction = tx;
                selectCmd.CommandText = @"UPDATE pgscheduler_jobs
                    SET processed = TRUE
                    WHERE id = @id AND processed = FALSE
                    RETURNING id";
                selectCmd.Parameters.AddWithValue("id", id);

                var row = await selectCmd.ExecuteScalarAsync(cancellationToken);
                if (row is null)
                {
                    logger.LogDebug($"Job '{name}' with id '{id}' is already locked by other listener; skipping");
                    await tx.RollbackAsync(cancellationToken);
                    return;
                }

                try
                {
                    logger.LogDebug($"Executing job '{name}' with id '{id}'");
                    await job.ExecuteAsync(cancellationToken);
                    await tx.CommitAsync(cancellationToken);
                }
                catch (Exception jobEx)
                {
                    logger.LogError(jobEx, $"Job '{name}' with id '{id}' failed; rolling back");
                    await tx.RollbackAsync(cancellationToken);
                    throw;
                }
            }
            catch (Exception)
            {

                try
                {
                    logger.LogDebug($"Rolling back transaction for job '{name}' with id '{id}' due to failure");
                    await tx.RollbackAsync(cancellationToken);
                }
                catch (Exception rollbackEx)
                {
                    logger.LogTrace(rollbackEx, $"Failed to rollback transaction for job '{name}' with id '{id}'");
                }
            }
        };

        await listenCommand.ExecuteNonQueryAsync(cancellationToken);
        await listenConnection.WaitAsync(cancellationToken);
    }
}
