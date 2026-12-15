using Skyroad.Land;

namespace Skyroad.Tests.Land;

public class AtlasTests
{
    private static readonly Atlas Atlas = LandFile.Load();

    [Fact]
    public void The_land_file_loads_and_keeps_its_rules()
    {
        Assert.Equal("Mount Skyroad", Atlas.Mountain.Name);
        Assert.Equal(9120, Atlas.Mountain.HeightM);
        Assert.Equal(4, Atlas.Roads.Count);
    }

    [Theory]
    [InlineData("sand-road")]
    [InlineData("drove-road")]
    [InlineData("pass-road")]
    public void The_three_roads_run_from_Three_Roads_to_Roads_End(string roadId)
    {
        var road = Atlas.FindRoad(roadId);

        Assert.NotNull(road);
        Assert.Equal("three-roads", road.Start.Id);
        Assert.Equal("roads-end", road.End.Id);
        Assert.False(road.Road.PermitOnly);
    }

    [Fact]
    public void The_Summit_Route_starts_where_the_roads_end_and_needs_a_permit()
    {
        var route = Atlas.FindRoad("summit-route");

        Assert.NotNull(route);
        Assert.Equal("roads-end", route.Start.Id);
        Assert.Equal("summit", route.End.Id);
        Assert.True(route.Road.PermitOnly);
        Assert.Equal(Atlas.Mountain.HeightM, route.HighestM);
    }

    [Theory]
    [InlineData("sand-road", 8, 187)]
    [InlineData("drove-road", 7, 190)]
    [InlineData("pass-road", 7, 105)]
    public void Nights_and_distance_match_the_written_description(string roadId, int nights, double distanceKm)
    {
        var road = Atlas.FindRoad(roadId)!;

        Assert.Equal(nights, road.Nights);
        Assert.Equal(nights, road.Stops.Count());
        Assert.Equal(distanceKm, road.DistanceKm);
    }

    [Fact]
    public void The_Sand_Road_goes_down_before_it_goes_up()
    {
        var road = Atlas.FindRoad("sand-road")!;

        Assert.Equal(940, road.LowestM);
        Assert.Equal("Great Dune", road.Stops.MinBy(p => p.HeightM)!.Name);

        // Down 210 m to the Great Dune, then up 2,410 m to Roads End.
        Assert.Equal(210, road.DescentM);
        Assert.Equal(2410, road.AscentM);
    }

    [Fact]
    public void A_road_without_passes_climbs_exactly_the_difference_between_its_ends()
    {
        var road = Atlas.FindRoad("drove-road")!;

        Assert.Equal(road.End.HeightM - road.Start.HeightM, road.AscentM);
        Assert.Equal(0, road.DescentM);
    }

    [Fact]
    public void A_stage_over_a_pass_climbs_to_the_pass_and_comes_down_again()
    {
        var road = Atlas.FindRoad("pass-road")!;
        var overLowPass = road.Stages.Single(s => s.HighPoint?.Name == "Low Pass");

        Assert.Equal("Pass Hut", overLowPass.From.Name);
        Assert.Equal("Lake Village", overLowPass.To.Name);
        Assert.Equal(580, overLowPass.AscentM);   // 3,300 m to 3,880 m
        Assert.Equal(830, overLowPass.DescentM);  // 3,880 m to 3,050 m
        Assert.Equal(3880, overLowPass.HighestM);
        Assert.Equal(new TimeSpan(5, 20, 0), overLowPass.WalkingTime);
    }

    [Fact]
    public void The_highest_ground_on_the_Pass_Road_is_the_High_Pass()
    {
        Assert.Equal(4260, Atlas.FindRoad("pass-road")!.HighestM);
    }

    [Fact]
    public void Stages_are_numbered_from_day_one()
    {
        foreach (var road in Atlas.Roads)
        {
            Assert.Equal(Enumerable.Range(1, road.Stages.Count), road.Stages.Select(s => s.Day));
        }
    }

    [Fact]
    public void Every_place_is_on_a_road_or_is_the_Landing()
    {
        var onARoad = Atlas.Roads
            .SelectMany(r => r.Stages)
            .SelectMany(s => new[] { s.From.Id, s.To.Id })
            .ToHashSet();

        var unused = Atlas.Places.Where(p => !onARoad.Contains(p.Id)).Select(p => p.Id);

        Assert.Equal(["the-landing"], unused);
    }

    [Fact]
    public void Each_road_has_one_market_town()
    {
        Assert.Equal(DayOfWeek.Tuesday, Atlas.FindPlace("palm-wells")!.MarketDay);
        Assert.Equal(DayOfWeek.Thursday, Atlas.FindPlace("two-rivers")!.MarketDay);
        Assert.Equal(DayOfWeek.Saturday, Atlas.FindPlace("lake-village")!.MarketDay);

        foreach (var roadId in new[] { "sand-road", "drove-road", "pass-road" })
        {
            Assert.Single(Atlas.FindRoad(roadId)!.Stops, p => p.MarketDay is not null);
        }
    }

    [Fact]
    public void An_unknown_road_or_place_is_not_found()
    {
        Assert.Null(Atlas.FindRoad("silk-road"));
        Assert.Null(Atlas.FindPlace("atlantis"));
    }

    [Theory]
    [InlineData(1000, 1400, null, 400, 0)]
    [InlineData(1400, 1000, null, 0, 400)]
    [InlineData(1000, 1000, null, 0, 0)]
    [InlineData(3300, 3050, 3880, 580, 830)]
    [InlineData(2000, 2000, 2500, 500, 500)]
    public void Climb_and_descent_between_two_heights(int fromM, int toM, int? highPointM, int ascentM, int descentM)
    {
        Assert.Equal((ascentM, descentM), Atlas.Climb(fromM, toM, highPointM));
    }
}
