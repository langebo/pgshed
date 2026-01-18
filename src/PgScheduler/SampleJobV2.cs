namespace PgScheduler;

public class SampleJobV2(ILogger<SampleJobV2> logger) : IJob
{
    public string Name => "SampleJobV2";

    public string CronExpression => "8 seconds";

    public Task ExecuteAsync(CancellationToken cancellationToken)
    {
        if (Random.Shared.NextDouble() > 0.7)
        {
            throw new Exception("SampleJobV2 failed randomly");
        }


        logger.LogInformation($"SampleJobV2 executed at {DateTime.UtcNow}");
        return Task.CompletedTask;
    }
}