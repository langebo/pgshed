namespace PgScheduler;

public class SomeMoreSampleJobV2(ILogger<SomeMoreSampleJobV2> logger) : IJob
{
    public string Name => "SomeMoreSampleJobV2";

    public string CronExpression => "7 seconds";

    public Task ExecuteAsync(CancellationToken cancellationToken)
    {
        if (Random.Shared.NextDouble() > 0.8)
        {
            throw new Exception("SomeMoreSampleJobV2 failed randomly");
        }


        logger.LogInformation($"SomeMoreSampleJobV2 executed at {DateTime.UtcNow}");
        return Task.CompletedTask;
    }
}