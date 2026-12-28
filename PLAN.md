# Plan: IER Overlay for Star Citizen

Last updated: 2026-12-27

Everything about what we intend to do, and why, goes in this file. What was actually done goes in [TRACKER.md](TRACKER.md).

## Goal

A small Windows app that shows live Star Citizen stats on top of the game, in the way Discord's overlay does. It runs in the tray, appears when the game runs, and never takes mouse or keyboard input from the game.

It uses the same telemetry as the Loupedeck plugin (`../Stardeck-loupdeck/IER-Flight-Deck`), and works whether or not that plugin is running.

## Current status

**Version 4.3.0 is packaged to share: `release\4.3.0\IER-Overlay-4.3.0.zip`.** The user tried it in the game: the icons look "way better", and it wakes and sleeps with the game. It has the raised icons of 4.2.0 without any movement, and the sleep mode of 4.1.0. The current code is this version. The code of 4.2.0, with the moving icons, is kept in `release\4.2.0\source-4.2.0.zip`.

**Version 4.2.0 is packaged, and not yet tried in the game: `release\4.2.0\IER-Overlay-4.2.0.zip`.** The icons have depth, and the icon of a low value moves. It includes the sleep mode of 4.1.0.

**Version 4.1.0 is packaged, and not yet tried in the game: `release\4.1.0\IER-Overlay-4.1.0.zip`.** The overlay sleeps while the game is closed, and wakes when it starts.

Version 4.0.0 is packaged: `release\4.0.0\IER-Overlay-4.0.0.zip`. It's the same program as 3.8.0, with a new version number, a README checked against the code, and an `examples` folder with pictures. Members who have 3.0.0 can go straight to it.

Version 3.8.0 was tried in the game by the user: "it works as expected". Its package is `release\3.8.0\IER-Overlay-3.8.0.zip`. The user chooses what the panel shows, and streamer mode hides the location. The tray menu has new groups. It includes the air dial of 3.7.0.

Version 3.7.0 is packaged: `release\3.7.0\IER-Overlay-3.7.0.zip`. On foot, a dial next to the body temperature shows whether the air is safe to breathe.

**Version 3.6.0 is packaged to share: `release\3.6.0\IER-Overlay-3.6.0.zip`.** Before a jump, two bars show the quantum drive getting ready. The user tried the bars in the game, and they look good. The line of the jump follows them correctly.

**Version 3.5.0 is packaged: `release\3.5.0\IER-Overlay-3.5.0.zip`.** The edges give a double red pulse before a landing with the gear up. The user tried that and DOORS OPEN in the game, and both work.

Version 3.4.3: flying with open doors is a system warning. Don't share 3.4.2: its UNLOCKED warning never went away. It replaces 3.4.0, which had a separate row for doors and lights.

**Version 3.3.1 is packaged: `release\3.3.1\IER-Overlay-3.3.1.zip`.** It adds the shield system to the system warnings. The user tried that and the reminder after landing in the game, and both work. Don't share 3.3.0.

Version 3.3.0: the panel names the ship's systems that have a problem.

Version 3.2.0: after landing, the panel shows a small reminder to repair, refuel and rearm.

Version 3.1.0 is packaged to share: `release\3.1.0\IER-Overlay-3.1.0.zip`. In quantum travel, a small ship flies along a line that fills up until arrival, with the percentage. The user tried it in the game: "the line in the 3.1 looks good".

Version 3.0.0 is packaged to share: `release\3.0.0\IER-Overlay-3.0.0.zip`. It's the same program as 2.1.0, with a new version number and an updated README.

Version 2.1.0: the edges pulse yellow while the pilot's health is low. The user confirmed on foot in the game that it works.

Version 2.0.0 was made to share. It's the same program as 1.3.1, with a new version number and an updated README.

Version 1.3.1 gives a damage flash the colour of how much is left of the side that is hit. The user tested everything in the game, and it works.

Version 1.2.1 fixed the damage flashes for bubble shields.

