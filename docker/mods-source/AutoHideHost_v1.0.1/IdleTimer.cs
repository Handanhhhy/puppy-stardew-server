using System;

namespace AutoHideHost
{
    internal class IdleTimer
    {
        private TimeSpan lastActivity;
        private TimeSpan lastClockChange;
        private int lastGameTime;
        private int lastInputTime;

        private static int Minutes(int time) => time / 100 * 60 + time % 100;

        public void ObserveClock(TimeSpan now, int gameTime)
        {
            if (lastGameTime != gameTime)
            {
                lastClockChange = now;
                lastGameTime = gameTime;
            }
        }

        public void RecordActivity(TimeSpan now, int gameTime)
        {
            ObserveClock(now, gameTime);
            lastActivity = now;
            lastInputTime = gameTime;
        }

        public TimeSpan Elapsed(TimeSpan now) => now - lastActivity;
        public int GameMinutesIdle(int gameTime) => Math.Max(0, Minutes(gameTime) - Minutes(lastInputTime));
        public bool IsIdle(int gameTime, int threshold) => GameMinutesIdle(gameTime) >= Math.Clamp(threshold, 10, 240);

        public bool ShouldSleep(TimeSpan now, int gameTime, int threshold, int friends, int ready, bool onlyWhenIdle)
        {
            if (friends != ready || gameTime >= 2600)
                return false;
            var quiet = Elapsed(now);
            if (friends == 0)
                return onlyWhenIdle && gameTime >= 2530 && quiet >= TimeSpan.FromSeconds(7);
            if (!onlyWhenIdle)
                return true;
            if (quiet < TimeSpan.FromSeconds(7))
                return false;
            return IsIdle(gameTime, threshold)
                || (gameTime >= 2400 && GameMinutesIdle(gameTime) >= 10)
                || (quiet >= TimeSpan.FromSeconds(30) && now - lastClockChange >= TimeSpan.FromSeconds(30));
        }
    }
}
