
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

            // Use server-side quoting (format(..., %L)) to safely embed the job name
            // into the scheduled DO block. This avoids client-side string
            // interpolation and prevents SQL injection via job.Name.
            command.CommandText = @"SELECT cron.schedule(@jobName, @cronExpression,
                format(
                    $$
                        DO $do$
                        DECLARE _id bigint;
                        DECLARE _payload text;
                        BEGIN
                            INSERT INTO pgscheduler_jobs (name)
                            VALUES (%L)
                            RETURNING id INTO _id;

                            _payload := %L || _id::text;
                            EXECUTE format('NOTIFY job_invoked, %%L', _payload);
                        END
                        $do$;
                    $$, @jobName, @jobName || ':'
                )
            );";

            command.Parameters.AddWithValue("jobName", job.Name);
            command.Parameters.AddWithValue("cronExpression", job.CronExpression);

            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