Version 1.2.0 added the version in the tray, and light at the edges of the screen while the ship is being hit. The flashes worked in a quadrant ship, but not with a bubble shield.

Version 1.1.3 draws the panel on the processor, because the busy graphics card made it freeze for seconds. The user confirmed in a fight that the overlay is responsive.

Version 1.1.2 refreshes 20 times a second instead of 5, and draws weak shield sides at their real size, so that a recharge shows sooner. The user saw the shield react even later with it. Don't share 1.1.2 or older.

In version 1.1.1, a shield with four faces (quadrant) got a circle in four quadrants as its icon, one per face. The user tried it in a Corsair and it works. The recharge shows 1.5 to 2 seconds late.

Version 1.0.0 was the first package, as one zip. It runs without installing anything and includes a README and the licences. It shows the same as 0.6.0. The user tried it in the game and on another PC, and it works. Don't share it any more: it has the delay that 1.1.3 solved.

Version 0.6.0 got a new look, a colour per ship manufacturer, and no shields in NAV mode. The user tried it in the game and likes the colours, so the estimates stay for now.

Version 0.5.0 added the Combat view, shown only in SCM mode. The user tried it in the game: the panel changes with the mode, and the numbers match.

Version 0.4.0 added a line with the location, jurisdiction, armistice zone and CrimeStat. The user tried it in the game: location and jurisdiction match, and ARMISTICE appears and disappears correctly.

Version 0.3.0 added the settings for daily use: opacity, size, moving the panel, and starting with Windows. The user tried dragging, size and opacity, and they work. Starting with Windows works after a restart.

The three views (Pilot, Ship and Quantum travel) work in the game, with no visible loss of performance. Only the hull value hasn't been checked.

## Next

Share 4.3.0. The landing gear flashes of 3.5.0 work in the game. Watch for false ones in open space, near a station, and in a larger ship. Find out whether inside doors count as open doors. See whether the light of a damaged quantum drive changes while it spools. Find out why the panel doesn't appear on top of the game for one member, who uses the graphics card's upscaling (see Problems in the tracker). Ideas for later are under "What the panel shows".

Try 4.3.0 with the real game, before sharing it: the sleep mode and the raised icons, see step 5. Compare it with the moving icons of 4.2.0, and choose one.

## Open questions

None at the moment.

## Decisions

