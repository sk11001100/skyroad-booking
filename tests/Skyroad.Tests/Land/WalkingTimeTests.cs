using Skyroad.Land;

namespace Skyroad.Tests.Land;

public class WalkingTimeTests
{
    [Fact]
    public void Flat_ground_is_four_km_an_hour()
    {
        Assert.Equal(TimeSpan.FromHours(2), WalkingTime.Estimate(distanceKm: 8, ascentM: 0, descentM: 0));
    }

    [Fact]
    public void Climbing_is_three_hundred_metres_an_hour()
    {
        Assert.Equal(TimeSpan.FromHours(2), WalkingTime.Estimate(distanceKm: 0, ascentM: 600, descentM: 0));
    }

    [Fact]
    public void Descending_is_five_hundred_metres_an_hour()
    {
        Assert.Equal(TimeSpan.FromHours(2), WalkingTime.Estimate(distanceKm: 0, ascentM: 0, descentM: 1000));
    }

    [Fact]
    public void The_longer_part_counts_in_full_and_the_shorter_part_counts_half()
    {
        // 12 km is 3 h on the flat. 600 m up is 2 h. 3 h + half of 2 h.
        Assert.Equal(TimeSpan.FromHours(4), WalkingTime.Estimate(distanceKm: 12, ascentM: 600, descentM: 0));

        // 4 km is 1 h on the flat. 900 m up is 3 h. 3 h + half of 1 h.
        Assert.Equal(TimeSpan.FromHours(3.5), WalkingTime.Estimate(distanceKm: 4, ascentM: 900, descentM: 0));
    }

    [Fact]
    public void Climb_and_descent_on_the_same_stage_add_up()
    {
        // Over a pass: 580 m up and 830 m down is 1 h 56 min + 1 h 39.6 min of height time.
        // 14 km is 3 h 30 min on the flat, and half of that is added.
        var time = WalkingTime.Estimate(distanceKm: 14, ascentM: 580, descentM: 830);

        Assert.Equal(new TimeSpan(hours: 5, minutes: 20, seconds: 0), time);
    }

    [Theory]
    [InlineData(1.0, 15)]   // 15 min exactly
    [InlineData(1.1, 15)]   // 16.5 min, down to 15
    [InlineData(1.2, 20)]   // 18 min, up to 20
    [InlineData(4.5, 70)]   // 67.5 min, up to 70
    public void Times_are_rounded_to_five_minutes(double distanceKm, int expectedMinutes)
    {
        Assert.Equal(TimeSpan.FromMinutes(expectedMinutes), WalkingTime.Estimate(distanceKm, 0, 0));
    }

    [Fact]
    public void Nothing_to_walk_takes_no_time()
    {
        Assert.Equal(TimeSpan.Zero, WalkingTime.Estimate(0, 0, 0));
    }

    [Theory]
    [InlineData(-1, 0, 0)]
    [InlineData(0, -1, 0)]
    [InlineData(0, 0, -1)]
    public void Negative_numbers_are_refused(double distanceKm, int ascentM, int descentM)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => WalkingTime.Estimate(distanceKm, ascentM, descentM));
    }
}
