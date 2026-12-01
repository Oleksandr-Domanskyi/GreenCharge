namespace GreenCharge.Core.Energy;

// Days are counted in UK time (GMT in winter, BST in summer), because the energy mix is British.
public static class UkTime
{
    public static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

    public static DateOnly DateOf(DateTimeOffset moment) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(moment, Zone).DateTime);

    public static DateTimeOffset StartOfDay(DateOnly day)
    {
        var localMidnight = day.ToDateTime(TimeOnly.MinValue);
        var offset = Zone.GetUtcOffset(localMidnight);

        return new DateTimeOffset(localMidnight, offset).ToUniversalTime();
    }
}
