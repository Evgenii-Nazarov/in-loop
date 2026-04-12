namespace LoopedIn.Data
{
    /// <summary>
    /// Enum listing every activity in ActivityLibrary.
    /// Used by InteractableObject so Unity Inspector shows a dropdown instead of a free-text field.
    /// Add a new entry here whenever a new activity is added to ActivityLibrary.
    /// </summary>
    public enum ActivityType
    {
        None,
        Water,
        Coffee,
        HalfGrilledCheese,
        WorkOnLaptop,
        WatchTV,
        SleepOnSofa,
        GoToBed,
    }
}
