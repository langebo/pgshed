namespace PgScheduler;

public class SampleJob : IJob
{
    public string Name => "SampleJob";

    public string CronExpression => "30 seconds";

    public Task ExecuteAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine($"SampleJob executed at {DateTime.UtcNow}");
        return Task.CompletedTask;
    }
}