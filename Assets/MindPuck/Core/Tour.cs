using System;

namespace MindPuck.Core
{
    /// <summary>The self-playing tour: which scheme each level is played in.</summary>
    public static class Tour
    {
        /// <summary>The order the tour plays the schemes in. Magnetic first, as in the web version.</summary>
        public static readonly GazeMode[] Modes = { GazeMode.Attract, GazeMode.Steer, GazeMode.Repel };

        /// <summary>
        /// The scheme for the level this many levels into the tour: levelsPerMode levels each, then the next
        /// scheme, round and round. TOUR_LEVELS_PER_MODE in the web version (src/main.ts).
        /// </summary>
        public static GazeMode ModeFor(int levelsIn, int levelsPerMode)
        {
            if (levelsIn < 0) levelsIn = 0;
            if (levelsPerMode < 1) levelsPerMode = 1;
            return Modes[(levelsIn / levelsPerMode) % Modes.Length];
        }
    }

    /// <summary>
    /// Notices a tour that has stopped getting anywhere: the puck has not moved MinMove from where it last
    /// was for Limit seconds of real time. Whatever the cause (a scheme the bot cannot drive, a level that
    /// never loads), the tour then moves on instead of sitting still.
    /// </summary>
    public sealed class StallWatchdog
    {
        public double Limit;
        public double MinMove;
        private Vec anchor;
        private bool anchored;
        private double idle;

        public StallWatchdog(double limit, double minMove)
        {
            Limit = limit;
            MinMove = minMove;
        }

        /// <summary>Seconds since the puck last moved.</summary>
        public double Idle
        {
            get { return idle; }
        }

        public void Reset()
        {
            anchored = false;
            idle = 0;
        }

        /// <summary>
        /// Count elapsed seconds. puck is where the puck is now, or null when there is none to watch (a level
        /// loading). True once nothing has moved for Limit seconds; Reset before watching again.
        /// </summary>
        public bool Update(Vec? puck, double elapsed)
        {
            if (puck.HasValue)
            {
                Vec p = puck.Value;
                if (!anchored || Geometry.Hypot(p.X - anchor.X, p.Y - anchor.Y) >= MinMove)
                {
                    anchor = p;
                    anchored = true;
                    idle = 0;
                    return false;
                }
            }
            idle += Math.Max(0, elapsed);
            return Limit > 0 && idle >= Limit;
        }
    }
}
