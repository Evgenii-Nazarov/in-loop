using System.Collections.Generic;
using System.Linq;

namespace LoopedIn.Data
{
    /// <summary>
    /// Static library containing all hardcoded activities for MVP.
    /// No CSV parsing - all activities defined here as static readonly instances.
    /// </summary>
    public static class ActivityLibrary
    {
        /// <summary>
        /// Returns the Activity whose name matches, or null if not found.
        /// Used by InteractableObject to look up its own activity by name.
        /// </summary>
        public static Activity GetByName(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            return name switch
            {
                "Water" => Water,
                "Coffee" => Coffee,
                "Half Grilled Cheese" => HalfSandwich,
                "Work on Laptop" => WorkOnLaptop,
                "Watch TV" => WatchTV,
                "Sleep on Sofa" => SleepOnSofa,
                "Go to Bed" => GoToBed,
                _ => null
            };
        }

        /// <summary>
        /// Returns the Activity matching the ActivityType enum value.
        /// Used by InteractableObject Inspector dropdown.
        /// </summary>
        public static Activity GetByType(ActivityType type)
        {
            return type switch
            {
                ActivityType.Water => Water,
                ActivityType.Coffee => Coffee,
                ActivityType.HalfGrilledCheese => HalfSandwich,
                ActivityType.WorkOnLaptop => WorkOnLaptop,
                ActivityType.WatchTV => WatchTV,
                ActivityType.SleepOnSofa => SleepOnSofa,
                ActivityType.GoToBed => GoToBed,
                _ => null
            };
        }

        /// <summary>
        /// Returns all activities in the game.
        /// Used by Activity Guide UI and time-based availability filtering.
        /// </summary>
        public static List<Activity> GetAll()
        {
            return new List<Activity>
            {
                Water,
                Coffee,
                HalfSandwich,
                WorkOnLaptop,
                WatchTV,
                SleepOnSofa,
                GoToBed
            };
        }

        /// <summary>
        /// Returns activities filtered by category.
        /// </summary>
        public static List<Activity> GetByCategory(string category)
        {
            return GetAll().Where(a => a.category == category).ToList();
        }

        /// <summary>
        /// Returns activities available on a specific day, filtered by unlockDay and removedDay.
        /// Use this for FreeForm day configs instead of manually curating arrays.
        /// </summary>
        public static Activity[] GetActivitiesForDay(int dayNumber)
        {
            return GetAll()
                .Where(a => a.unlockDay <= dayNumber)
                .Where(a => a.removedDay == 0 || a.removedDay > dayNumber)
                .ToArray();
        }

        // DRINK ACTIVITIES

        public static readonly Activity Water = new Activity(
            activityID: 7,
            name: "Water",
            category: "Drink",
            cost: 0f,
            income: 0f,
            sanityDelta: 1,
            timeMinutes: 2,
            unlockDay: 1,
            removedDay: 5,          // Removed Day 5 (horror creep: tap stops working)
            minBalanceGate: 0f,
            isOptional: false
        );

        public static readonly Activity Coffee = new Activity(
            activityID: 9,
            name: "Coffee",
            category: "Drink",
            cost: 3.5f,
            income: 0f,
            sanityDelta: 6,
            timeMinutes: 3,
            unlockDay: 4,           // Unlocks Day 4 (replaces Water)
            removedDay: 0,
            minBalanceGate: 0f,
            isOptional: false
        );

        // EAT ACTIVITIES

        public static readonly Activity HalfSandwich = new Activity(
            activityID: 1,
            name: "Half Grilled Cheese",
            category: "Eat",
            cost: 2.5f,
            income: 0f,
            sanityDelta: 5,
            timeMinutes: 5,
            unlockDay: 1,
            removedDay: 0,
            minBalanceGate: 0f,
            isOptional: false
        );

        // MONEY ACTIVITIES

        public static readonly Activity WorkOnLaptop = new Activity(
            activityID: 15,
            name: "Work on Laptop",
            category: "Money",
            cost: 0f,
            income: 100f,
            sanityDelta: -12,
            timeMinutes: 90,
            unlockDay: 1,
            removedDay: 0,
            minBalanceGate: 0f,
            isOptional: false
        );

        // RELAX ACTIVITIES

        public static readonly Activity WatchTV = new Activity(
            activityID: 11,
            name: "Watch TV",
            category: "Relax",
            cost: 0.5f,
            income: 0f,
            sanityDelta: 15,
            timeMinutes: 20,
            unlockDay: 1,
            removedDay: 0,
            minBalanceGate: 0f,
            isOptional: false
        );

        public static readonly Activity SleepOnSofa = new Activity(
            activityID: 10,
            name: "Sleep on Sofa",
            category: "Relax",
            cost: 0f,
            income: 0f,
            sanityDelta: 10,
            timeMinutes: 30,
            unlockDay: 6,           // Unlocks Day 6
            removedDay: 0,
            minBalanceGate: 0f,
            isOptional: false
        );

        // SLEEP ACTIVITY

        public static readonly Activity GoToBed = new Activity(
            activityID: 0,
            name: "Go to Bed",
            category: "Sleep",
            cost: 0f,
            income: 0f,
            sanityDelta: 30,
            timeMinutes: 0,         // Instant — advances day
            unlockDay: 1,
            removedDay: 0,
            minBalanceGate: 0f,
            isOptional: false
        );
    }
}
