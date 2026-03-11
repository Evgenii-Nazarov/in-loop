using System;
using UnityEngine;

namespace LoopedIn.Data
{
    /// <summary>
    /// Represents a single activity the player can perform (e.g., Water, Work on Laptop, Watch TV).
    /// Hardcoded instances defined in ActivityLibrary.cs.
    /// </summary>
    [Serializable]
    public class Activity
    {
        [Header("Identity")]
        public string name;                 // Display name: "Water", "Work on Laptop"

        [Header("Economic")]
        public float cost;                  // Upfront cost to perform activity (0 = free)
        public float income;                // Money earned (0 for most, 100 for Work on Laptop)

        [Header("Effects")]
        public int sanityDelta;             // Sanity change: positive = restore, negative = drain
        public int timeMinutes;             // In-game time (compressed in gameplay)

        public Activity(string name, float cost, float income, int sanityDelta, int timeMinutes)
        {
            this.name = name;
            this.cost = cost;
            this.income = income;
            this.sanityDelta = sanityDelta;
            this.timeMinutes = timeMinutes;
        }
    }
}
