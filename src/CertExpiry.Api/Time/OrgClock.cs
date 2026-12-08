namespace CertExpiry.Api.Time;

/// <summary>
/// Works out "today" for an organization. Proposed decision #1 (docs/decisions.md):
/// days are counted in the organization's time zone. Always use this with the injected
/// TimeProvider, never DateTime.Now, so tests can fix the clock.
/// </summary>
public static class OrgClock
{
    public static DateOnly Today(TimeProvider time, string timeZoneId)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        var local = TimeZoneInfo.ConvertTime(time.GetUtcNow(), zone);
        return DateOnly.FromDateTime(local.DateTime);
    }
}
