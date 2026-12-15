namespace Skyroad.Land;

/// <summary>Thrown when the land data breaks its own rules. It lists every problem, not only the first.</summary>
public sealed class LandDataException(IReadOnlyList<string> problems)
    : Exception("The land data is not valid:" + Environment.NewLine + string.Join(Environment.NewLine, problems.Select(p => " - " + p)))
{
    public IReadOnlyList<string> Problems { get; } = problems;
}

/// <summary>
/// The rules the land data has to keep. They are checked once at start-up, so a
/// typing mistake in <c>land.json</c> stops the program instead of producing a
/// road that leads nowhere.
/// </summary>
public static class LandRules
{
    public static void Check(LandData data)
    {
        var problems = Problems(data);
        if (problems.Count > 0)
        {
            throw new LandDataException(problems);
        }
    }

    public static IReadOnlyList<string> Problems(LandData data)
    {
        var problems = new List<string>();

        foreach (var group in data.Places.GroupBy(p => p.Id).Where(g => g.Count() > 1))
        {
            problems.Add($"Place id '{group.Key}' is used {group.Count()} times.");
        }

        foreach (var group in data.Roads.GroupBy(r => r.Id).Where(g => g.Count() > 1))
        {
            problems.Add($"Road id '{group.Key}' is used {group.Count()} times.");
        }

        var places = data.Places.DistinctBy(p => p.Id).ToDictionary(p => p.Id);

        foreach (var place in data.Places.Where(p => p.HeightM > data.Mountain.HeightM))
        {
            problems.Add($"{place.Name} ({place.HeightM} m) is higher than {data.Mountain.Name} ({data.Mountain.HeightM} m).");
        }

        foreach (var road in data.Roads)
        {
            CheckRoad(road, places, problems);
        }

        return problems;
    }

    private static void CheckRoad(Road road, Dictionary<string, Place> places, List<string> problems)
    {
        if (road.Stages.Count < 2)
        {
            problems.Add($"{road.Name} needs at least two stages.");
        }

        var visited = new HashSet<string>();

        for (var i = 0; i < road.Stages.Count; i++)
        {
            var stage = road.Stages[i];
            var label = $"{road.Name}, stage {i + 1}";

            if (stage.DistanceKm <= 0)
            {
                problems.Add($"{label}: the distance must be more than zero.");
            }

            var from = places.GetValueOrDefault(stage.From);
            var to = places.GetValueOrDefault(stage.To);

            if (from is null)
            {
                problems.Add($"{label}: starts at '{stage.From}', which is not a place.");
            }

            if (to is null)
            {
                problems.Add($"{label}: ends at '{stage.To}', which is not a place.");
            }

            if (i > 0 && road.Stages[i - 1].To != stage.From)
            {
                problems.Add($"{label}: starts at '{stage.From}', but the stage before ends at '{road.Stages[i - 1].To}'.");
            }

            if (i == 0)
            {
                visited.Add(stage.From);
            }

            if (!visited.Add(stage.To))
            {
                problems.Add($"{label}: comes back to '{stage.To}', which the road has already passed.");
            }

            if (stage.HighPoint is { } top && from is not null && to is not null
                && top.HeightM <= Math.Max(from.HeightM, to.HeightM))
            {
                problems.Add($"{label}: {top.Name} ({top.HeightM} m) must be higher than both ends of the stage.");
            }
        }
    }
}
