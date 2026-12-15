using System.Text.Json;
using System.Text.Json.Serialization;
using Skyroad.Api.Roads;
using Skyroad.Land;

var builder = WebApplication.CreateBuilder(args);

// The land is read and checked once. If land.json is wrong the API does not start.
builder.Services.AddSingleton(LandFile.Load());

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.KebabCaseLower)));

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapOpenApi();
app.MapRoadEndpoints();

app.Run();

// Lets the tests start the API in memory.
public partial class Program;
