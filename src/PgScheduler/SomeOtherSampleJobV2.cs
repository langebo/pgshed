namespace PgScheduler;

public class SomeOtherSampleJobV2(ILogger<SomeOtherSampleJobV2> logger) : IJob
{
    public string Name => "SomeOtherSampleJobV2";

    public string CronExpression => "6 seconds";

    public Task ExecuteAsync(CancellationToken cancellationToken)
    {
        if (Random.Shared.NextDouble() > 0.8)
        {
            throw new Exception("SomeOtherSampleJobV2 failed randomly");
        }


        logger.LogInformation($"SomeOtherSampleJobV2 executed at {DateTime.UtcNow}");
        return Task.CompletedTask;
    }
}