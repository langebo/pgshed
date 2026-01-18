namespace PgScheduler;

public class SampleJob(ILogger<SampleJob> logger) : IJob
{
    public string Name => "SampleJob";

    public string CronExpression => "5 seconds";

    public Task ExecuteAsync(CancellationToken cancellationToken)
    {
        if (Random.Shared.NextDouble() > 0.7)
        {
            throw new Exception("SampleJob failed randomly");
        }


        logger.LogInformation($"SampleJob executed at {DateTime.UtcNow}");
        return Task.CompletedTask;
    }
}