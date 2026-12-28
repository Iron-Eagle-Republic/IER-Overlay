# Tracker

Every change made for this project, newest first: files, installed tools, game settings and builds. The plan is in [PLAN.md](PLAN.md).

Status values: **Done**, **In progress**, **Failed**, **Reverted**.

## Changes

| # | Date | Plan step | Change | Where | Status | How to undo |
|---|---|---|---|---|---|---|
| 39 | 2026-12-27 | 7 | Git repository for the project, uploaded to the private https://github.com/KSP5585/IER-Overlay. Build output and `release` stay out of it. Commits use GitHub's no-reply address, set for this project only | `.git`, `.gitignore`, `.gitattributes`, `README.md` (all new) | Done | Delete `.git` and the three files |
| 38 | 2026-12-27 | 4, 5 | Version 4.3.0: the raised icons of 4.2.0 without animations, and without their switch. The source of 4.2.0 is saved first | `src\Overlay\IconMotion.cs` (deleted), `StatPanel.cs`, `src\Controller.cs`, `Settings.cs`, `src\IER-Overlay.csproj`, `tests\IconTests.cs`, `SettingsTests.cs`, `package\README.txt`, `package\examples`, `release\4.3.0`, `release\4.2.0\source-4.2.0.zip` (new) | Done | Use version 4.2.0. For its code, extract `source-4.2.0.zip` |
| 37 | 2026-12-27 | 4, 5 | Version 4.2.0: raised icons, which move while their value is low, with a switch in the tray menu. New example pictures | `src\Overlay\IconMotion.cs` (new), `Icons.cs`, `StatPanel.cs`, `src\Controller.cs`, `Settings.cs`, `src\IER-Overlay.csproj`, `tests\IconTests.cs` (new), `SettingsTests.cs`, `package\README.txt`, `package\examples`, `release\4.2.0` | Done | Untick Icon animations, or use version 4.1.0 |
| 36 | 2026-12-27 | 5 | Version 4.1.0: the overlay sleeps while the game is closed. The tray icon stays | `src\Controller.cs`, `src\Game\TelemetryClient.cs`, `src\IER-Overlay.csproj`, `tests\TelemetryClientTests.cs`, `package\README.txt`, `release\4.1.0` | Done | Use version 4.0.0 |
| 35 | 2026-12-27 | 7 | Version 4.0.0, to share: 3.8.0 with a new version number, a checked README and an `examples` folder with pictures | `src\IER-Overlay.csproj`, `package\README.txt`, `package\examples` (new), `package.ps1`, `tests\ExampleTests.cs` (new), `release\4.0.0` | Done | Use version 3.8.0 |
| 34 | 2026-12-27 | 4, 5 | Version 3.8.0: Show on panel, Streamer mode, and a tray menu in groups | `src\Game\PanelItems.cs` (new), `Whereabouts.cs`, `SystemWarnings.cs`, `src\Settings.cs`, `Controller.cs`, `src\Overlay\StatPanel.cs`, tests, `package\README.txt`, `release\3.8.0` | Done | Use version 3.6.0. Older versions ignore the new settings |
| 33 | 2026-12-27 | 4 | Version 3.7.0: on foot, a dial shows whether the air is safe to breathe. A new icon of our own | `src\Game\PilotStats.cs`, `src\Overlay\Icons.cs`, `Controller.cs`, tests, `package\README.txt`, `release\3.7.0` | Done | Use version 3.6.0 |
| 32 | 2026-12-27 | 4 | Version 3.6.0: before a jump, two bars show the quantum drive getting ready | `src\Game\DriveStart.cs` (new), `src\Overlay\StatPanel.cs`, `Controller.cs`, tests, `package\README.txt`, `release\3.6.0` | Done | Use version 3.5.0 |
| 31 | 2026-12-27 | 4, 5 | Version 3.5.0: a double red pulse before a landing with the gear up, with a switch in the tray menu | `src\Game\GearWatch.cs` (new), `DamageWatch.cs`, `src\Overlay\EdgeLights.cs`, `Controller.cs`, `Settings.cs`, tests, `package\README.txt`, `release\3.5.0` | Done | Use version 3.3.1 |
| 30 | 2026-12-27 | 4 | Version 3.4.3: the UNLOCKED warning is removed | `src\Game\SystemWarnings.cs`, `WarningWatch.cs`, `src\Overlay\StatPanel.cs`, tests, `package\README.txt`, `release\3.4.3` | Done | Use version 3.3.1 |
| 29 | 2026-12-27 | 4 | Version 3.4.2: UNLOCKED is one of the system warnings | `src\Game\SystemWarnings.cs`, `WarningWatch.cs`, `src\Overlay\StatPanel.cs`, tests, `package\README.txt`, `release\3.4.2` | Done | Use version 3.3.1 |
| 28 | 2026-12-27 | 4 | Version 3.4.1: DOORS OPEN is one of the system warnings. The separate row and the lights are removed | `src\Game\SystemWarnings.cs`, `WarningWatch.cs`, `FlightCheck.cs` (deleted), `src\Overlay\StatPanel.cs`, `Controller.cs`, tests, `package\README.txt`, `release\3.4.1` | Done | Use version 3.3.1 |
| 27 | 2026-12-27 | 4 | Version 3.4.0: in flight, a reminder of open doors and lights that are on | `src\Game\FlightCheck.cs` (new), `src\Overlay\StatPanel.cs`, `Controller.cs`, tests, `package\README.txt`, `release\3.4.0` | Done | Use version 3.3.1 |
| 26 | 2026-12-27 | 4 | Version 3.3.1: a warning for the shield system, and a light must be on for 2 seconds | `src\Game\WarningWatch.cs` (new), `SystemWarnings.cs`, `Controller.cs`, `StatPanel.cs`, tests, `package\README.txt`, `release\3.3.1` | Done | Use version 3.1.0 |
| 25 | 2026-12-27 | 4 | Version 3.3.0: names the ship's systems that have a problem | `src\Game\SystemWarnings.cs` (new), `src\Overlay\StatPanel.cs`, `Controller.cs`, tests, `package\README.txt`, `release\3.3.0` | Done | Use version 3.2.0 |
| 24 | 2026-12-27 | 4 | Version 3.2.0: a small reminder to repair, refuel and rearm after landing | `src\Game\LandedReminder.cs` (new), `PanelContent.cs`, `src\Overlay\StatPanel.cs`, `Controller.cs`, tests, `package\README.txt`, `release\3.2.0` | Done | Use version 3.1.0 |
| 23 | 2026-12-27 | 4 | Version 3.1.0: in quantum travel, a small ship flies along a line that fills up until arrival, with the percentage | `src\Game\TravelWatch.cs` (new), `PanelContent.cs`, `src\Overlay\StatPanel.cs`, `Controller.cs`, tests, `package\README.txt`, `release\3.1.0` | Done | Use version 3.0.0 |
| 22 | 2026-12-24 | 7 | Version 3.0.0, to share: 2.1.0 with a new version number and an updated README | `src\IER-Overlay.csproj`, `package\README.txt`, `release\3.0.0` | Done | Use version 2.0.0 |
| 21 | 2026-12-24 | 4, 5 | Version 2.1.0: yellow flashes while the pilot's health is low, with the level in the tray menu | `src\Game\HealthWatch.cs`, `DamageWatch.cs`, `PanelContent.cs`, `src\Overlay\EdgeLights.cs`, `src\Controller.cs`, `Settings.cs`, tests, `package\README.txt`, `release\2.1.0` | Done | Set Low health flashes to Off, or use version 2.0.0 |
| 20 | 2026-12-24 | 7 | Version 2.0.0, to share: 1.3.1 with a new version number and an updated README | `src\IER-Overlay.csproj`, `package\README.txt`, `release\2.0.0` | Done | Use version 1.3.1 |
| 19 | 2026-12-24 | 4 | Version 1.3.1: flash colours are blue, purple and yellow for the shield, and red for the hull | `src\Game\DamageWatch.cs`, `src\Overlay\EdgeLights.cs`, `src\Controller.cs`, tests, `package\README.txt`, `release\1.3.1` | Done | Use version 1.3.0 |
| 18 | 2026-12-24 | 4 | Version 1.3.0: the colour of a damage flash shows what is left of the shield, and the hull is purple | `src\Game\DamageWatch.cs`, `FlashPulse.cs`, `src\Overlay\EdgeLights.cs`, `src\Controller.cs`, tests, `package\README.txt`, `release\1.3.0` | Done | Use version 1.2.1 |
| 17 | 2026-12-24 | 4 | Version 1.2.1: damage flashes no longer wait for the game's hit warning | `src\Game\DamageWatch.cs`, `src\Controller.cs`, tests, `package\README.txt`, `release\1.2.1` | Done | Use version 1.2.0 |
| 16 | 2026-12-24 | 4, 5 | Version 1.2.0: damage flashes at the edges of the screen, and the version in the tray | `src\Game\DamageWatch.cs`, `FlashPulse.cs`, `src\Overlay\EdgeLights.cs`, `src\Controller.cs`, `Settings.cs`, `App.cs`, tests, `package\README.txt`, `release\1.2.0` | Done | Untick Damage flashes, or use version 1.1.3 |
| 15 | 2026-12-23 | 5 | Version 1.1.3: the panel is drawn on the processor, which ends the delay | `src\Overlay\OverlayWindow.cs`, tests, `package\README.txt`, `release\1.1.3` | Done | Remove the `RenderMode` line. The delay then comes back |
| 14 | 2026-12-23 | 4, 5 | Version 1.1.2: 20 refreshes a second instead of 5, and weak shield sides drawn at their real size | `src\Controller.cs`, `src\Overlay\StatPanel.cs`, tests, `package\README.txt`, `release\1.1.2` | Done | Use version 1.1.1 |
| 13 | 2026-12-23 | 4 | Version 1.1.1: the faces of a quadrant shield are four quadrants inside the icon, and the four numbers are gone | `src\Overlay\StatPanel.cs`, `src\Game\PanelContent.cs`, `package\README.txt`, `release\1.1.1` | Done | Use version 1.1.0 |
| 12 | 2026-12-23 | 4 | Version 1.1.0: each face of a quadrant shield, as four arcs and four percentages | `src\Game\PanelContent.cs`, `PilotStats.cs`, `src\Overlay\StatPanel.cs`, tests, `package\README.txt`, `release\1.1.0` | Done | Use version 1.0.0 |
| 11 | 2026-12-20 | 7 | Version 1.0.0: one zip that runs without installing anything, with a README, licences and notices. New: a script that makes the package, and a self-check that it uses | `package.ps1`, `package`, `src\SelfCheck.cs`, `App.cs`, `IER-Overlay.csproj`, `release\1.0.0` | Done | Use version 0.6.0 |
| 10 | 2026-12-20 | 4, 5 | Version 0.6.0: new icons and panel, colours per manufacturer with a tray menu to change them, and no shields in NAV mode | `src\Overlay\StatPanel.cs`, `Icons.cs`, `MakerColors.cs`, `src\Game\ShipMaker.cs`, `PanelContent.cs`, `src\Settings.cs`, `Controller.cs`, tests, `release\0.6.0` | Done | Use version 0.5.0 |
| 9 | 2026-12-20 | 4 | Version 0.5.0: Combat view in SCM mode, with three new icons | `src\Game\PanelContent.cs`, `src\Overlay\Icons.cs`, tests, `release\0.5.0` | Done | Use version 0.4.0 |
| 8 | 2026-12-20 | 4 | Version 0.4.0: a second line with location, jurisdiction, armistice zone and CrimeStat | `src\Game\Whereabouts.cs`, `src\Overlay\StatPanel.cs`, `Icons.cs`, `Controller.cs`, tests, `release\0.4.0` | Done | Use version 0.3.0 |
| 7 | 2026-12-20 | 5 | Version 0.3.0: opacity, size, moving the panel, reset position, and start with Windows, all in the tray menu and remembered | `src\Settings.cs`, `StartupEntry.cs`, `Controller.cs` (split from `App.cs`), `src\Overlay`, tests, `release\0.3.0` | Done | Untick Start with Windows, use version 0.2.0, and delete `%APPDATA%\IER-Overlay` |
| 6 | 2026-12-20 | 4 | Version 0.2.0: the panel changes between Pilot, Ship and Quantum travel, and pilot stats below 20% also appear in the other two. Three new icons of our own | `src\Game\PanelContent.cs`, `PilotStats.cs`, `src\Overlay\StatPanel.cs` (was `PilotPanel.cs`), `Icons.cs`, `App.cs`, tests, `release\0.2.0` | Done | Use version 0.1.1 |
| 5 | 2026-12-20 | 5 | Moved the panel from 25% to 20% across, and built version 0.1.1 in its own folder | `src\Overlay\GameWindow.cs`, `tests\PanelTests.cs`, `release\0.1.1` | Done | Use `game.Width / 4` again and rebuild |
| 4 | 2026-12-20 | 4 | Pilot panel: health, oxygen, food, hydration and body temperature, at the top of the screen with its left edge 25% across | `src\Game\PilotStats.cs`, `src\Overlay`, `tests\PanelTests.cs` | Done | Delete those files |
| 3 | 2026-12-20 | 3 | Copied the telemetry connection and its tests from the plugin, without the code for game actions. New: it gives up on a service that sends nothing for 10 seconds. The plugin wasn't changed | `src\Game`, `src\Protos`, `tests\TelemetryClientTests.cs` | Done | Delete those files |
| 2 | 2026-12-20 | 2 | Created the tray app, version 0.1.0. Same NuGet packages as the plugin | `src`, `tests` | Done | Delete both folders |
| 1 | 2026-12-19 | 0 | Created the project folder with the plan and tracker files | `PLAN.md`, `TRACKER.md` | Done | Delete the folder |

