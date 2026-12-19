using Microsoft.Extensions.Options;

namespace SavingsPortal.Api.Services;

public class InterestJobOptions
{
    public bool Enabled { get; set; } = true;
    public int IntervalMinutes { get; set; } = 60;
}

// Runs in the background for as long as the API runs: once at startup, then every IntervalMinutes.
public class InterestJob(
    IServiceScopeFactory scopeFactory,
    IOptions<InterestJobOptions> options,
    ILogger<InterestJob> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!options.Value.Enabled)
            return;

        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(options.Value.IntervalMinutes));
        do
        {
            try
            {
                // A background job has no web request, so it makes its own scope to get a DbContext.
                using var scope = scopeFactory.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<InterestService>();
                var run = await service.RunAsync("scheduler", alwaysLog: false);

                logger.LogInformation(
                    "Interest job for {Date}: accrued {Accrued} on {Accounts} accounts, credited {Credited}, matured {Fds} FDs",
                    run.AsOfDate, run.InterestAccrued, run.AccountsAccrued, run.InterestCredited, run.FdsMatured);
            }
            catch (Exception ex)
            {
                // Never crash the API because of one failed run: log it and try again next tick.
                logger.LogError(ex, "Interest job failed; will retry on the next tick");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