| Date | Decision | Reason |
|---|---|---|
| 2026-12-19 | Separate project in `Source\IER-Overlay`, with its own plan and tracker | Asked for by the user |
| 2026-12-19 | Display only. The app never sends a game action | Asked for by the user. The code for sending actions is left out completely |
| 2026-12-19 | Runs in the tray or background | Asked for by the user |
| 2026-12-20 | Start with the Pilot panel | Asked for by the user |
| 2026-12-20 | One panel in one place, whose content changes with the situation in the game | Asked for by the user. The conditions are discussed later |
| 2026-12-20 | Position: at the top of the screen, with the left edge of the panel 20% of the way across (first 25%) | Asked for by the user after trying 25% in the game |
| 2026-12-20 | For the monitor only. No VR support | The user plays in VR only occasionally. Use "Show overlay" in the tray menu, or don't start the app, when playing in VR |
| 2026-12-20 | Use the real Pilot panel for the overlay checks, not a throwaway window | It's just as small, and it's what we need to test anyway |
| 2026-12-20 | Three views: Pilot, Ship, Quantum travel | Agreed with the user |
| 2026-12-20 | Pilot stats below 20% also appear in the other views | Asked for by the user. The colours keep their own levels, so health is already amber below 50% in the Pilot view |
| 2026-12-20 | The Combat view appears only in SCM mode | Asked for by the user |
| 2026-12-20 | Low fuel also appears in the Combat view | Our choice: fuel isn't part of that view, and running out would otherwise go unseen |
| 2026-12-20 | No mining or salvage view for now | Decided by the user, until the game sends enough data |
| 2026-12-20 | No shields in the Ship view in NAV mode | Asked for by the user: the shields are off in that mode |
| 2026-12-20 | New look: two-tone icons in ring gauges, and an angled frame | The user found the icons too simple |
| 2026-12-20 | Colour per manufacturer, which the user can correct | The user's HUD changes colour with the manufacturer, and the game doesn't send that colour |
| 2026-12-20 | Location, jurisdiction, armistice zone and CrimeStat as a second line in every view | The user asked for the information. The line is our choice: it keeps the panel about as wide as it was |
| 2026-12-20 | Don't show the contract yet | Asked for by the user |
| 2026-12-20 | Version 1 is one download that runs without installing anything | Asked for by the user. .NET is built into the program, which makes the zip about 61 MB |
| 2026-12-23 | Show each face of a quadrant shield. Other shields stay one percentage | Asked for by the user. The game sends the number of faces, so the panel chooses by itself |
| 2026-12-23 | Show the faces inside the shield icon, without a number per face (1.1.0 had numbers next to it) | Asked for by the user |
| 2026-12-23 | Refresh 20 times a second, as often as the game sends data | Agreed with the user, to show a recharge sooner. It costs about 1% more of one processor core while nothing changes |
| 2026-12-23 | Draw the panel on the processor, not on the graphics card | The game keeps the graphics card 92 to 97% busy, and the panel then froze for seconds |
| 2026-12-24 | Light the edges of the screen while the ship is hit: all edges for a bubble shield, only the hit sides for a quadrant, all edges for the hull | Asked for by the user |
| 2026-12-24 | Flash colour by what is left of the side: blue from 50%, purple below 50%, yellow below 25%, and red for the hull | Asked for by the user, after first trying more colours in 1.3.0 |
| 2026-12-24 | Yellow flashes on all edges while the pilot's health is below a level: 10, 20, 30 (default), 40 or 50%, chosen in the tray menu | Asked for by the user. Our choices: one pulse every two seconds, an Off choice, and only when not in control of a ship |
| 2026-12-24 | Ship 1.3.1 as 2.0.0, and 2.1.0 as 3.0.0 | Asked for by the user |
| 2026-12-24 | Show the version in the tray | Asked for by the user, to be sure which version runs |
| 2026-12-27 | A jump also shows as a line that fills up, with a small ship, and keeps the numbers | Asked for by the user |
| 2026-12-27 | The line follows the travel time, not the distance | It belongs to the time of arrival. The game only sends the time left, so the overlay measures the time since the start |
| 2026-12-27 | No mission count, tracked mission or armour for now. Try again when the telemetry changes | User. The game doesn't send a mission count or armour |
| 2026-12-27 | A small reminder to repair, refuel and rearm after landing, also where the services may not exist | Asked for by the user. The game doesn't say what a pad offers |
| 2026-12-27 | System warnings: only the systems with a problem | Asked for by the user, from a list of ideas |
| 2026-12-27 | Open doors in flight are one of the system warnings. No separate row, and nothing about lights | User |
| 2026-12-27 | Landing helper: only red flashes when close to the ground with the gear up, as a double pulse | User. The double pulse tells it apart from hull damage |
| 2026-12-27 | Show the quantum drive getting ready | Asked for by the user, from the list of ideas |
| 2026-12-27 | The air is a dial next to the body temperature that is always there, not a warning: blue when breathable, red when not | User |
| 2026-12-27 | The user chooses what the panel shows. A hidden dial doesn't come back as a warning | User |
| 2026-12-27 | Streamer mode hides the location, jurisdiction and quantum destination. CrimeStat stays | User |
| 2026-12-27 | Tray menu: Position and look for moving, position, opacity, size and colours, and Flashes for the three kinds of flashes | User |
| 2026-12-27 | Sleep mode while the game is closed: one process, and the tray icon stays visible | User. A separate watcher would save about 130 MB of memory, but hardly any processor time. Hiding the icon saves next to nothing |
| 2026-12-27 | Raised icons that stand still, and move only while their value is low. A switch in the tray menu, on by default | User, from four mockups. Icons that always move would distract, and turning ones are hard to read at this size |
| 2026-12-27 | Also a version with the raised icons and no animations: 4.3.0 | Asked for by the user. The animations and their switch are left out completely |
| 2026-12-27 | A private GitHub repository, https://github.com/KSP5585/IER-Overlay, with this plan and the tracker in it. The zips go to its Releases page | User |

