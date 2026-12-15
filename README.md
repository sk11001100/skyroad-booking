# Skyroad

Booking for a journey to Mount Skyroad.

Three roads lead from the town of Three Roads to the mountain: the Sand Road
across the desert, the Drove Road across the grassland, and the Pass Road
through the mountains. You choose a road, then choose how you travel it: as a
climber, a cowboy, a knight or a peddler. The site books the whole trip in one
go: every night, the animal, the kit in your size, the guide and the way home.

The land is invented. The booking rules are not: they are the ones real huts,
ranches, caravans and expeditions work by.

## Status

Work in progress. This file grows with each feature.

Done so far:

- The land: the mountain, 32 places and four roads, described in
  [docs/land.md](docs/land.md) and kept as data in
  [land.json](src/Skyroad.Land/Data/land.json). The data is checked when the
  API starts, so a road that does not join up stops the program.
- Walking times worked out from distance, climb and descent, the way alpine
  signposts do it.
- An API that serves the land and each road stage by stage.

Planned and written down, not built yet:

- The year: a season for each road and 17 events, from Star Night at the Great
  Dune to the Three Roads Race. Some have fixed dates, some follow the moon,
  some are announced when nature allows, and some only run if enough people
  sign up. See [docs/land.md](docs/land.md#the-year).
- A thing to do on every day of the Sand Road, from camel school to land
  sailing on the dry lake, each with its own limit on places.
- Groups with a good mix of ages, built by holding places and opening them
  thirty days before departure. See [docs/land.md](docs/land.md#groups).
- Waves: the groups of all open roads reach Roads End on the same day, for the
  Meeting of the Roads. See [docs/land.md](docs/land.md#arriving-together).

## Run it

You need the .NET 10 SDK.

```
dotnet test
dotnet run --project src/Skyroad.Api
```

Then open `http://localhost:5080/api/roads/pass-road`. The API describes
itself at `http://localhost:5080/openapi/v1.json`.

## Layout

| Folder | What is in it |
|---|---|
| `src/Skyroad.Land` | The land and its rules. No web code. |
| `src/Skyroad.Api` | The HTTP API. |
| `tests/Skyroad.Tests` | Tests for both. |
| `docs` | The land written down. |

## Stack

- ASP.NET Core (.NET 10) for the API
- Angular for the website and the staff screens
- PostgreSQL for the data
