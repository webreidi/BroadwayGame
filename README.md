# Broadway Match

A Broadway-themed match-three game built with C# and Blazor. Take the stage in four show-inspired levels and reach each score goal before the curtain falls.

## Run locally

Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), then run:

```sh
dotnet run --project BroadwayGame/BroadwayGame.csproj
```

Open the address printed in the terminal. The game uses an interactive server connection, so keep the app running while you play.

## How to play

Select two neighboring tiles to swap them. A regular swap must make a horizontal or vertical match of at least three matching tiles; an invalid swap does not cost a move. Matches score points, tiles fall into the gaps, and new tiles appear. Cascades earn a multiplier.

Matching four creates a line-clearing tile, matching five in a row creates a spotlight, and a T or L match creates a burst. Match a special tile to activate it, swap two specials together, or swap a spotlight with any tile to clear that kind. Reach the score goal within the move limit to unlock the next show. If the board runs out of possible moves, it is reshuffled automatically.

Use the show list to revisit unlocked levels or Restart to retry the current level. Progress lasts for the current browser session and is not saved after a reload.

## Build

```sh
dotnet build BroadwayGame/BroadwayGame.csproj
```

## License

This project is licensed under the [MIT license](LICENSE).
