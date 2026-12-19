using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SavingsPortal.Api.Infrastructure;
using SavingsPortal.Api.Services;

namespace SavingsPortal.Api.Controllers;

public record AdvanceClockRequest(int Days);

public record ClockDto(DateOnly BankDate, double OffsetDays, bool CanAdvance);

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController(
    InterestService interest,
    AdminService admin,
    DemoClock demoClock,
    TimeProvider clock,
    IWebHostEnvironment env,
    IConfiguration config) : ControllerBase
{
    // The demo clock moves only in Development, unless a live demo turns it on in its settings.
    private bool CanAdvanceClock => env.IsDevelopment() || config.GetValue<bool>("Demo:AllowClockAdvance");

    [HttpGet("customers")]
    public Task<List<CustomerRowDto>> Customers() => admin.CustomersAsync();

    [HttpGet("fixed-deposits/active")]
    public Task<List<ActiveFdRowDto>> ActiveFds() => admin.ActiveFdsAsync();

    [HttpGet("reports/deposits")]
    public Task<DepositReportDto> DepositReport() => admin.DepositReportAsync();

    // Manual trigger: same code path as the scheduler.
    [HttpPost("interest/run")]
    public Task<InterestRunDto> RunInterest() =>
        interest.RunAsync($"admin: {User.FindFirstValue("name")}");

    [HttpGet("interest/runs")]
    public Task<List<InterestRunDto>> RecentRuns() => interest.RecentRunsAsync();

    [HttpGet("clock")]
    public ClockDto GetClock() => new(BankCalendar.Today(clock), demoClock.Offset.TotalDays, CanAdvanceClock);

    // Demo only: move the bank's date forward.
    [HttpPost("clock/advance")]
    public ActionResult<ClockDto> AdvanceClock(AdvanceClockRequest request)
    {
        if (!CanAdvanceClock)
            return NotFound();
        if (request.Days is < 1 or > 1000)
            return BadRequest(new { error = "Days must be between 1 and 1000." });

        demoClock.Advance(TimeSpan.FromDays(request.Days));
        return GetClock();
    }
}
