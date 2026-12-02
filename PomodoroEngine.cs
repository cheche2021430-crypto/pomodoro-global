using System;

namespace PomodoroGlobal
{
    public enum PomodoroMode
    {
        Focus,
        Break
    }

    public enum PomodoroState
    {
        Idle,
        Running,
        Paused
    }

    public sealed class PhaseCompletedInfo
    {
        public PomodoroMode Finished;
        public PomodoroMode Next;
        public int Minutes;
    }

    public sealed class PomodoroEngine
    {
        public PomodoroMode Mode { get; private set; }
        public PomodoroState State { get; private set; }
        public int FocusMinutes { get; private set; }
        public int BreakMinutes { get; private set; }
        public int TotalSeconds { get; private set; }
        public int RemainingSeconds { get; private set; }
        public Action<PhaseCompletedInfo> PhaseCompleted;

        private DateTime endAt;

        public PomodoroEngine(int focusMinutes, int breakMinutes)
        {
            FocusMinutes = Clamp(focusMinutes, 1, 180);
            BreakMinutes = Clamp(breakMinutes, 1, 60);
            Mode = PomodoroMode.Focus;
            State = PomodoroState.Idle;
            Reset();
        }

        public int DurationSeconds(PomodoroMode mode)
        {
            int minutes = mode == PomodoroMode.Focus ? FocusMinutes : BreakMinutes;
            return minutes * 60;
        }

        public void SetDurations(int focusMinutes, int breakMinutes)
        {
            FocusMinutes = Clamp(focusMinutes, 1, 180);
            BreakMinutes = Clamp(breakMinutes, 1, 60);
            if (State == PomodoroState.Idle)
            {
                TotalSeconds = DurationSeconds(Mode);
                RemainingSeconds = TotalSeconds;
            }
        }

        public void StartPause(DateTime now)
        {
            if (State == PomodoroState.Running)
            {
                RemainingSeconds = SecondsLeft(now);
                State = PomodoroState.Paused;
                return;
            }

            if (State == PomodoroState.Idle)
            {
                TotalSeconds = DurationSeconds(Mode);
                if (RemainingSeconds <= 0 || RemainingSeconds > TotalSeconds)
                {
                    RemainingSeconds = TotalSeconds;
                }
            }
            if (RemainingSeconds <= 0)
            {
                RemainingSeconds = TotalSeconds;
            }

            endAt = now.AddSeconds(RemainingSeconds);
            State = PomodoroState.Running;
        }

        public void Reset()
        {
            State = PomodoroState.Idle;
            TotalSeconds = DurationSeconds(Mode);
            RemainingSeconds = TotalSeconds;
        }

        /// <summary>
        /// Switches the active phase without ever discarding a running countdown.
        /// Selecting the phase that is already active is a no-op, and while the
        /// timer runs no switch happens at all, so a stray click on a tab cannot
        /// reset elapsed time. The caller decides whether to report the refusal.
        /// </summary>
        public bool TrySwitchMode(PomodoroMode mode)
        {
            if (mode == Mode)
            {
                return false;
            }
            if (State == PomodoroState.Running)
            {
                return false;
            }
            Mode = mode;
            Reset();
            return true;
        }

        public bool Update(DateTime now)
        {
            if (State != PomodoroState.Running)
            {
                return false;
            }

            int left = SecondsLeft(now);
            if (left > 0)
            {
                RemainingSeconds = left;
                return false;
            }

            RemainingSeconds = 0;
            Complete();
            return true;
        }

        public double Progress
        {
            get
            {
                if (TotalSeconds <= 0)
                {
                    return 0.0;
                }
                double value = (double)RemainingSeconds / (double)TotalSeconds;
                if (value < 0.0)
                {
                    return 0.0;
                }
                if (value > 1.0)
                {
                    return 1.0;
                }
                return value;
            }
        }

        public string TimeText
        {
            get
            {
                int total = RemainingSeconds;
                if (total < 0)
                {
                    total = 0;
                }
                int minutes = total / 60;
                int seconds = total % 60;
                return minutes.ToString("00") + ":" + seconds.ToString("00");
            }
        }

        private int SecondsLeft(DateTime now)
        {
            double seconds = (endAt - now).TotalSeconds;
            if (seconds <= 0.0)
            {
                return 0;
            }
            return (int)Math.Ceiling(seconds);
        }

        private void Complete()
        {
            PomodoroMode finished = Mode;
            int minutes = finished == PomodoroMode.Focus ? FocusMinutes : BreakMinutes;
            PomodoroMode next = finished == PomodoroMode.Focus ? PomodoroMode.Break : PomodoroMode.Focus;

            Mode = next;
            State = PomodoroState.Idle;
            TotalSeconds = DurationSeconds(next);
            RemainingSeconds = TotalSeconds;

            if (PhaseCompleted != null)
            {
                PhaseCompletedInfo info = new PhaseCompletedInfo();
                info.Finished = finished;
                info.Next = next;
                info.Minutes = minutes;
                PhaseCompleted(info);
            }
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min)
            {
                return min;
            }
            if (value > max)
            {
                return max;
            }
            return value;
        }
    }
}
