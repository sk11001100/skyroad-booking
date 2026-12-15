using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Skyroad.Tests.Api;

public class RoadEndpointsTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task The_road_list_has_the_three_roads_and_the_Summit_Route()
    {
        var roads = await _client.GetFromJsonAsync<JsonElement>("/api/roads", TestContext.Current.CancellationToken);

        var ids = roads.EnumerateArray().Select(r => r.GetProperty("id").GetString());
        Assert.Equal(new[] { "salt-road", "drove-road", "pass-road", "summit-route" }, ids);
    }

    [Fact]
    public async Task A_road_in_the_list_carries_its_totals()
    {
        var roads = await _client.GetFromJsonAsync<JsonElement>("/api/roads", TestContext.Current.CancellationToken);
        var saltRoad = roads.EnumerateArray().First();

        Assert.Equal("The Salt Road", saltRoad.GetProperty("name").GetString());
        Assert.Equal("desert", saltRoad.GetProperty("landscape").GetString());
        Assert.Equal(8, saltRoad.GetProperty("nights").GetInt32());
        Assert.Equal(187, saltRoad.GetProperty("distanceKm").GetDouble());
        Assert.Equal(940, saltRoad.GetProperty("lowestM").GetInt32());
        Assert.Equal("Three Roads", saltRoad.GetProperty("start").GetProperty("name").GetString());
        Assert.Equal("Roads End", saltRoad.GetProperty("end").GetProperty("name").GetString());
        Assert.False(saltRoad.GetProperty("permitOnly").GetBoolean());
    }

    [Fact]
    public async Task One_road_comes_stage_by_stage()
    {
        var road = await _client.GetFromJsonAsync<JsonElement>("/api/roads/pass-road", TestContext.Current.CancellationToken);

        Assert.Equal("pass-road", road.GetProperty("road").GetProperty("id").GetString());

        var stages = road.GetProperty("stages").EnumerateArray().ToList();
        Assert.Equal(8, stages.Count);

        var overLowPass = stages[4];
        Assert.Equal(5, overLowPass.GetProperty("day").GetInt32());
        Assert.Equal("Pass Hut", overLowPass.GetProperty("from").GetProperty("name").GetString());
        Assert.Equal("hut", overLowPass.GetProperty("from").GetProperty("kind").GetString());
        Assert.Equal("Lake Village", overLowPass.GetProperty("to").GetProperty("name").GetString());
        Assert.Equal("saturday", overLowPass.GetProperty("to").GetProperty("marketDay").GetString());
        Assert.Equal("Low Pass", overLowPass.GetProperty("highPoint").GetProperty("name").GetString());
        Assert.Equal(580, overLowPass.GetProperty("ascentM").GetInt32());
        Assert.Equal(830, overLowPass.GetProperty("descentM").GetInt32());
        Assert.Equal(320, overLowPass.GetProperty("walkingMinutes").GetInt32());
    }

    [Fact]
    public async Task Place_kinds_with_two_words_are_written_with_a_hyphen()
    {
        var road = await _client.GetFromJsonAsync<JsonElement>("/api/roads/salt-road", TestContext.Current.CancellationToken);

        var kinds = road.GetProperty("stages").EnumerateArray()
            .Select(s => s.GetProperty("to").GetProperty("kind").GetString())
            .ToList();

        Assert.Contains("caravan-yard", kinds);
        Assert.Contains("shelter", kinds);
    }

    [Fact]
    public async Task An_unknown_road_is_a_404_with_a_problem_document()
    {
        var response = await _client.GetAsync("/api/roads/silk-road", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
        Assert.Equal("No such road", problem.GetProperty("title").GetString());
        Assert.Contains("silk-road", problem.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task The_land_has_the_mountain_every_place_and_the_roads()
    {
        var land = await _client.GetFromJsonAsync<JsonElement>("/api/land", TestContext.Current.CancellationToken);

        Assert.Equal("Mount Skyroad", land.GetProperty("mountain").GetProperty("name").GetString());
        Assert.Equal(9120, land.GetProperty("mountain").GetProperty("heightM").GetInt32());
        Assert.Equal(32, land.GetProperty("places").GetArrayLength());
        Assert.Equal(4, land.GetProperty("roads").GetArrayLength());
    }

    [Fact]
    public async Task The_API_describes_itself()
    {
        var document = await _client.GetFromJsonAsync<JsonElement>("/openapi/v1.json", TestContext.Current.CancellationToken);

        var paths = document.GetProperty("paths");
        Assert.True(paths.TryGetProperty("/api/land", out _));
        Assert.True(paths.TryGetProperty("/api/roads", out _));
        Assert.True(paths.TryGetProperty("/api/roads/{id}", out _));
    }
}
