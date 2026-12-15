using System.Collections.Frozen;

namespace Skyroad.Land;

/// <summary>A stage with its two ends looked up and its climb, descent and time worked out.</summary>
public sealed record StageProfile(
    int Day,
    Place From,
    Place To,
    double DistanceKm,
    int AscentM,
    int DescentM,
    HighPoint? HighPoint,
    TimeSpan WalkingTime)
{
    /// <summary>The highest ground touched on this stage.</summary>
    public int HighestM => Math.Max(HighPoint?.HeightM ?? 0, Math.Max(From.HeightM, To.HeightM));
}

/// <summary>A road with every stage worked out and the totals added up.</summary>
public sealed record RoadProfile(
    Road Road,
    Place Start,
    Place End,
    IReadOnlyList<StageProfile> Stages)
{
    /// <summary>Nights spent on the road: one fewer than the stages, because the last stage ends at the destination.</summary>
    public int Nights => Stages.Count - 1;

    public double DistanceKm => Stages.Sum(s => s.DistanceKm);
    public int AscentM => Stages.Sum(s => s.AscentM);
    public int DescentM => Stages.Sum(s => s.DescentM);
    public int HighestM => Stages.Max(s => s.HighestM);
    public int LowestM => Stages.Min(s => Math.Min(s.From.HeightM, s.To.HeightM));
    public TimeSpan WalkingTime => Stages.Aggregate(TimeSpan.Zero, (sum, s) => sum + s.WalkingTime);

    /// <summary>The places where a traveller sleeps on the way, in order.</summary>
    public IEnumerable<Place> Stops => Stages.Take(Nights).Select(s => s.To);
}

/// <summary>
/// The land, checked and ready to ask questions of. It never changes while the
/// program runs, so one instance is shared.
/// </summary>
public sealed class Atlas
{
    private readonly FrozenDictionary<string, Place> _places;
    private readonly FrozenDictionary<string, RoadProfile> _roads;

    public Atlas(LandData data)
    {
        LandRules.Check(data);

        Mountain = data.Mountain;
        Places = data.Places;
        _places = data.Places.ToFrozenDictionary(p => p.Id);
        Roads = data.Roads.Select(Profile).ToList();
        _roads = Roads.ToFrozenDictionary(r => r.Road.Id);
    }

    public Mountain Mountain { get; }
    public IReadOnlyList<Place> Places { get; }
    public IReadOnlyList<RoadProfile> Roads { get; }

    public Place? FindPlace(string id) => _places.GetValueOrDefault(id);
    public RoadProfile? FindRoad(string id) => _roads.GetValueOrDefault(id);

    private RoadProfile Profile(Road road)
    {
        var stages = road.Stages.Select((stage, index) =>
        {
            var from = _places[stage.From];
            var to = _places[stage.To];
            var (ascent, descent) = Climb(from.HeightM, to.HeightM, stage.HighPoint?.HeightM);

            return new StageProfile(
                Day: index + 1,
                From: from,
                To: to,
                DistanceKm: stage.DistanceKm,
                AscentM: ascent,
                DescentM: descent,
                HighPoint: stage.HighPoint,
                WalkingTime: WalkingTime.Estimate(stage.DistanceKm, ascent, descent));
        }).ToList();

        return new RoadProfile(road, stages[0].From, stages[^1].To, stages);
    }

    /// <summary>
    /// Climb and descent between two heights. With a high point in between, you
    /// climb to it and then come down, even when both ends are at the same height.
    /// </summary>
    internal static (int AscentM, int DescentM) Climb(int fromM, int toM, int? highPointM)
    {
        if (highPointM is { } top)
        {
            return (top - fromM, top - toM);
        }

        var change = toM - fromM;
        return change >= 0 ? (change, 0) : (0, -change);
    }
}
