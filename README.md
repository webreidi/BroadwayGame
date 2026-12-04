# Broadway Match

A Broadway-themed match-three game built with C# and Blazor. Take the stage in twenty-three show-inspired levels and reach each score goal before the curtain falls. Each show has its own props, visible in the board's accessible tile labels and the on-screen legend. Shows are shuffled into a random level order for every new game, while score goals and move counts still rise level by level.

| Show | Matchable props |
| --- | --- |
| The Phantom of the Opera | Opera masks, roses, candles, scores, rings, gondolas |
| Wicked | Witches, broomsticks, spell books, bubbles, emerald hearts, magic sparks |
| Hamilton | Quills, letters, stars, crowns, drums, dispatches |
| The Lion King | Lions, paw prints, suns, leaves, warthogs, grubs |
| Beetlejuice | Ghost sheets, gravestones, candles, stage masks, purple curtains, night moths |
| Les Misérables | Red flags, candles, roses, sheet music, coins, stone blocks |
| Chicago | Bowler hats, feathers, microphones, theater tickets, spotlight sparks, saxophones |
| Mamma Mia! | Disco balls, guitars, island flowers, sunshine, microphones, dance sandals |
| Mean Girls | Pink sweaters, tiaras, notebooks, lipstick, milkshakes, math books |
| Aladdin | Lamps, magic bottles, plumes, palaces, jewels, golden domes |
| Annie | Red scarves, dog collars, pocket watches, umbrellas, sheet music, city skylines |
| Cats | Paw prints, yarn balls, fishbones, moons, ribbons, top hats |
| Dear Evan Hansen | Blue shirts, paper trees, backpacks, letters, yearbooks, wristbands |
| Frozen | Snowflakes, ice crystals, gloves, winter scarves, snowmen, winter flowers |
| Hairspray | Hairbrushes, microphones, televisions, vinyl records, dance shoes, combs |
| Into the Woods | Baskets, beanstalks, golden slippers, red capes, crowns, lanterns |
| Moulin Rouge! | Windmills, red curtains, stage jewels, feather boas, champagne glasses, dance shoes |
| Newsies | Newspapers, press caps, coins, megaphones, printing presses, satchels |
| Rent | Guitars, candles, cameras, radios, coffee cups, ticket stubs |
| Six | Crowns, microphones, necklaces, hand mirrors, concert fans, roses |
| The Book of Mormon | Ties, suitcases, maps, travel books, bicycles, backpacks |
| The Sound of Music | Music sheets, mountains, stage curtains, guitars, alpine flowers, music boxes |
| Sweeney Todd | Barber poles, shears, pies, teapots, mirrors, candles |

## Run locally

Install the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) (11.0.100 or a newer patch in that feature band) and the [Aspire CLI](https://aspire.dev/get-started/install-cli/) (13.6.4 or compatible). The repository pins the .NET SDK in `global.json` and the Aspire AppHost SDK in `apphost.cs`. No container runtime or external services are required.

From the repository root, trust the development certificate once, then start Aspire:

```powershell
dotnet dev-certs https --trust
aspire run --apphost apphost.cs
```

Open the **broadwaygame** resource's HTTP or HTTPS endpoint in the Aspire dashboard, rather than the dashboard address itself. Aspire assigns the game's ports, collects OpenTelemetry logs, traces and metrics, and checks `/health`. The local AppHost runs the game in Development, where `/health` and `/alive` are enabled. Stop the foreground session with Ctrl+C.

For background operation:

```powershell
aspire start --apphost apphost.cs --non-interactive
aspire wait broadwaygame --apphost apphost.cs --non-interactive
aspire describe broadwaygame --apphost apphost.cs
aspire stop --apphost apphost.cs --non-interactive
```

To run without Aspire or the dashboard:

```powershell
dotnet run --project BroadwayGame\BroadwayGame.csproj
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

Stop Aspire before rebuilding to avoid locked output files on Windows.

```powershell
dotnet build BroadwayGame.slnx
dotnet test BroadwayGame.Tests\BroadwayGame.Tests.csproj
```

The solution includes the game, its tests, and the shared ServiceDefaults project (health checks, telemetry, service discovery and HTTP resilience). The file-based Aspire AppHost is launched separately with the commands above.

The deterministic engine tests cover legal hints, invalid swaps, match shapes, special combinations, gravity, stable boards, winning, losing, and unlocking shows. This is an independent fan-themed match-three game, not an official adaptation; it uses text and emoji props rather than show artwork or music.

## License

This project is licensed under the [MIT license](LICENSE).
