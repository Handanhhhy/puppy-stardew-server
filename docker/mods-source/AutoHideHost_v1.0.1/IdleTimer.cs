using System;

namespace AutoHideHost
{
    internal class IdleTimer
    {
        private TimeSpan lastActivity;

        public void RecordActivity(TimeSpan now) => lastActivity = now;

        public bool IsIdle(TimeSpan now, int minutes)
            => now - lastActivity >= TimeSpan.FromMinutes(Math.Clamp(minutes, 1, 120));
    }
}
