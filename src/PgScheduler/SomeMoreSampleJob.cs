namespace PgScheduler;

public class SomeMoreSampleJob(ILogger<SomeMoreSampleJob> logger) : IJob
{
    public string Name => "SomeMoreSampleJob";

    public string CronExpression => "15 seconds";

    public Task ExecuteAsync(CancellationToken cancellationToken)
    {
        if (Random.Shared.NextDouble() > 0.8)
        {
            throw new Exception("SomeMoreSampleJob failed randomly");
        }


        logger.LogInformation($"SomeMoreSampleJob executed at {DateTime.UtcNow}");
        return Task.CompletedTask;
    }
}