### Proposed, not yet confirmed

Version 0.1.0 is built on these proposals.

| Proposal | Reason |
|---|---|
| An ordinary always-on-top window. Nothing is injected into the game, and no graphics calls are hooked | Injecting could trigger the anti-cheat. It also breaks CIG's terms, which forbid bypassing security |
| C# with .NET 10 and WPF | The plugin's telemetry code is C# and can be reused. WPF supports see-through windows, and the SDK is already installed |
| A small window around the panel, not one over the whole screen | A see-through window is redrawn in memory, so a 3440 x 1440 one would cost far more |
| Copy the telemetry code from the plugin instead of sharing one library | The plugin works and shouldn't be put at risk. The cost: a connection fix must be made in both projects |
| Show the overlay only while the game is the active window | An always-on-top window would otherwise cover other programs |
| No keyboard shortcuts in the first version. Everything is in the tray menu | The user wants no inputs |
| A horizontal strip | It fits along the top of the screen, left of the middle |
| Name: "IER Overlay" | Matches the folder and the plugin. Uses no CIG names |

## How it will work

```
Star Citizen (127.0.0.1:2942)
      |  about 20 frames a second
Telemetry client      finds the game, reads the passphrase, reconnects
      |
Panel content         turns a frame into text, percentages and warning levels
      |  only when a shown value changes, at most 20 times a second
Panel window          see-through, always on top, ignores the mouse
      |
Tray icon             connection state, show or hide, move panels, exit
```

### The overlay windows

- Window styles: `WS_EX_LAYERED`, `WS_EX_TRANSPARENT` (clicks reach the game), `WS_EX_NOACTIVATE` (never takes the focus) and `WS_EX_TOOLWINDOW` (not in Alt+Tab).
- Positions are stored relative to the game window, so they follow it to another monitor or resolution.
- The game must run borderless or windowed. Exclusive fullscreen would hide the overlay.

### Tray menu

- Version and connection state, also shown when the mouse is on the icon
- Show overlay. Always on after a start, so that the panel can't seem broken
- Move panel: the panel accepts the mouse, and stays visible while the game isn't the active window. A right-click on the panel ends it
- Reset position
- Opacity: 100, 85, 70, 55 or 40%
- Size: 75, 90, 100, 115, 130 or 150%
- Colours: match the ship (on by default), choose the colour for the manufacturer of the current or last ship, and undo that choice
- Icon animations (only in 4.2.0): on by default. Turning them on shows low values as an example when there is no pilot
- Damage flashes: on by default. Turning them on shows every colour once
- Low health flashes: Off, 10, 20, 30 (default), 40 or 50%. Choosing a level shows an example
- Start with Windows: off by default. It's an entry for the current user in `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`, and follows the version that was started last
- Reconnect
- Exit

After a change of opacity, size or position, the panel is shown for 4 seconds, so that the result is visible while the game isn't the active window. Without a pilot it shows example values.

The choices are kept in `%APPDATA%\IER-Overlay\settings.json`. The position is stored as a part of the game's width and height. The panel always stays inside the game's picture.

### What the panel shows

The first situation that applies decides the view:

| View | When | Shows |
|---|---|---|
| Quantum travel | The drive reports that it's travelling. Not yet while it spools and aligns | Destination, time left, distance left, quantum fuel, and a line with a small ship for the part of the time that has passed |
| Combat | In a seat that controls a vehicle, with the ship in SCM mode | Shields, hull, weapons ready, decoys, noise, boost. Hydrogen and quantum fuel are added below 20% |
| Ship | In a seat that controls a vehicle, in any other mode | Shields (not in NAV mode, where they are off), hull, hydrogen, quantum fuel, boost. What the vehicle doesn't have is left out |
| Pilot | Everything else: on foot, EVA, or a seat without vehicle data | Health, oxygen, food, hydration, body temperature |

