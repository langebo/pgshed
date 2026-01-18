namespace PgScheduler;

public class SomeOtherSampleJob(ILogger<SomeOtherSampleJob> logger) : IJob
{
    public string Name => "SomeOtherSampleJob";

    public string CronExpression => "10 seconds";

    public Task ExecuteAsync(CancellationToken cancellationToken)
    {
        if (Random.Shared.NextDouble() > 0.8)
        {
            throw new Exception("SomeOtherSampleJob failed randomly");
        }


        logger.LogInformation($"SomeOtherSampleJob executed at {DateTime.UtcNow}");
        return Task.CompletedTask;
    }
}