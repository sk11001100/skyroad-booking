namespace Skyroad.Land;

/// <summary>What kind of place a stop is. It decides what you sleep in.</summary>
public enum PlaceKind
{
    Town,
    Village,
    Port,
    Shelter,
    CaravanYard,
    Bunkhouse,
    YurtCamp,
    Inn,
    Keep,
    Lodge,
    Hut,
    Camp,
    Summit,
}

public enum Landscape
{
    Desert,
    Grassland,
    Mountain,
    HighMountain,
}

public sealed record Mountain(string Name, int HeightM);

/// <summary>A town, a stop for the night, or the summit.</summary>
public sealed record Place(
    string Id,
    string Name,
    int HeightM,
    PlaceKind Kind,
    string? Note = null,
    bool WaterTank = false,
    DayOfWeek? MarketDay = null);

/// <summary>The highest point of a stage when it is higher than both ends, such as a pass.</summary>
public sealed record HighPoint(string Name, int HeightM);

/// <summary>One day's travel between two places.</summary>
public sealed record Stage(string From, string To, double DistanceKm, HighPoint? HighPoint = null);

public sealed record Road(
    string Id,
    string Name,
    Landscape Landscape,
    string Summary,
    IReadOnlyList<Stage> Stages,
    bool PermitOnly = false);

/// <summary>The whole land as it is written in <c>Data/land.json</c>.</summary>
public sealed record LandData(
    Mountain Mountain,
    IReadOnlyList<Place> Places,
    IReadOnlyList<Road> Roads);