A shield with four faces has a circle in four quadrants instead of the ring and icon, with the front at the top. Each quadrant fills from the middle with the strength of its face. The percentage is for the whole shield. Each face has its own colour: amber below 25%, red when it's down. The protocol gives the order as front, back, left, right.

Weapons turn amber when one or more can't fire, which is also the case in an armistice zone. Decoys and noise turn red at 0. The game doesn't say how many a full pod holds, so there's no "low" level.

In every view except Pilot, a pilot stat below 20% is added at the end. Body temperature has no percentage, so it's added when it turns amber: 35.5 °C and lower, or 38 °C and higher.

Below the stats, every view has a line about the place:

- **Location:** the two innermost names the game sends, for example "Lorville, Hurston". A long one is cut off.
- **Jurisdiction:** "No jurisdiction" when the game names none, which is the case in open space in Nyx.
- **ARMISTICE:** only inside an armistice zone.
- **CrimeStat:** amber from 1, red from 3, as in the plugin.

The panel takes the colour of the ship's manufacturer. The game sends the manufacturer but no HUD colour, so the colours in `MakerColors.cs` are estimates, and the user can choose the right one per manufacturer. Outside a ship it's blue. A warning also gets a lit background, because some ships are amber or red themselves.

The damage flashes are four thin windows along the edges. A side lights up when its shield drops, except in NAV mode or when the shields have no power. The game's hit warning isn't used: it stays off in some ships, such as the Cutlass Black. The colour shows what is left of that side: blue from 50%, purple below 50%, yellow below 25%. Hull damage is red on all edges, and goes before the shield colours. The colours are the same in every ship. A front/back shield uses the top and bottom edges. There is one pulse of 0.5 seconds at a time for the whole screen; hits during a pulse are shown in the next one.

The low health flashes use the same health percentage as the panel, so an injury that lowers the maximum doesn't count as low health. They stop at 0%, when the pilot is down. The game sends no direction, body part or cause for damage to the pilot.

Mining and salvage views wait until the game sends data for them. On 2026-12-20 it sent only the seat mode: nothing about the laser, the rock, the hull material or the cargo. Not checked: whether a real mining or salvage ship lists its lasers or heads as weapons. Until then, such a ship shows Combat in SCM mode, and Ship in NAV mode.

Ideas for later: frame rate and ping, the tracked contract.

Speed, altitude and G-force are left out at first, because the game's own HUD shows them.

Warning levels are the plugin's: fuel under 20% and 10%, hull, health and oxygen under 50% and 25%, food and hydration under 25% and 10%, any shield face under 25%.

Values older than 5 seconds turn grey and are marked STALE. Without a connection, in the main menu and while loading, the panel is hidden. The tray icon shows the state of the connection.

### System warnings

POWER, ENGINES, COOLING, QT DRIVE, RADAR and SHIELD SYSTEM, only while one has a problem, in every view of a vehicle. They follow the ship's own warning lights: minor is amber, major is red, and a system that is switched off isn't shown. The badges don't blink. A light must be on for 2 seconds first, because some go on briefly when the mode changes. Weapons are left out: their light goes on for seconds in NAV mode. DOORS OPEN is amber, and only shows in a spaceship that isn't landed. The game sends one state for all doors together. The game's hit light doesn't work in every ship, so these lights may not either.

### What the user can hide

Every dial, row and part of the bottom line, in the tray menu under Show on panel. Everything is shown by default. Hidden means hidden, also when a value is low; the flashes have their own settings. Nothing is shown when nothing is left. Streamer mode hides the location, the jurisdiction and the name of the quantum destination, but not CrimeStat. New dials must be added to `PanelItems.cs`; a test checks that.

### Air

The last dial of the Pilot view, always there: SAFE in the panel's colour, UNSAFE in red. It's about breathing without a helmet, and the game doesn't send whether the helmet is on. It isn't added to the views of a ship.

### Quantum drive getting ready

