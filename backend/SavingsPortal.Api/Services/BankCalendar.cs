namespace SavingsPortal.Api.Services;

public static class BankCalendar
{
    // "Asia/Kolkata" is the standard name; older Windows servers only know "India Standard Time".
    private static readonly TimeZoneInfo India =
        TimeZoneInfo.TryFindSystemTimeZoneById("Asia/Kolkata", out var zone)
            ? zone
            : TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

    // The India calendar date of a UTC timestamp.
    public static DateOnly DateOf(DateTime utc) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), India));

    public static DateOnly Today(TimeProvider clock) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(), India).DateTime);
}