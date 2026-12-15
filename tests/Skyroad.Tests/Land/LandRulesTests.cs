using Skyroad.Land;

namespace Skyroad.Tests.Land;

public class LandRulesTests
{
    private static readonly Mountain Mountain = new("Mount Test", 5000);

    private static readonly Place[] Places =
    [
        new("a", "A", 1000, PlaceKind.Town),
        new("b", "B", 1500, PlaceKind.Hut),
        new("c", "C", 2000, PlaceKind.Hut),
        new("d", "D", 2500, PlaceKind.Village),
    ];

    private static LandData LandWith(params Stage[] stages) =>
        new(Mountain, Places, [new Road("r", "The Test Road", Landscape.Mountain, "A road for tests.", stages)]);

    [Fact]
    public void A_road_that_joins_up_has_no_problems()
    {
        var land = LandWith(new("a", "b", 10), new("b", "c", 10), new("c", "d", 10));

        Assert.Empty(LandRules.Problems(land));
    }

    [Fact]
    public void A_stage_must_start_where_the_one_before_ended()
    {
        var land = LandWith(new("a", "b", 10), new("c", "d", 10));

        var problem = Assert.Single(LandRules.Problems(land));
        Assert.Contains("stage 2", problem);
        Assert.Contains("starts at 'c', but the stage before ends at 'b'", problem);
    }

    [Fact]
    public void A_stage_cannot_lead_to_a_place_that_does_not_exist()
    {
        var land = LandWith(new("a", "b", 10), new("b", "nowhere", 10));

        var problem = Assert.Single(LandRules.Problems(land));
        Assert.Contains("ends at 'nowhere', which is not a place", problem);
    }

    [Fact]
    public void A_road_cannot_pass_the_same_place_twice()
    {
        var land = LandWith(new("a", "b", 10), new("b", "c", 10), new("c", "a", 10));

        var problem = Assert.Single(LandRules.Problems(land));
        Assert.Contains("comes back to 'a'", problem);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void A_stage_needs_a_distance(double distanceKm)
    {
        var land = LandWith(new("a", "b", distanceKm), new("b", "c", 10));

        var problem = Assert.Single(LandRules.Problems(land));
        Assert.Contains("the distance must be more than zero", problem);
    }

    [Theory]
    [InlineData(1500)] // level with the higher end
    [InlineData(1200)] // between the two ends
    public void A_pass_must_be_higher_than_both_ends_of_its_stage(int passHeightM)
    {
        var land = LandWith(new("a", "b", 10, new HighPoint("Low Saddle", passHeightM)), new("b", "c", 10));

        var problem = Assert.Single(LandRules.Problems(land));
        Assert.Contains("Low Saddle", problem);
        Assert.Contains("must be higher than both ends", problem);
    }

    [Fact]
    public void A_road_needs_at_least_two_stages()
    {
        var land = LandWith(new Stage("a", "b", 10));

        var problem = Assert.Single(LandRules.Problems(land));
        Assert.Contains("needs at least two stages", problem);
    }

    [Fact]
    public void Ids_must_not_repeat()
    {
        var road = new Road("r", "The Test Road", Landscape.Mountain, "A road for tests.", [new("a", "b", 10), new("b", "c", 10)]);
        var land = new LandData(Mountain, [.. Places, new("a", "A again", 1100, PlaceKind.Inn)], [road, road]);

        var problems = LandRules.Problems(land);

        Assert.Contains(problems, p => p.Contains("Place id 'a' is used 2 times"));
        Assert.Contains(problems, p => p.Contains("Road id 'r' is used 2 times"));
    }

    [Fact]
    public void Nothing_is_higher_than_the_mountain()
    {
        var land = new LandData(
            Mountain,
            [.. Places, new("e", "Cloud Camp", 5001, PlaceKind.Camp)],
            [new Road("r", "The Test Road", Landscape.Mountain, "A road for tests.", [new("a", "b", 10), new("b", "c", 10)])]);

        var problem = Assert.Single(LandRules.Problems(land));
        Assert.Contains("Cloud Camp (5001 m) is higher than Mount Test (5000 m)", problem);
    }

    [Fact]
    public void Every_problem_is_reported_at_once()
    {
        var land = LandWith(new("a", "b", 0), new("c", "nowhere", 10));

        var error = Assert.Throws<LandDataException>(() => new Atlas(land));

        Assert.Equal(3, error.Problems.Count);
        Assert.Contains("The land data is not valid", error.Message);
    }
}