SPOOL and CALIBRATION, each with a bar and a percentage, and READY when both are at 100%. It takes the place of the line of a jump, and comes before the reminder after landing. Shown while the drive spools, or while calibration is above 0. A drive that is only spooled up isn't shown, because it stays that way in NAV mode. Unlike the protocol says, the game sends no "aligning" state and no destination before the jump (Origin m80, 2026-12-27).

### Landing gear flashes

A double red pulse on all edges every 2 seconds, while a spaceship is less than 30 m above the ground, slower than 50 m/s and not climbing (0.5 m/s), with its gear up. Not in the first 5 seconds after the gear went up, and not while it comes down. A height of 0 counts as no ground. The two pulses are ordinary ones, so there are still never more than two a second. They have their own switch in the tray menu.

### Reminder after landing

Shown between the stats and the location while the player controls a landed spaceship. REPAIR appears when the hull is below 100%, and REFUEL when the lower fuel level is below 90%. REARM always appears on a ship with weapons or countermeasures, because the game doesn't send the ammunition. It has the warning colours of the panel.

### Waiting for new telemetry

The game doesn't send these yet (checked 2026-12-27 with LIVE 5.0.205.51942). Check again when a game update changes the telemetry: compare the new protocol files with ours in `src\Protos`, and look for unknown fields in the live data, once on foot and once in the pilot seat.

| Wanted | What the game sends now | When it arrives |
|---|---|---|
| Number of accepted missions | Only the one tracked mission | Show the number on the line with the location and CrimeStat, in every view, while at least one mission is accepted |
| Whether repair, rearm and refuel are available at the landing pad | Only that the ship rests on a surface, which can also be bare ground. The place is only a name | Show the reminder of 3.2.0 only for the services that the pad offers |
| Ammunition and missiles left | Only whether each weapon can fire | Show REARM only when it's needed |
| Lock of the ship | It kept sending "unlocked" while the user locked and unlocked an Origin m80 several times (2026-12-27) | Show UNLOCKED as a system warning |
| Armour | One hull value for the whole ship. It isn't known whether armour counts towards it | Show it next to the hull |
| Health of each component | Only a warning light per system. A quantum drive at 14% was still reported as normal (Origin m80, 2026-12-27) | Show the components with low health |
| Mining and salvage | Only that the seat is in that mode (checked 2026-12-20) | Decide on a view then |

### Moving icons

Only in 4.2.0. In 4.3.0 the icons never move.

- An icon moves while its value is amber or red, and faster when it's red. Nothing moves while the panel is STALE.
- The movements are small and slow, and never flash. They are in `src\Overlay\IconMotion.cs`.
- Each moving icon has its own layer, so the rest of the panel isn't drawn again. The refresh goes from 20 to at most 40 a second while one moves.
- The shield with four sides keeps its circle and doesn't move. The small icons on the bottom line stay flat.

Measured on 2026-12-27 outside the game, 35 seconds each, with only the panel: 1.1% of one core with still icons, and 3.3 to 3.7% while two or six icons move. Not measured in the game.

### Sleep while the game is closed

Built in 4.1.0. The overlay stays one process, started by Start with Windows as now.

- **Asleep** while `StarCitizen.exe` isn't running: no panel or flashes, and the refreshes (up to 20 a second) stop completely. Only the search for the game goes on, every 3 seconds as now.
- **Awake** as soon as the game is found: the telemetry client reports each change of the connection, so nothing else has to keep checking. It falls asleep again when it closes. The RSI Launcher alone doesn't wake it.
- The tray icon and its menu always stay, and the top line still says "Game not running".
- Settings must keep working while asleep: the normal refresh runs while the panel is being moved, or while a preview or example flash is shown.
- No new setting. Mostly a change in `src\Controller.cs`.

Measured on 2026-12-27 with the game closed: one run of 3 minutes, all versions at the same time, with a throwaway copy of 4.0.0.

| Version | One processor core | Private memory |
|---|---|---|
| 4.0.0, freshly started | 0.53% | 170 MB |
| The same, refreshing every 3 seconds | 0.34% | 165 MB |
| Separate hidden watcher | 0.13% | 62 MB |

