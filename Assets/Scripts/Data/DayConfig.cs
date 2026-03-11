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
        public SlotConfig[] slots;          // Always 5 slots per day (4 tasks + Sleep)

        public DayConfig(int dayNumber, SlotConfig[] slots)
        {
            this.dayNumber = dayNumber;
            this.slots = slots;
        }
    }
}
