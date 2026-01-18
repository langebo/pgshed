using PgScheduler;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddPgScheduler();
builder.Services.AddScoped<IJob, SampleJob>();
builder.Services.AddScoped<IJob, SomeOtherSampleJob>();
builder.Services.AddScoped<IJob, SomeMoreSampleJob>();
builder.Services.AddScoped<IJob, SampleJobV2>();
builder.Services.AddScoped<IJob, SomeMoreSampleJobV2>();
builder.Services.AddScoped<IJob, SomeOtherSampleJobV2>();

var app = builder.Build();
app.MapGet("/", () => "Hello World!");
await app.RunAsync();
