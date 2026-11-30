using System;

namespace AutoHideHost
{
    internal class IdleTimer
    {
        private TimeSpan lastActivity;

        public void RecordActivity(TimeSpan now) => lastActivity = now;

        public TimeSpan Elapsed(TimeSpan now) => now - lastActivity;

        public bool IsIdle(TimeSpan now, int minutes)
            => Elapsed(now) >= TimeSpan.FromMinutes(Math.Clamp(minutes, 1, 120));
    }
}
