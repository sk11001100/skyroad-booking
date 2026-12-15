using Skyroad.Land;

namespace Skyroad.Api.Roads;

public sealed record MountainDto(string Name, int HeightM);

public sealed record PlaceDto(
    string Id,
    string Name,
    int HeightM,
    PlaceKind Kind,
    string? Note,
    bool WaterTank,
    DayOfWeek? MarketDay)
{
    public static PlaceDto Of(Place place) => new(
        place.Id, place.Name, place.HeightM, place.Kind, place.Note, place.WaterTank, place.MarketDay);
}

public sealed record HighPointDto(string Name, int HeightM);

public sealed record StageDto(
    int Day,
    PlaceDto From,
    PlaceDto To,
    double DistanceKm,
    int AscentM,
    int DescentM,
    HighPointDto? HighPoint,
    int WalkingMinutes)
{
    public static StageDto Of(StageProfile stage) => new(
        stage.Day,
        PlaceDto.Of(stage.From),
        PlaceDto.Of(stage.To),
        stage.DistanceKm,
        stage.AscentM,
        stage.DescentM,
        stage.HighPoint is { } top ? new HighPointDto(top.Name, top.HeightM) : null,
        (int)stage.WalkingTime.TotalMinutes);
}

/// <summary>A road as it appears in a list: the totals without the stages.</summary>
public sealed record RoadSummaryDto(
    string Id,
    string Name,
    Landscape Landscape,
    string Summary,
    bool PermitOnly,
    PlaceDto Start,
    PlaceDto End,
    int Nights,
    double DistanceKm,
    int AscentM,
    int DescentM,
    int HighestM,
    int LowestM,
    int WalkingMinutes)
{
    public static RoadSummaryDto Of(RoadProfile road) => new(
        road.Road.Id,
        road.Road.Name,
        road.Road.Landscape,
        road.Road.Summary,
        road.Road.PermitOnly,
        PlaceDto.Of(road.Start),
        PlaceDto.Of(road.End),
        road.Nights,
        road.DistanceKm,
        road.AscentM,
        road.DescentM,
        road.HighestM,
        road.LowestM,
        (int)road.WalkingTime.TotalMinutes);
}

public sealed record RoadDto(RoadSummaryDto Road, IReadOnlyList<StageDto> Stages)
{
    public static RoadDto Of(RoadProfile road) => new(
        RoadSummaryDto.Of(road),
        road.Stages.Select(StageDto.Of).ToList());
}

public sealed record LandDto(
    MountainDto Mountain,
    IReadOnlyList<PlaceDto> Places,
    IReadOnlyList<RoadSummaryDto> Roads)
{
    public static LandDto Of(Atlas atlas) => new(
        new MountainDto(atlas.Mountain.Name, atlas.Mountain.HeightM),
        atlas.Places.Select(PlaceDto.Of).ToList(),
        atlas.Roads.Select(RoadSummaryDto.Of).ToList());
}
