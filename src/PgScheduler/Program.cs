using PgScheduler;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddPgScheduler();
builder.Services.AddScoped<IJob, SampleJob>();

var app = builder.Build();
app.MapGet("/", () => "Hello World!");
await app.RunAsync();
