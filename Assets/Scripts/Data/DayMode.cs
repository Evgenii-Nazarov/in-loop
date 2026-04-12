namespace LoopedIn.Data
{
    /// <summary>
    /// Defines gameplay mode for a day.
    /// Tutorial: Fixed slots, sequential order (Day 1)
    /// FreeForm: Time budget, player choice (Day 2+)
    /// </summary>
    public enum DayMode
    {
        Tutorial,   // Day 1: Guided slot system
        FreeForm    // Day 2+: Time budget, choose activities freely
    }
}
