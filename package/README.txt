IER OVERLAY 4.3.0
=================

A free overlay for Star Citizen. It shows live stats on top of your game, and
changes by itself with what you're doing: on foot, flying, fighting or in
quantum travel. The edges of the screen light up when your ship is hit, when
your own health is low, and when you're about to land with the landing gear up.
The overlay only shows information. It never controls the game.

The examples folder has pictures of the overlay, so you can see it before you
run it. The overlay drew them itself, with example values.

Made by Iron Eagle Republic. This project is unofficial and independent. It is
neither endorsed nor supported by Roberts Space Industries or Cloud Imperium
Games.


WHAT'S NEW

   4.3.0
   - New icons with depth

   4.1.0
   - The overlay sleeps while the game is closed, and wakes by itself when you
     start the game. The eagle icon stays in the tray

   4.0.0
   - In quantum travel, a small ship flies along a line that fills up until you
     arrive
   - Before a jump, two bars show the quantum drive getting ready
   - After landing, a small reminder to repair, refuel and rearm
   - A warning when one of your ship's systems has a problem, or when you fly
     with the doors open
   - The edges of the screen pulse red when you're about to land with the
     landing gear up
   - On foot, a dial shows whether you can breathe the air around you
   - Choose what the panel shows, in the tray menu under Show on panel
   - Streamer mode hides your location
   - The tray menu is shorter: look under Position and look, and Flashes

   3.0.0
   - The edges of the screen pulse yellow while your own health is low. You
     choose the level in the tray menu

   2.0.0
   - The panel follows the game without delay. In 1.0.0 it could be seconds late
     while the game kept the graphics card busy
   - A shield with four sides shows the strength of each side
   - The edges of the screen light up when your ship is hit
   - The tray icon shows the version


WHAT YOU NEED

   - Windows 10 or 11, 64-bit
   - A Star Citizen version with the game telemetry service (tested with LIVE
     5.0.205.51942)
   - The game in borderless or windowed mode. In exclusive fullscreen, the
     overlay may stay hidden behind the game

   You don't have to install anything else.


1. TURN ON TELEMETRY IN THE GAME

   You only do this once. If you already use IER Flight Deck on your Loupedeck
   or Stream Controller, it's done: go to step 2.

   1. Close Star Citizen.
   2. Open your game's LIVE folder. It's usually:

      C:\Program Files\Roberts Space Industries\StarCitizen\LIVE

   3. Open the file user.cfg with Notepad. If it isn't there, create it. Make
      sure it's called user.cfg and not user.cfg.txt.
   4. Add this line and save:

      server.game.telemetry.enabled = 1

   For PTU, do the same in the PTU folder.


2. START THE OVERLAY

   1. Extract the whole zip to a folder where it can stay, for example
      Documents\IER Overlay. Don't run it from inside the zip.
   2. Double-click IER-Overlay.exe. The first start can take a few seconds.
   3. Windows may warn that the publisher is unknown, because the program isn't
      signed. Only continue if you got the file from Iron Eagle Republic: click
      More info, then Run anyway.
   4. Look for the eagle icon in the tray, next to the clock. It may be behind
      the small arrow.
   5. Start Star Citizen and load into the game. The panel appears at the top
      of the screen, left of the middle.


