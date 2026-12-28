namespace IerOverlay.Game
{
    using System;
    using System.Linq;

    using Sc.Game.Telemetry.V1;

    // The manufacturer of the vehicle that the player controls. Code is the start of the game's class name, for example DRAK.
    public sealed record ShipMaker(String Code, String Name)
    {
        // Null when the player controls no vehicle, or its class name has no such code.
        public static ShipMaker Read(TelemetryStreamResponse frame)
        {
            if (frame?.Vehicle?.State is not { } ship || ship.ClassName.Split('_') is not { Length: > 1 } parts || !IsCode(parts[0]))
            {
                return null;
            }

            var code = parts[0].ToUpperInvariant();
            return new ShipMaker(code, String.IsNullOrWhiteSpace(ship.Manufacturer) ? code : ship.Manufacturer.Trim());
        }

        private static Boolean IsCode(String text) => text.Length is >= 2 and <= 6 && text.All(Char.IsAsciiLetterOrDigit);
    }
}
