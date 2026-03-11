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

        // DAY 2: Slot order changes
        // Order: Eat → Money → Drink → Free Time → Sleep
        private static DayConfig Day2 => new DayConfig(
            dayNumber: 2,
            slots: new SlotConfig[]
            {
                new SlotConfig(SlotType.Eat, new[] { ActivityLibrary.HalfSandwich }),
                new SlotConfig(SlotType.Money, new[] { ActivityLibrary.WorkOnLaptop }),
                new SlotConfig(SlotType.Drink, new[] { ActivityLibrary.Water }),
                new SlotConfig(SlotType.FreeTime, new[] { ActivityLibrary.WatchTV }),
                new SlotConfig(SlotType.Sleep, new[] { ActivityLibrary.GoToBed })
            }
        );

        // DAY 3: Last day with free water
        // Order: Drink → Eat → Money → Free Time → Sleep
        private static DayConfig Day3 => new DayConfig(
            dayNumber: 3,
            slots: new SlotConfig[]
            {
                new SlotConfig(SlotType.Drink, new[] { ActivityLibrary.Water }),
                new SlotConfig(SlotType.Eat, new[] { ActivityLibrary.HalfSandwich }),
                new SlotConfig(SlotType.Money, new[] { ActivityLibrary.WorkOnLaptop }),
                new SlotConfig(SlotType.FreeTime, new[] { ActivityLibrary.WatchTV }),
                new SlotConfig(SlotType.Sleep, new[] { ActivityLibrary.GoToBed })
            }
        );

        // DAY 4: Horror creep - Water removed, Coffee only
        // Order: Money → Drink → Eat → Free Time → Sleep
        private static DayConfig Day4 => new DayConfig(
            dayNumber: 4,
            slots: new SlotConfig[]
            {
                new SlotConfig(SlotType.Money, new[] { ActivityLibrary.WorkOnLaptop }),
                new SlotConfig(SlotType.Drink, new[] { ActivityLibrary.Coffee }), // Water gone!
                new SlotConfig(SlotType.Eat, new[] { ActivityLibrary.HalfSandwich }),
                new SlotConfig(SlotType.FreeTime, new[] { ActivityLibrary.WatchTV }),
                new SlotConfig(SlotType.Sleep, new[] { ActivityLibrary.GoToBed })
            }
        );

        // DAY 5: First horror event (light flicker)
        // Order: Eat → Money → Drink → Free Time → Sleep
        private static DayConfig Day5 => new DayConfig(
            dayNumber: 5,
            slots: new SlotConfig[]
            {
                new SlotConfig(SlotType.Eat, new[] { ActivityLibrary.HalfSandwich }),
                new SlotConfig(SlotType.Money, new[] { ActivityLibrary.WorkOnLaptop }),
                new SlotConfig(SlotType.Drink, new[] { ActivityLibrary.Coffee }),
                new SlotConfig(SlotType.FreeTime, new[] { ActivityLibrary.WatchTV }),
                new SlotConfig(SlotType.Sleep, new[] { ActivityLibrary.GoToBed })
            }
        );

        // DAY 6: Second horror event (shadow figure)
        // Order: Drink → Money → Eat → Free Time → Sleep
        private static DayConfig Day6 => new DayConfig(
            dayNumber: 6,
            slots: new SlotConfig[]
            {
                new SlotConfig(SlotType.Drink, new[] { ActivityLibrary.Coffee }),
                new SlotConfig(SlotType.Money, new[] { ActivityLibrary.WorkOnLaptop }),
                new SlotConfig(SlotType.Eat, new[] { ActivityLibrary.HalfSandwich }),
                new SlotConfig(SlotType.FreeTime, new[] { ActivityLibrary.WatchTV }),
                new SlotConfig(SlotType.Sleep, new[] { ActivityLibrary.GoToBed })
            }
        );

        // DAY 7: Final day - TV removed, Sofa as alternative
        // Order: Money → Eat → Drink → Free Time → Sleep
        private static DayConfig Day7 => new DayConfig(
            dayNumber: 7,
            slots: new SlotConfig[]
            {
                new SlotConfig(SlotType.Money, new[] { ActivityLibrary.WorkOnLaptop }),
                new SlotConfig(SlotType.Eat, new[] { ActivityLibrary.HalfSandwich }),
                new SlotConfig(SlotType.Drink, new[] { ActivityLibrary.Coffee }),
                new SlotConfig(SlotType.FreeTime, new[] { ActivityLibrary.SleepOnSofa }), // TV gone!
                new SlotConfig(SlotType.Sleep, new[] { ActivityLibrary.GoToBed })
            }
        );
    }
}
