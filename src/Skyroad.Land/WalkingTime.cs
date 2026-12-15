namespace Skyroad.Land;

/// <summary>
/// Walking time the way alpine signposts work it out: 4 km an hour on the flat,
/// 300 m of climb an hour, 500 m of descent an hour. The longer of the flat time
/// and the height time counts in full, the shorter one counts half.
/// </summary>
public static class WalkingTime
{
    public const double FlatKmPerHour = 4;
    public const double ClimbMPerHour = 300;
    public const double DescentMPerHour = 500;

    private static readonly TimeSpan Step = TimeSpan.FromMinutes(5);

    public static TimeSpan Estimate(double distanceKm, int ascentM, int descentM)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(distanceKm);
        ArgumentOutOfRangeException.ThrowIfNegative(ascentM);
        ArgumentOutOfRangeException.ThrowIfNegative(descentM);

        var flatHours = distanceKm / FlatKmPerHour;
        var heightHours = ascentM / ClimbMPerHour + descentM / DescentMPerHour;

        var hours = Math.Max(flatHours, heightHours) + Math.Min(flatHours, heightHours) / 2;
        return RoundToStep(TimeSpan.FromHours(hours));
    }

    // A signpost never says "4 h 37 min".
    private static TimeSpan RoundToStep(TimeSpan time)
    {
        var steps = Math.Round(time.Ticks / (double)Step.Ticks, MidpointRounding.AwayFromZero);
        return TimeSpan.FromTicks((long)steps * Step.Ticks);
    }
}
