using System.Text;
using CurrencyRates.BackgroundWorker.Data;
using CurrencyRates.BackgroundWorker.Jobs;
using CurrencyRates.BackgroundWorker.Options;
using CurrencyRates.BackgroundWorker.Services;
using Microsoft.EntityFrameworkCore;
using Quartz;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<CurrencyDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.Configure<WorkerOptions>(builder.Configuration.GetSection(WorkerOptions.Section));

var workerOptions = builder.Configuration.GetSection(WorkerOptions.Section).Get<WorkerOptions>() ?? new WorkerOptions();
builder.Services.AddHttpClient(CbrService.HttpClientName, client =>
{
    client.Timeout = TimeSpan.FromSeconds(workerOptions.TimeoutSeconds);
});

builder.Services.AddScoped<ICbrService, CbrService>();
builder.Services.AddScoped<ICurrencyUpdateService, CurrencyUpdateService>();

var jobKey = new JobKey("CurrencyUpdateJob");

builder.Services.AddQuartz(q =>
{
    q.AddJob<CurrencyUpdateJob>(opts => opts.WithIdentity(jobKey));

    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity("CurrencyUpdateTrigger")
        .WithCronSchedule(workerOptions.CronExpression));
});

builder.Services.AddQuartzHostedService(options =>
{
    options.WaitForJobsToComplete = true;
});

var host = builder.Build();

host.Run();