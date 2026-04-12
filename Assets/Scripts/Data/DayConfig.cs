using System;

namespace LoopedIn.Data
{
    /// <summary>
    /// Configuration for a complete day.
    /// Defines the day number and the 4 slots (in order) for that day.
    /// MVP: 7 hardcoded instances in DayLibrary.cs.
    /// </summary>
    [Serializable]
    public class DayConfig
    {
        public int dayNumber;
        public DayMode dayMode;

        // Tutorial mode (Day 1): fixed ordered slots
        public SlotConfig[] slots;

        // FreeForm mode (Day 2+): time budget + available activity pool
        public float timeBudgetMinutes;
        public Activity[] availableActivities;

        // Constructor for Tutorial days (Day 1)
        public DayConfig(int dayNumber, SlotConfig[] slots)
        {
            this.dayNumber = dayNumber;
            this.dayMode = DayMode.Tutorial;
            this.slots = slots;
            this.timeBudgetMinutes = 0f;
            this.availableActivities = null;
        }

        // Constructor for FreeForm days (Day 2+)
        public DayConfig(int dayNumber, float timeBudgetMinutes, Activity[] availableActivities)
        {
            this.dayNumber = dayNumber;
            this.dayMode = DayMode.FreeForm;
            this.slots = null;
            this.timeBudgetMinutes = timeBudgetMinutes;
            this.availableActivities = availableActivities;
        }
    }
}