The real 4.0.0, running since that afternoon, used 0.35% and 192 MB, so differences of about 0.2% are noise. The gain to expect is fewer wake-ups, not a visible drop in processor or memory use. Use of the graphics card and power wasn't measured.

The built sleep mode was compared with the 4.0.0 code on the same day, in a test program: two copies of each at the same time, for 45 seconds. Asleep: 0 refreshes and 0.17 to 0.21% of one core. 4.0.0: 713 refreshes and 0.28 to 0.38%. Memory was the same.

## Steps

### 0. Agree on the plan
- [x] Review the plugin's code, the telemetry protocol and CIG's terms
- [x] Check how the game's window behaves on this PC
- [x] Check that several programs can read telemetry at the same time
- [x] Agree on the first panel, the position and VR
- [ ] Confirm the proposals

### 1. Prove the overlay
With the Pilot panel of version 0.1.0.
- [x] It stays visible on top of the game
- [ ] Clicks, mouse movement and keys all reach the game
- [ ] It never takes the focus, also right after it appears
- [x] No performance drop that the user can see. Not measured

If it fails or costs noticeable performance, we stop here and choose another way of drawing.

### 2. Create the app
- [x] WPF project on .NET 10, plus a test project
- [x] Tray icon and menu
- [x] Only one copy can run at a time
- [x] Log file `%LOCALAPPDATA%\IER-Overlay\overlay.log`, without the passphrase or personal values
- [x] Settings file. It never holds the passphrase

### 3. Connect it to the game
- [x] Copy `TelemetryClient.cs`, `GameLocator.cs` and the `.proto` files, and remove everything that lists or sends actions
- [x] Copy the connection tests that still apply
- [x] Connect to LIVE
- [ ] Confirm that the Loupedeck plugin keeps working at the same time

### 4. Panel content
- [x] Pilot, with tests: values, warning levels, missing data
- [x] Pilot values match the game
- [x] Agree on the situations and what the panel shows in each
- [x] Switch the content with the situation
- [x] Ship and Quantum travel, with tests
- [x] Ship appears in the game once the player controls the ship
- [x] Shields, hydrogen, quantum fuel and boost match the game
- [ ] Hull matches the game, checked with a damaged ship
- [x] Quantum travel, checked during a real jump
- [x] The line of a jump, with tests
- [x] The line of a jump, checked during a real jump
- [x] Location, jurisdiction, armistice zone and CrimeStat, with tests
- [x] Location, jurisdiction and armistice zone, checked in the game
- [ ] CrimeStat above 0, checked in the game
- [x] Combat, with tests
- [x] Combat, checked in the game
- [x] Quadrant shield, with tests
- [x] Quadrant shield, checked in the game: four quadrants, and the back in the right place
- [x] Quadrant shield: left and right in the right place
- [x] Check that contract data arrives
- [ ] Contract, later. Keep its last details: the game sends them only once per change, and our client keeps only the newest frame

### 5. Behaviour on the screen
- [x] Follow the game window, and hide when it isn't active. Hiding is not yet confirmed in the game
- [x] Move the panel with the mouse, and remember where it is
- [x] Opacity and size
- [ ] Monitors with different scaling
- [x] Start with Windows, checked with a real restart
- [x] Sleep mode, with tests
- [x] Sleep mode: moving the panel, previews and example flashes work with the game closed
- [x] Sleep mode: processor and memory use with the game closed, compared with 4.0.0
- [ ] Sleep mode, checked in the game: wakes on start, sleeps after exit, and wakes again after a restart or crash
- [x] Raised icons that never move (4.3.0), with tests
- [x] Raised and moving icons (4.2.0), and the switch in the tray menu, with tests
- [ ] Raised icons, checked in the game, with movement (4.2.0) and without (4.3.0)
- [ ] Performance in the game: 4.2.0 compared with 4.3.0

