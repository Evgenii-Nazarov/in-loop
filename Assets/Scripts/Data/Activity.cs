using System;
using UnityEngine;

namespace LoopedIn.Data
{
    /// <summary>
    /// Represents a single activity the player can perform (e.g., Water, Work on Laptop, Watch TV).
    /// Hardcoded instances defined in ActivityLibrary.cs.
    /// Extended to support Activity Guide UI and Time-Based gameplay.
    /// </summary>
    [Serializable]
    public class Activity
    {
        [Header("Identity")]
        public int activityID;              // Unique ID (1-20)
        public string name;                 // Display name: "Water", "Work on Laptop"
        public string category;             // "Eat", "Drink", "Money", "Relax", "Sleep"

        [Header("Economic")]
        public float cost;                  // Upfront cost to perform activity (0 = free)
        public float income;                // Money earned (0 for most, 100 for Work on Laptop)

        [Header("Effects")]
        public int sanityDelta;             // Sanity change: positive = restore, negative = drain
        public int timeMinutes;             // In-game time consumed (critical for time-based system)

        [Header("Availability Gates")]
        public int unlockDay;               // Day this becomes available (1-120)
        public int removedDay;              // Day this gets removed (0 = never removed)
        public float minBalanceGate;        // Hidden until balance >= this (0 = no gate)
        public bool isOptional;             // Can be skipped (true) or required (false)

        // Backward-compatible constructor — existing code still works
        public Activity(string name, float cost, float income, int sanityDelta, int timeMinutes)
        {
            this.activityID = 0;
            this.name = name;
            this.category = "Unknown";
            this.cost = cost;
            this.income = income;
            this.sanityDelta = sanityDelta;
            this.timeMinutes = timeMinutes;
            this.unlockDay = 1;
            this.removedDay = 0;
            this.minBalanceGate = 0f;
            this.isOptional = false;
        }

        // Full constructor — use this for all activity definitions going forward
        public Activity(int activityID, string name, string category, float cost, float income,
                       int sanityDelta, int timeMinutes, int unlockDay, int removedDay,
                       float minBalanceGate, bool isOptional)
        {
            this.activityID = activityID;
            this.name = name;
            this.category = category;
            this.cost = cost;
            this.income = income;
            this.sanityDelta = sanityDelta;
            this.timeMinutes = timeMinutes;
            this.unlockDay = unlockDay;
            this.removedDay = removedDay;
            this.minBalanceGate = minBalanceGate;
            this.isOptional = isOptional;
        }
    }
}
