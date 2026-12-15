using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Skyroad.Land;

/// <summary>Reads the land from the <c>land.json</c> built into this assembly.</summary>
public static class LandFile
{
    private const string ResourceName = "Skyroad.Land.Data.land.json";

    public static JsonSerializerOptions JsonOptions { get; } = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.KebabCaseLower) },
    };

    public static Atlas Load()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"'{ResourceName}' is not built into the assembly.");

        return new Atlas(Read(stream));
    }

    public static LandData Read(Stream json) =>
        JsonSerializer.Deserialize<LandData>(json, JsonOptions)
        ?? throw new InvalidOperationException("The land file is empty.");
}
