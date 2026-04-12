namespace LoopedIn.Data
{
    public enum ActivityStatus
    {
        Available,
        LastDay,       // Available today but removed tomorrow
        LockedDay,     // Not unlocked yet
        LockedBalance, // Insufficient balance
        LockedTime,    // Insufficient time remaining (FreeForm only)
        Removed        // No longer available
    }

    /// <summary>
    /// Shared availability logic used by ActivityCard, InteractableObject, and any future systems.
    /// </summary>
    public static class ActivityStatusHelper
    {
        public static ActivityStatus GetStatus(Activity activity)
        {
            var gm = Core.GameManager.Instance;
            if (gm == null || activity == null) return ActivityStatus.Available;

            int day = gm.CurrentDay;

            if (activity.removedDay > 0 && day >= activity.removedDay)
                return ActivityStatus.Removed;

            if (activity.unlockDay > day)
                return ActivityStatus.LockedDay;

            if (activity.minBalanceGate > 0 && gm.CurrentBalance < activity.minBalanceGate)
                return ActivityStatus.LockedBalance;

            if (gm.IsFreeModeDay && activity.timeMinutes > 0 && gm.TimeRemainingMinutes < activity.timeMinutes)
                return ActivityStatus.LockedTime;

            if (activity.removedDay > 0 && activity.removedDay == day + 1)
                return ActivityStatus.LastDay;

            return ActivityStatus.Available;
        }
    }
}
