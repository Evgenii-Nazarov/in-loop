namespace LoopedIn.Data
{
    /// <summary>
    /// Static library containing all 7 hardcoded day configurations for MVP Week 1.
    /// Each day defines its slot order and available activities.
    /// </summary>
    public static class DayLibrary
    {
        public static DayConfig GetDay(int dayNumber)
        {
            return dayNumber switch
            {
                1 => Day1,
                2 => Day2,
                3 => Day3,
                4 => Day4,
                5 => Day5,
                6 => Day6,
                7 => Day7,
                _ => Day1 // Fallback to Day 1 if invalid day
            };
        }

        // DAY 1: Tutorial - One option per slot
        // Order: Drink → Money → Eat → Free Time → Sleep
        private static DayConfig Day1 => new DayConfig(
            dayNumber: 1,
            slots: new SlotConfig[]
            {
                new SlotConfig(SlotType.Drink, new[] { ActivityLibrary.Water }),
                new SlotConfig(SlotType.Money, new[] { ActivityLibrary.WorkOnLaptop }),
                new SlotConfig(SlotType.Eat, new[] { ActivityLibrary.HalfSandwich }),
                new SlotConfig(SlotType.FreeTime, new[] { ActivityLibrary.WatchTV }),
                new SlotConfig(SlotType.Sleep, new[] { ActivityLibrary.GoToBed })
            }
        );

        // DAY 2: FreeForm - player chooses from available activities
        private static DayConfig Day2 => new DayConfig(
            dayNumber: 2,
            timeBudgetMinutes: 360f,
            availableActivities: ActivityLibrary.GetActivitiesForDay(2)
        );

        // DAY 3: FreeForm - last day with free water
        private static DayConfig Day3 => new DayConfig(
            dayNumber: 3,
            timeBudgetMinutes: 360f,
            availableActivities: ActivityLibrary.GetActivitiesForDay(3)
        );

        // DAY 4: FreeForm - water removed, coffee unlocks
        private static DayConfig Day4 => new DayConfig(
            dayNumber: 4,
            timeBudgetMinutes: 360f,
            availableActivities: ActivityLibrary.GetActivitiesForDay(4)
        );

        // DAY 5: FreeForm - first horror event (light flicker)
        private static DayConfig Day5 => new DayConfig(
            dayNumber: 5,
            timeBudgetMinutes: 360f,
            availableActivities: ActivityLibrary.GetActivitiesForDay(5)
        );

        // DAY 6: FreeForm - second horror event (shadow figure), sofa unlocks
        private static DayConfig Day6 => new DayConfig(
            dayNumber: 6,
            timeBudgetMinutes: 360f,
            availableActivities: ActivityLibrary.GetActivitiesForDay(6)
        );

        // DAY 7: FreeForm - final day
        private static DayConfig Day7 => new DayConfig(
            dayNumber: 7,
            timeBudgetMinutes: 360f,
            availableActivities: ActivityLibrary.GetActivitiesForDay(7)
        );
    }
}
