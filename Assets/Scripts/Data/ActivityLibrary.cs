namespace LoopedIn.Data
{
    /// <summary>
    /// Static library containing all 6 hardcoded activities for MVP Week 1.
    /// No CSV parsing - all activities defined here as static instances.
    /// </summary>
    public static class ActivityLibrary
    {
        // DRINK ACTIVITIES

        public static Activity Water = new Activity(
            name: "Water",
            cost: 0f,
            income: 0f,
            sanityDelta: 1,
            timeMinutes: 2
        );

        public static Activity Coffee = new Activity(
            name: "Coffee",
            cost: 3.5f,
            income: 0f,
            sanityDelta: 6,
            timeMinutes: 3
        );

        // EAT ACTIVITIES

        public static Activity HalfSandwich = new Activity(
            name: "Half Grilled Cheese",
            cost: 2.5f,
            income: 0f,
            sanityDelta: 5,
            timeMinutes: 5
        );

        // MONEY ACTIVITIES

        public static Activity WorkOnLaptop = new Activity(
            name: "Work on Laptop",
            cost: 0f,
            income: 100f,
            sanityDelta: -12,
            timeMinutes: 90
        );

        // FREE TIME ACTIVITIES

        public static Activity WatchTV = new Activity(
            name: "Watch TV",
            cost: 0.5f,
            income: 0f,
            sanityDelta: 15,
            timeMinutes: 20
        );

        public static Activity SleepOnSofa = new Activity(
            name: "Sleep on Sofa",
            cost: 0f,
            income: 0f,
            sanityDelta: 10,
            timeMinutes: 30
        );

        // SLEEP ACTIVITY

        public static Activity GoToBed = new Activity(
            name: "Go to Bed",
            cost: 0f,
            income: 0f,
            sanityDelta: 30,
            timeMinutes: 0
        );
    }
}
