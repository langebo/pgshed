namespace PgScheduler;

public interface IJob
{
    string Name { get; }
    string CronExpression { get; }
    Task ExecuteAsync(CancellationToken cancellationToken);
}