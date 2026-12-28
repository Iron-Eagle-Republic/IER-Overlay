# IER Overlay

A free overlay for Star Citizen. It shows live stats on top of the game, and changes by itself with what you're doing: on foot, flying, fighting or in quantum travel. It only shows information and never controls the game.

Made by Iron Eagle Republic. **This project is unofficial and independent. It is neither endorsed nor supported by Roberts Space Industries or Cloud Imperium Games.**

![Combat view](package/examples/2-combat.png)

![Quantum travel view](package/examples/4-quantum-travel.png)

More pictures are in [package/examples](package/examples).

## For players

Download the zip from this repository's Releases page. [README.txt](package/README.txt) explains how to set it up, what each view shows, and how it uses your data.

You need 64-bit Windows 10 or 11, and the game in borderless or windowed mode. You don't have to install anything else.

## For developers

You need Windows and the .NET 10 SDK.

```powershell
dotnet build src      # build the overlay
dotnet test tests     # run the tests; the game isn't needed
powershell -ExecutionPolicy Bypass -File package.ps1    # make the zip for players in release\<version>
```

`package.ps1` stops if that version's folder already exists. For a new version, first raise `Version` in `src/IER-Overlay.csproj` and the version in the title of `package/README.txt`.

| Folder | Contents |
|---|---|
| `src/Game` | Reads the game's telemetry and decides what to show |
| `src/Overlay` | Draws the panel and the flashes |
| `src/Protos` | The game's telemetry protocol, from Cloud Imperium Games, unchanged |
| `tests` | Tests, with a simulated game |
| `package` | README, pictures and licences for players |

[PLAN.md](PLAN.md) holds the decisions and open questions. [TRACKER.md](TRACKER.md) lists every change and check.

The game protects its telemetry with a passphrase. The overlay reads it from the game profile and never saves or logs it. Never put a passphrase in this repository or in an issue.

## Licence

Copyright 2026 Iron Eagle Republic. The overlay is free, for non-commercial use.

This product includes software developed by Cloud Imperium Games, used under the [Star Citizen Developer Terms and Licence](package/licences/LICENSE-Star-Citizen-Developer-Terms.txt). Those terms allow only free, non-commercial Star Citizen projects. [NOTICES.txt](package/licences/NOTICES.txt) lists what comes from them, and the other libraries.

## Support

Contact Iron Eagle Republic through https://iercommunity.com. Please don't contact RSI or Cloud Imperium Games about this overlay.
