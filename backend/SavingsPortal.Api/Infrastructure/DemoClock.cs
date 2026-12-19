namespace SavingsPortal.Api.Infrastructure;

// The bank's clock: real time plus an offset. The offset is 0 normally; in Development an admin
// can move it forward to demo month-end interest and FD maturity without waiting.
// Every service asks for TimeProvider, so moving this clock moves the whole bank.
public class DemoClock : TimeProvider
{
    private TimeSpan _offset = TimeSpan.Zero;

    public TimeSpan Offset => _offset;

    public override DateTimeOffset GetUtcNow() => base.GetUtcNow() + _offset;

    public void Advance(TimeSpan by) => _offset += by;
}
