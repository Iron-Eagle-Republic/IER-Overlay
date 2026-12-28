namespace IerOverlay.Game
{
    using System;
    using System.Collections.Generic;

    // Turns hits into soft pulses of light. One pulse at a time for the whole screen, so that there are never more than two a second:
    // faster flashing can be dangerous for people with photosensitive epilepsy.
    public sealed class FlashPulse
    {
        public static readonly TimeSpan Length = TimeSpan.FromMilliseconds(500);
        private static readonly TimeSpan Rise = TimeSpan.FromMilliseconds(80);

        // Shown one after the other.
        private readonly Queue<Hit> _example = new();

        private Hit _shown;
        private Hit _next;
        private TimeSpan? _start;

        // Shown at once, or in the next pulse while one is running.
        public void Add(Hit hit) => this._next += hit;

        // Shows one pulse for each.
        public void Play(params Hit[] example)
        {
            foreach (var hit in example)
            {
                this._example.Enqueue(hit);
            }
        }

        // What to show now, and how bright: from 0 to 1.
        public (Hit Hit, Double Strength) At(TimeSpan now)
        {
            if (now - this._start >= Length)
            {
                this._start = null;
            }

            if (this._start == null && this._example.TryDequeue(out var example))
            {
                (this._shown, this._start) = (example, now);
            }

            if (this._start == null && !this._next.IsNone)
            {
                (this._shown, this._next, this._start) = (this._next, default, now);
            }

            if (this._start is not { } start)
            {
                return default;
            }

            var time = now - start;
            return (this._shown, time < Rise ? 0.4 + (0.6 * (time / Rise)) : 0.5 + (0.5 * Math.Cos(Math.PI * ((time - Rise) / (Length - Rise)))));
        }

        public void Clear()
        {
            this._example.Clear();
            (this._next, this._start) = (default, null);
        }
    }
}
