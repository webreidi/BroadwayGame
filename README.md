# Broadway Match

A Broadway-themed match-three game built with C# and Blazor. Take the stage in four show-inspired levels and reach each score goal before the curtain falls. Each show has its own props, visible in the board's accessible tile labels and the on-screen legend.

| Show | Matchable props |
| --- | --- |
| The Phantom of the Opera | Opera masks, roses, candles, scores, rings, gondolas |
| Wicked | Witches, broomsticks, spell books, bubbles, emerald hearts, magic sparks |
| Hamilton | Quills, letters, stars, crowns, drums, dispatches |
| The Lion King | Lions, paw prints, suns, leaves, warthogs, grubs |

## Run locally

Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), then run:

```sh
dotnet run --project BroadwayGame/BroadwayGame.csproj
```

Open the address printed in the terminal. The game uses an interactive server connection, so keep the app running while you play.

## How to play

Select two neighboring tiles to swap them. A regular swap must make a horizontal or vertical match of at least three matching tiles; an invalid swap does not cost a move. Matches score points, tiles fall into the gaps, and new tiles appear. Cascades earn a multiplier.

Matching four creates a line-clearing tile, matching five in a row creates a spotlight, and a T or L match creates a burst. Match a special tile to activate it, swap two specials together, or swap a spotlight with any tile to clear that kind. Reach the score goal within the move limit to unlock the next show. If the board runs out of possible moves, it is reshuffled automatically.

Bursts explode in a 3-by-3 area, then explode again after tiles fall. Special combinations work even without a match:

| Combination | Effect |
| --- | --- |
| Line + line | Clears a row and column |
| Line + burst | Clears three rows and three columns |
| Burst + burst | Clears a 5-by-5 area twice |
| Spotlight + line or burst | Transforms the matching kind into those specials and activates them |
| Spotlight + spotlight | Clears the whole board |

Use **Hint** to highlight a legal swap without spending a move. Select tiles with a mouse or touch, or tab to a tile and press Enter or Space. Shapes and named props distinguish tiles without relying on color. The layout adapts to narrow screens, follows your system light/dark preference, and respects reduced-motion settings. Append `?scoutTheme=dark` or `?scoutTheme=light` to override the theme.

Use the show list to revisit unlocked levels or Restart to retry the current level. Progress lasts for the current browser session and is not saved after a reload.

## Build and test

```sh
dotnet build BroadwayGame/BroadwayGame.csproj
dotnet test BroadwayGame.Tests/BroadwayGame.Tests.csproj
```

The deterministic engine tests cover legal hints, invalid swaps, match shapes, special combinations, gravity, stable boards, winning, losing, and unlocking shows. This is an independent fan-themed match-three game, not an official adaptation; it uses text and emoji props rather than show artwork or music.

## License

This project is licensed under the [MIT license](LICENSE).
