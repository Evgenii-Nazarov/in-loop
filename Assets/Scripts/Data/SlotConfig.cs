using System;

namespace LoopedIn.Data
{
    /// <summary>
    /// Configuration for a single slot within a day.
    /// Defines which activities are available for this slot.
    /// </summary>
    [Serializable]
    public class SlotConfig
    {
        public SlotType slotType;
        public Activity[] availableActivities;

        public SlotConfig(SlotType slotType, Activity[] availableActivities)
        {
            this.slotType = slotType;
            this.availableActivities = availableActivities;
        }
    }
}
