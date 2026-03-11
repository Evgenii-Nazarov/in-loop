namespace LoopedIn.Data
{
    /// <summary>
    /// The five slot types that comprise a daily routine.
    /// Each day has these 5 slots that must be completed in order.
    /// </summary>
    public enum SlotType
    {
        Drink,      // Coffee, Water
        Money,      // Work on Laptop
        Eat,        // Half Grilled Cheese
        FreeTime,   // Watch TV, Sleep on Sofa
        Sleep       // Go to Bed (always last slot, advances day)
    }
}
