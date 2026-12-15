using Microsoft.AspNetCore.Http.HttpResults;
using Skyroad.Land;

namespace Skyroad.Api.Roads;

public static class RoadEndpoints
{
    public static IEndpointRouteBuilder MapRoadEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api").WithTags("The land");

        api.MapGet("/land", (Atlas atlas) => LandDto.Of(atlas))
            .WithName("GetLand")
            .WithSummary("The mountain, every place and the roads with their totals.");

        api.MapGet("/roads", (Atlas atlas) => atlas.Roads.Select(RoadSummaryDto.Of).ToList())
            .WithName("ListRoads")
            .WithSummary("The roads with their totals.");

        api.MapGet("/roads/{id}", GetRoad)
            .WithName("GetRoad")
            .WithSummary("One road, stage by stage.");

        return app;
    }

    private static Results<Ok<RoadDto>, ProblemHttpResult> GetRoad(string id, Atlas atlas) =>
        atlas.FindRoad(id) is { } road
            ? TypedResults.Ok(RoadDto.Of(road))
            : TypedResults.Problem(
                title: "No such road",
                detail: $"There is no road called '{id}'.",
                statusCode: StatusCodes.Status404NotFound);
}