WHAT IT SHOWS, AND WHEN

   The panel picks the first of these that fits:

   QUANTUM TRAVEL - while you're travelling
      Destination, time to arrival, distance left, quantum fuel.
      Below them, a small ship flies along a line from start to destination,
      with the percentage of the travel time that has passed. If you start the
      overlay during a jump, the line starts at that moment.

   COMBAT - in control of a ship in SCM mode
      Shields, hull, weapons ready, decoys left, noise left, boost.
      Hydrogen and quantum fuel appear when they drop below 20%.

   SHIP - in control of a ship in NAV or another mode, or of a ground vehicle
      Hull, hydrogen fuel, quantum fuel, boost.
      Shields too, except in NAV mode, where they are off.

   PILOT - on foot, in EVA, or in a seat that controls nothing
      Health, oxygen, food, hydration, body temperature, and whether the air
      around you is safe to breathe without a helmet. The game doesn't say
      whether your helmet is on, so keep it on while the air is UNSAFE.

   Anything your ship doesn't have is left out.

   If your ship's shield has four sides, its icon is a circle in four parts:
   front at the top, back at the bottom, and left and right at the sides. Each
   part fills from the middle with the strength of that side. The percentage
   next to it is for the whole shield.

   BEFORE A JUMP, while the quantum drive gets ready
      SPOOL and CALIBRATION, each with a bar and a percentage, and READY when
      both are full. Calibration starts when you point the ship at your
      destination. A drive that has spooled up but isn't calibrating isn't
      shown. READY doesn't check your fuel or whether something is in the way.

   SYSTEM WARNING, while you're in control of a ship or ground vehicle
      Names the systems that have a problem, according to the ship's own
      warning lights: POWER, ENGINES, COOLING, QT DRIVE, RADAR or SHIELD SYSTEM.
      Amber is a minor problem, red a major one. A warning appears after about 2
      seconds. A system that is switched off isn't shown.
      DOORS OPEN shows in flight only. The game doesn't say which door it is.
      The game doesn't send the health of each component, and doesn't report
      all damage. No warning doesn't mean that nothing is damaged.

   AFTER LANDING, while you're in control of a ship (not a ground vehicle)
      A small reminder of what your ship could use:
      - REPAIR, with the hull that's left, when it's below 100%
      - REFUEL, with the lower of your two fuel levels, when it's below 90%
      - REARM, always on a ship with weapons or countermeasures, because the
        game doesn't say how much ammunition is left. It's red when the decoys
        or the noise are gone
      The game doesn't say whether the place where you landed offers these
      services, so the reminder also shows where it doesn't.

   IN EVERY VIEW, on the line at the bottom
      - Your location
      - The jurisdiction you're in
      - ARMISTICE, while you're inside an armistice zone
      - Your CrimeStat

   IN THE QUANTUM TRAVEL, COMBAT AND SHIP VIEWS
      Health, oxygen, food or hydration also appear when they drop below 20%,
      and body temperature when it's too low or too high.

   The panel hides in the main menu, on loading screens, and while another
   program is the active window.


COLOURS AND WARNINGS

   The panel takes on a colour for your ship's manufacturer. On foot it's blue.
   A value that needs attention gets an amber or red background:

                                    Amber               Red
      Health, oxygen, hull          below 50%           below 25%
      Food, hydration               below 25%           below 10%
      Hydrogen, quantum fuel        below 20%           below 10%
      Body temperature              35.5 C or lower,    35 C or lower,
                                    38 C or higher      39 C or higher
      Air                           -                   unsafe
      Shields                       a side below 25%    all sides down
      One side of the shield        below 25%           down
      Boost                         -                   critical
      Weapons                       one can't fire      -
      Decoys, noise                 -                   none left
      CrimeStat                     1 or 2              3 or higher

   A grey panel marked STALE means that the game has sent nothing new for 5
   seconds.


FLASHES AT THE EDGES OF THE SCREEN

   WHEN YOUR SHIP IS HIT

   While your ship is being hit, the edges of the screen light up in soft
   pulses. The edge shows which side of the shield is hit: top for the front,
   bottom for the back, left and right for the sides. If your shield has only
   one side, all edges light up.

   The colour shows how much of that side is left:

      Blue       50% or more
      Purple     below 50%
      Yellow     below 25%

   Red on all edges means that the hull is damaged. The game doesn't say
   where.

   A side of the shield that is already down can't light up again.

   WHEN YOUR HEALTH IS LOW

   When you're not in control of a ship or ground vehicle, all edges pulse
   yellow every two seconds while your health is below 30%. They stop when
   you've healed. You can choose another level in the tray menu, under Flashes.

   WHEN YOUR LANDING GEAR IS UP

   All edges give a double red pulse every two seconds while your ship is less
   than 30 m above the ground, slower than 50 m/s and not climbing, with the
   landing gear up. They stop as soon as the gear starts to come down. After you
   raise the gear, they wait 5 seconds, so that a takeoff doesn't flash.

   IF YOU ARE SENSITIVE TO FLASHING LIGHT

   There are never more than two pulses a second. To turn the flashes off,
   open Flashes in the tray menu, untick Damage flashes and Landing gear
   flashes, and set Low health flashes to Off.