## Waiting on

| Since | Item | Who |
|---|---|---|
| 2026-12-27 | Sleep mode of 4.3.0: start the game a second time without restarting the overlay, and check that the panel comes back | User |
| 2026-12-27 | Watch for false landing gear flashes: low and fast, in open space, near a station and in a larger ship | User |
| 2026-12-27 | Find out whether an open inside door also shows DOORS OPEN, with a ship that has both kinds | User |
| 2026-12-27 | See whether the light of a damaged quantum drive changes while it spools. Optional: a damaged cooler, power plant, engine or radar | User |
| 2026-12-27 | Have the member try Borderless, and the test in Windowed mode | User |
| 2026-12-20 | Confirm that 0.6.0 shows no shields in NAV mode | User |
| 2026-12-20 | Check the hull value the next time the ship is damaged | User |
| 2026-12-20 | Check the new position, that mouse and keys always reach the game, and that the panel hides on Alt+Tab | User |

## Checks

| Date | Plan step | Check | Result |
|---|---|---|---|
| 2026-12-19 | 0 | The game's window allows an overlay on top | Looks good: borderless, 3440 x 1440, and not reported as exclusive fullscreen. Not yet tried with a real overlay |
| 2026-12-19 | 0 | More than one program can read telemetry at once | Pass: three were connected to LIVE at the same time |
| 2026-12-19 | 0 | The plugin's connection code can be reused without Logitech's SDK | Pass: `TelemetryClient.cs` and `GameLocator.cs` don't use it, and the plugin's tests already build them separately |
| 2026-12-20 | 2 | Release build | Pass: 0 warnings, 0 errors |
| 2026-12-20 | 3, 4 | All tests: connection against a fake game, pilot values, position, redraw only on changes, and that the window ignores the mouse and doesn't take the focus | Pass: 32 of 32 |
| 2026-12-20 | 4 | Picture of the panel, normal and stale | Pass |
| 2026-12-20 | 2 | Tray app started with the game reported as not running | Pass: shows "Game not running", the panel stays hidden, and it exits cleanly |
| 2026-12-20 | 1, 4 | 0.1.0 in the real game, tried by the user | Pass: stays on top, values match, no visible performance drop. Mouse and keys, and hiding, weren't mentioned |
| 2026-12-20 | 5 | 0.1.1: all tests | Pass: 32 of 32 |
| 2026-12-20 | 4 | 0.2.0: all tests, and pictures of the three views | Pass: 51 of 51. The pictures first showed the distance cut off; its column is now wider |
| 2026-12-20 | 4 | Contract data from LIVE | Pass: title, giver, objective and progress arrive |
| 2026-12-20 | 4 | What LIVE sends when the player takes a seat, watched for 10 minutes | Pass: the pilot seat sends the ship, instruments and shields that the Ship view needs. They came 12 seconds after "seated", probably because of the seat animation. No quantum jump and no contract progress happened in that time |
| 2026-12-20 | 4 | 0.2.0: Ship and Quantum travel views in the real game, tried by the user | Pass: Ship appears once the player controls the ship, and the destination works during a jump. Shields, hydrogen, quantum fuel and boost match, and the pilot stats return after leaving the seat. Hull not checked yet |
| 2026-12-20 | 5 | 0.3.0: all tests | Pass: 64 of 64 |
| 2026-12-20 | 5 | 0.3.0: tray menu used by a script, with temporary settings and an invisible panel | Pass: move, size, reset, start with Windows, and hiding again after the preview. Dragging with a real mouse isn't covered |
| 2026-12-20 | 5 | 0.3.0: dragging, size and opacity, tried by the user | Pass |
| 2026-12-20 | 4 | Location data from LIVE, in open space | Pass: "Nyx System", no jurisdiction, no armistice zone, CrimeStat 0 |
| 2026-12-20 | 4 | 0.4.0: all tests, pictures of every view, and the tray menu used by a script | Pass: 72 of 72 |
| 2026-12-20 | 4 | 0.4.0 in the real game, tried by the user | Pass: location and jurisdiction match, and ARMISTICE appears and disappears. A CrimeStat above 0 hasn't been seen yet |
| 2026-12-20 | 4 | 0.5.0: all tests, and a picture of the Combat view | Pass: 80 of 80 |
| 2026-12-20 | 4 | 0.5.0 in the real game, tried by the user | Pass: the panel changes with SCM and NAV, and the weapon, decoy and noise numbers match |
| 2026-12-20 | 4 | Mining and salvage data | The protocol has only the seat mode for both. LIVE sent Mining and Salvage as modes, with nothing else about them |
| 2026-12-20 | 5 | HUD colour in the telemetry | Not sent. The protocol has no colour field; the manufacturer and class name are sent |
| 2026-12-20 | 4, 5 | 0.6.0: all tests, pictures of every view, and the tray menu used by a script | Pass: 91 of 91. The colour dialog itself wasn't opened |
| 2026-12-20 | 5 | 0.6.0 colours in the real game, seen by the user | Pass: "the colours look good", and they stay as they are for now |
| 2026-12-20 | 7 | 1.0.0: all tests | Pass: 91 of 91 |
| 2026-12-20 | 7 | 1.0.0: self-check of a freshly extracted zip, with the installed .NET hidden from it | Pass: it starts and draws the panel in memory. Not covered: the visible panel, the tray menu, and a PC without .NET |
| 2026-12-20 | 7 | 1.0.0: search for the Windows user name and local folders in the program and the other files | Pass: none found |
| 2026-12-20 | 7 | README compared with the code: views, warning levels, menu and status texts | Pass, after adding the temporary folder to the removal steps |
| 2026-12-20 | 5 | Start with Windows, after a real restart, tried by the user | Pass: "the restart of the machine is working" |
| 2026-12-20 | 7 | 1.0.0 in the real game, tried by the user | Pass: works the same as 0.6.0 |
| 2026-12-20 | 7 | 1.0.0 on another PC, tried by the user | Pass. No details given |
| 2026-12-20 | 7 | The name of the game's Comms menu in the README, checked by the user | Pass |
| 2026-12-23 | 4 | 1.1.0: all tests, and pictures of the split shield | Pass: 99 of 99, with simulated ships. LIVE has so far only been seen sending one face |
| 2026-12-23 | 7 | 1.1.0: self-check of a freshly extracted zip, with the installed .NET hidden from it | Pass |
| 2026-12-23 | 4, 7 | 1.1.1: all tests, pictures of the four quadrants, and the self-check of a freshly extracted zip | Pass: 99 of 99, with simulated ships |
| 2026-12-23 | 4 | 1.1.1 in a real quadrant ship (Corsair), tried by the user | Pass: the four quadrants appear, and damage to the back shows on the right side and on time. The recharge shows 1.5 to 2 seconds late, see Problems |
| 2026-12-23 | 4 | LIVE data during a fight, recorded read-only | A frame every 52 ms. The shield drop and the hit warning arrive within 50 ms of each other. After 9 seconds without a change, a face recharges smoothly, in 4.4 to 4.8 seconds |
| 2026-12-23 | 5 | Processor use of an off-screen test panel, old and new refresh rate, with the game running | 1.7% to 2.8% of one core with steady values, 9.4% to 14.0% with a value that changes on every refresh |
| 2026-12-23 | 4, 7 | 1.1.2: all tests, the tray menu used by a script, and the self-check of a freshly extracted zip | Pass: 100 of 100 |
| 2026-12-23 | 4 | 1.1.2 in the real game, tried by the user | Fail: the shield reacts later than in 1.1.1 |
| 2026-12-23 | 5 | Drawing time of an off-screen test panel, with the game using 93 to 97% of the graphics card | 3 ms, 9 ms at worst, on the graphics card as well as on the processor. Not covered: the last step, where Windows puts the panel on the screen |
| 2026-12-23 | 5 | Pictures of the game during a fight, with the raw data, agreed with the user. The pictures are deleted | The data follows the game's own shield display. The panel of 1.1.2 froze for up to 20 seconds. Front, back and right are on the correct side in the data |
| 2026-12-23 | 5 | Time until a new value is visible, measured with small test panels on the second monitor, with the graphics card 92 to 96% busy | Drawn on the graphics card: 1.3 seconds, 4.0 at worst. On the processor: 0.04 seconds, 0.09 at worst. The earlier test off-screen was not valid |
| 2026-12-23 | 5, 7 | 1.1.3: all tests, and the self-check of a freshly extracted zip | Pass: 101 of 101 |
| 2026-12-24 | 5 | 1.1.3 in a fight, tried by the user | Pass: "the overlay is responsive" |
| 2026-12-24 | 4 | Damage flashes with the recorded fight of 2026-12-23 | Pass: front, hull, right and back light up when they are hit, and nothing does during a recharge |
| 2026-12-24 | 5 | Damage flashes on the second monitor, with the game running | Pass: they fade smoothly. All four edges without a break use 56% of one processor core |
| 2026-12-24 | 5, 7 | 1.2.0: all tests, the tray menu used by a script, and the self-check of a freshly extracted zip | Pass: 115 of 115 |
| 2026-12-24 | 4 | 1.2.0: damage flashes in the real game, tried by the user | Pass with a quadrant shield. Fail with a bubble shield, see Problems |
| 2026-12-24 | 4, 7 | 1.2.1: all tests, the recorded fight again, the values recorded in the Cutlass Black, and the self-check of a freshly extracted zip | Pass: 114 of 114 |
| 2026-12-24 | 4, 7 | 1.3.0: all tests, the recorded fight again, a picture of the five colours, and the self-check of a freshly extracted zip | Pass: 123 of 123. In the recording, each side changes colour below 50, 25 and 10% |
| 2026-12-24 | 4, 7 | 1.3.1: all tests, a picture of the four colours, and the self-check of a freshly extracted zip | Pass |
| 2026-12-24 | 4, 5 | 1.3.1 in the real game, tried by the user | Pass: "everything is tested. and the colours worked fine" |
| 2026-12-24 | 7 | 2.0.0: all tests, the tray menu used by a script, a search for personal names, and the self-check of a freshly extracted zip | Pass: 121 of 121 |
| 2026-12-24 | 4, 7 | 2.1.0: all tests, the tray menu used by a script, and the self-check of a freshly extracted zip | Pass: 134 of 134 |
| 2026-12-24 | 7 | 3.0.0: all tests, the tray menu used by a script, a search for personal names, and the self-check of a freshly extracted zip | Pass: 134 of 134 |
| 2026-12-27 | 4, 7 | 3.1.0: all tests, pictures of the start, middle and end of a jump, and the self-check of a freshly extracted zip | Pass: 146 of 146, with simulated jumps |
| 2026-12-27 | 4 | Does LIVE 5.0.205.51942 send an armour value? 15 seconds of data from the pilot seat of an undamaged Ironclad in SCM mode, read-only | No: not in the protocol, and no unknown fields in the data |
| 2026-12-27 | 4 | 3.1.0: the line of a jump in the real game, tried by the user | Pass: "the line in the 3.1 looks good" |
| 2026-12-27 | 4, 5 | Low health flashes on foot in the real game, tried by the user | Pass |
| 2026-12-27 | 4 | Does LIVE say that a ship is landed? Data from a landed Ironclad, read-only | Pass: landed, gear deployed. Nothing about the services of the pad |
| 2026-12-27 | 4, 7 | 3.2.0: all tests, pictures of the reminder, the tray menu used by a script, and the self-check of a freshly extracted zip | Pass: 157 of 157, with simulated ships |
| 2026-12-27 | 4, 7 | 3.3.0: all tests, pictures of the warnings, the tray menu used by a script, and the self-check of a freshly extracted zip | Pass: 171 of 171, with simulated ships |
| 2026-12-27 | 4 | 3.3.0 in the real game: an Origin m80 with its quantum drive at 14% health (read by the user), warning lights recorded for 4 minutes, read-only | Fail: no warning, because the game sends none. The drive's light is normal in NAV and off in SCM. The hull stays at 100%. Not tried: spooling the drive |
| 2026-12-27 | 4 | The same ship with a damaged shield generator (read by the user), read-only | The shield light is steady at minor while the shield is at 100%. It was normal for part of the recording before that. 3.3.0 left this light out |
| 2026-12-27 | 4, 7 | 3.3.1: all tests, a picture, the tray menu used by a script, and the self-check of a freshly extracted zip | Pass: 172 of 172, with simulated ships |
| 2026-12-27 | 4 | 3.3.1 in the real game, in the damaged Origin m80, tried by the user | Pass: the shield system warning shows. The quantum drive still shows nothing, as expected, because the game reports it as normal |
| 2026-12-27 | 4 | The reminder after landing in the real game, tried by the user | Pass |
| 2026-12-27 | 4, 7 | 3.4.0: all tests, pictures, the tray menu used by a script, and the self-check of a freshly extracted zip | Pass: 182 of 182, with simulated ships |
| 2026-12-27 | 4, 7 | 3.4.1: all tests, a picture, the tray menu used by a script, and the self-check of a freshly extracted zip | Pass: 174 of 174, with simulated ships |
| 2026-12-27 | 4, 7 | 3.4.2: all tests, a picture, the tray menu used by a script, and the self-check of a freshly extracted zip | Pass: 179 of 179, with simulated ships |
| 2026-12-27 | 4 | 3.4.2 in the real game, in an Origin m80, tried by the user and recorded read-only for 2 minutes | Fail: UNLOCKED never goes away. The game keeps sending "unlocked" while the ship is locked and unlocked. The door state did change from open to closed |
| 2026-12-27 | 4, 7 | 3.4.3: all tests, a picture, the tray menu used by a script, and the self-check of a freshly extracted zip | Pass: 175 of 175, with simulated ships |
| 2026-12-27 | 4 | Height and landing gear from LIVE, recorded read-only in an Origin m80 in a hangar, up to 17.5 m | Pass: both follow the ship. Lowering the gear takes 4 seconds. Standing on the ground reads 3.7 m. Not recorded: open space and fast, low flight |
| 2026-12-27 | 4, 7 | 3.5.0: all tests, the tray menu used by a script, and the self-check of a freshly extracted zip | Pass: 196 of 196, with simulated ships |
| 2026-12-27 | 4, 5 | 3.5.0: the landing gear flashes in the real game, tried by the user | Pass: "the landing gear warnings worked". Not said: open space, near a station, low and fast |
| 2026-12-27 | 4 | 3.5.0: DOORS OPEN in the real game, tried by the user | Pass: "doors open as well works". Not said: inside doors |
| 2026-12-27 | 4 | The quantum drive from LIVE before a jump, recorded read-only in an Origin m80 with a repaired drive | Spool fills in 6 seconds in NAV, calibration in 5 seconds, and it starts again from 0. The state stays "idle", and no destination is sent. Not recorded: the jump itself, and a damaged drive |
| 2026-12-27 | 4, 7 | 3.6.0: all tests, pictures, the tray menu used by a script, and the self-check of a freshly extracted zip | Pass: 214 of 214, with simulated ships |
| 2026-12-27 | 4 | 3.6.0: the spool and calibration bars in the real game, tried by the user | Pass: "the bars are looking good", and "the jump animation is working as well" |
| 2026-12-27 | 4 | The air around the player from LIVE, recorded read-only while the user left and entered a ship | Pass: "breathable" changes at once outside, inside, and when the ship is opened |
| 2026-12-27 | 4, 7 | 3.7.0: all tests, pictures, the tray menu used by a script, and the self-check of a freshly extracted zip | Pass: 218 of 218, with simulated players |
| 2026-12-27 | 4, 5, 7 | 3.8.0: all tests, pictures, the real tray menu opened and used by a script, and the self-check of a freshly extracted zip | Pass: 230 of 230. The script first found that Show everything stayed grey; solved before packaging |
| 2026-12-27 | 6 | 3.8.0, with the air dial of 3.7.0, tried in the game by the user | Pass: "it works as expected" |
| 2026-12-27 | 7 | 4.0.0: README compared with the code, all tests, the example pictures looked at, the tray menu used by a script, the self-check of a freshly extracted zip, and a search for personal names in the zip | Pass: 231 of 231, and no names found. SHA-256 `EB066EC006E4977D079147D9E1A5F83E6459D0FE259AED4C25D3B57385DA78A0` |
| 2026-12-27 | 5, 7 | 4.1.0: all tests, the real tray menu used by a script with a simulated game that started and closed three times, idle use compared with 4.0.0, the self-check of a freshly extracted zip, and a search for personal names | Pass: 232 of 232, and 22 of 22 in the script. Asleep: 0 refreshes in 45 seconds, 4.0.0: 713. Not tried in the real game. SHA-256 `B8AE3C68EA3EEC6EE3322AF814B034B9D0C03BB1F38D3C139718BCABE06CB2B9` |
| 2026-12-27 | 4, 5, 7 | 4.2.0: all tests, pictures looked at, the real tray menu used by a script, processor use of still and moving icons, the self-check of a freshly extracted zip, and a search for personal names | Pass: 236 of 236, and 25 of 25 in the script. Moving icons cost about 2.5% more of one core. Not tried in the real game. SHA-256 `821C8F602204B1942EFA112FF3C5787C145394BEAF30C738832A2414B18C3779` |
| 2026-12-27 | 4, 5, 7 | 4.3.0: all tests, pictures, the real tray menu used by a script, the self-check of a freshly extracted zip, and a search for personal names. The saved source of 4.2.0 extracted and tested | Pass: 233 of 233, 23 of 23 in the script, and 236 of 236 for the saved source. Not tried in the real game. SHA-256 `EB393AEEDB26A05913098D0EAF042BCD54DD8007D3262658F241BEC8F0AE7031` |
| 2026-12-27 | 5, 6 | 4.3.0 in the real game, one session of 7 minutes, recorded read-only every 5 seconds. Processor use as an average of one core | Pass: it woke when the game started and slept after it closed. Asleep before: 0.2%. Panel hidden: 1.2%. Panel showing: 4.5%, typically 1.9%, with one sample of 41% while the flash windows were open. Asleep after, 3 minutes: 0.2%. Private memory 148 to 186 MB, and no build-up in this short session. Not measured: frame rate, graphics card, Alt+Tab, a second start |
| 2026-12-27 | 6 | The raised icons of 4.3.0, tried in the game by the user | Pass: "the icons looks way better". The user asked for change notes to publish it |

## Problems

| Date | Problem | Outcome |
|---|---|---|
| 2026-12-20 | A build fails while the overlay runs, because its files are in use | Solved: each version is built into its own folder under `release` |
| 2026-12-23 | The shield shows seconds later than in the game (seen by the user in 1.1.1 and 1.1.2) | Cause found: Windows drew the panel on the graphics card, where it had to wait for the game. Solved in 1.1.3 by drawing on the processor, and confirmed by the user in a fight |
| 2026-12-24 | No damage flashes with a bubble shield (seen by the user in 1.2.0) | Cause found: the code waited for the game's hit warning, which stays off in the Cutlass Black while its shield drops 8% per hit. Solved in 1.2.1 by not using that warning. Confirmed by the user |
| 2026-12-27 | One member gets data, but the panel doesn't appear on top of the game. They use the graphics card's upscaling | Open. Not reproduced. Suspected: exclusive fullscreen |
| 2026-12-27 | System warnings don't show a badly damaged quantum drive (seen by the user in 3.3.0) | Open. The game reports the drive as normal and sends no health per component. Not yet known: whether any damaged system turns its light to minor or major |