### 6. Try it in the game
- [ ] On foot, in a ship, during quantum travel, after dying, and in the menus
- [ ] Close and restart the game while the overlay keeps running
- [ ] Processor and memory use during a long session

### 7. Package
- [x] One download that runs without installing .NET
- [x] README with the setup, what each view shows, its limits, how it uses data, and the support contact (https://iercommunity.com)
- [x] CIG's licence, the notices, and the "unofficial" statement
- [x] Test on another PC. Windows will probably warn about an unknown publisher, because the app isn't signed

To make a new version: raise `Version` in `IER-Overlay.csproj` and in the title of `package\README.txt`, run `dotnet test tests`, then `powershell -ExecutionPolicy Bypass -File package.ps1`. The script builds the program, lets it check itself (`IER-Overlay.exe --check`, which shows nothing and doesn't connect to the game), adds the files from `package`, and makes the zip in `release\<version>`. Each version has its own folder, because a running overlay locks its files. The tests also save pictures of the panel, named `panel-*.png`, in `tests\bin\Debug\net10.0-windows`. The pictures for players are made there too, in `examples`. After a change that players can see, look at them and copy them to `package\examples`.

## Risks

| Risk | What we do about it |
|---|---|
| A window on top of the game can add delay or affect variable refresh rate | Measure it in step 1, keep the window small, and redraw only on changes |
| Anti-cheat | No injection, no hooks, no reading of the game's memory. The game's path is looked up with the lowest access right, as in the plugin. We can't promise how the anti-cheat treats any overlay |
| A game update changes the telemetry | Missing values show as "--" instead of failing |
| Streaming or recording the whole screen also shows the overlay | Mention it in the README. The Pilot panel shows no balance or player name |

## Out of scope for now

- Sending game actions
- Drawing inside a VR headset
- Support for exclusive fullscreen
- Showing other players' data. The game doesn't send it, and CIG's terms forbid it

## Findings on this PC (2026-12-19)

- **The game's window suits an overlay.** It covers all of the main monitor (3440 x 1440) without a border, and Windows doesn't report exclusive fullscreen. This was read while LIVE was running. Step 1 still has to prove it.
- The two saved profiles hold different `WindowMode` values (1 and 2), so the setting may change with the profile.
- **Several programs can connect at once.** Three were connected to port 2942 at the same time: the Logi Plugin Service (our plugin), VerseMFD and IER Intelligence.
- There are two monitors, both 3440 x 1440, with the second one above the main one.
- The .NET 10 SDK (10.0.405) and the .NET 10 desktop runtime are installed. Nothing needs to be installed to start.
- The plugin's `TelemetryClient.cs` and `GameLocator.cs` don't use Logitech's SDK, so they can be copied almost unchanged. `DisplayPainter.cs` does use it. The icons in `Icons.cs` are our own and are plain SVG shapes, so they can be reused.
- The `user.cfg` setting that telemetry needs is already in LIVE.

### What the game sends

Based on the plugin's probe of LIVE on 2026-12-18 ([probe-report.txt](../Stardeck-loupdeck/probe-report.txt)).

- **Arrived:** everything in the Ship, Pilot and Location panels.
- **Not seen yet:** quantum destination, time and distance. According to the protocol they're only sent during travel, and the probe wasn't run during a jump.
- **Contract (checked 2026-12-20):** arrives with title, giver, current objective and objectives done. The one we saw had no time limit.
- **No armour value (checked 2026-12-27):** a ship only has one hull value and its shields. The game doesn't say whether armour counts towards the hull value.
- **Switched off:** frame rate, ping and server frame rate. They need `server.game.telemetry.debug.displayinfo = 1` in `user.cfg`.

## Rules we must follow

From `LICENSE` and `TRADEMARKS.md` in `../sc-stardeck-plugin-1.0.1`:

- Keep the app free and non-commercial.
- Don't use the StarDeck name, or CIG names, logos or artwork.
- If shared, mark it unofficial and include the licence and required notices.
- Keep telemetry on this PC, and show only the player's own data.
- Never put the passphrase in these files, the code, the settings or the logs.