SETTINGS

   Right-click the eagle icon in the tray. The top line shows the version and
   the connection to the game.

      Show overlay         Hide or show the panel and the flashes
      Streamer mode        Hide your location, the jurisdiction and your quantum
                           destination on the panel. The game itself still
                           shows them
      Show on panel        Tick what you want to see: every dial, row and part
                           of the bottom line. What you hide stays hidden, also
                           when it's low. The menu stays open while you tick.
                           Show everything brings it all back
      Position and look
         Move panel        Drag the panel with the mouse, then right-click the
                           panel when you're done
         Reset position    Put the panel back where it started
         Opacity           How see-through the panel is
         Size              75% to 150%
         Colours           Turn ship colours on or off, or choose your own
                           colour for a manufacturer. Sit in one of its ships
                           first
      Flashes
         Damage flashes    Light the edges of the screen when your ship is hit.
                           Turning them on shows every colour once
         Low health        Off, or the level where they start: 10% to 50%
         flashes
         Landing gear      Warn when you're about to land with the gear up.
         flashes           Turning them on shows an example
      Start with Windows   Start the overlay when you sign in
      Reconnect            Try to connect to the game again now
      Exit                 Close the overlay

   After a change, the panel shows for a few seconds so you can see the result.
   Your settings are remembered.


IF IT DOESN'T WORK

   Right-click the eagle icon. After the version, the top line shows the
   connection:

   Game not running
      Start Star Citizen. If it's already running, wait a few seconds.

   Connecting to the game (and it stays that way)
      Telemetry is probably off. Check step 1, then restart the game.

   No telemetry passphrase in the game
      In the game, look under Options > Comms, FOIP, VR & Head Tracking for the
      telemetry passphrase. The overlay reads it by itself, so you don't have
      to type it anywhere.

   The game refused the passphrase
      Restart the game, then choose Reconnect.

   Live, but there's no panel
      Make sure that Show overlay is ticked, that you're past the main menu,
      that the game is the active window, and that it runs in borderless or
      windowed mode. Then try Show everything under Show on panel, and Reset
      position under Position and look.


GOOD TO KNOW

   - You can leave the overlay running all day. While the game is closed it
     sleeps: it only looks for the game every 3 seconds. The tray menu keeps
     working.
   - The overlay ignores your mouse and keyboard, except while you move it.
   - It isn't made for VR: it shows on your monitor, not in the headset. Turn
     off Show overlay when you play in VR.
   - It's an ordinary window on top of the game. It doesn't change the game's
     files or memory.
   - The colours per manufacturer are our own choice. The game doesn't send its
     HUD colours.
   - The game sends nothing about mining or salvaging, so there are no views
     for them.
   - If you record or stream your whole screen, the overlay is visible too.
     That includes your location. Streamer mode hides it on the overlay.
   - A game update can change or remove the data that the overlay needs.


TO UPDATE

   Choose Exit in the tray menu, then replace the files with the new ones. Your
   settings are kept. If you use Start with Windows, start the new version once.


TO REMOVE

   1. Untick Start with Windows, then choose Exit.
   2. Delete the folder that you extracted.
   3. To remove everything else it saved, delete these folders. They hold your
      settings, the log, and Windows parts that the program unpacks:

      %APPDATA%\IER-Overlay
      %LOCALAPPDATA%\IER-Overlay
      %TEMP%\.net\IER-Overlay

   4. You can also remove the line from user.cfg, unless another program, such
      as IER Flight Deck, needs it.


YOUR DATA

   - The overlay talks only to the game on your own PC. It sends nothing to the
     internet.
   - It reads the telemetry passphrase from your game profile each time it
     connects. It never saves or logs it. Never share your passphrase.
   - It saves your settings, and a short log of connection changes that starts
     again on each launch. Neither contains your stats or your location.


SUPPORT AND PRIVACY

   Contact Iron Eagle Republic through https://iercommunity.com
   Please don't contact RSI or Cloud Imperium Games about this overlay.


LICENCE

   Free, for non-commercial use. See the licences folder.
