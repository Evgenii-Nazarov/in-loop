using UnityEngine;

namespace LoopedIn.Data
{
    /// <summary>
    /// Centralised color palette for the game.
    /// - Use hex string constants (Positive/Negative/Neutral) for TMP RichText tags.
    /// - Use Color fields for Unity UI Image/Text components.
    /// </summary>
    public static class GameColors
    {
        // --- RichText hex strings (used inside TMP <color=#...> tags) ---
        public const string Positive = "#000000";   // income, sanity gain   (green)
        public const string Negative = "#000000";   // cost,   sanity loss   (red)
        public const string Neutral = "#000000";   // free / zero change    (gray)

        // --- Unity Colors (used for Image.color, Text.color, etc.) ---
        public static readonly Color SanityHigh = new Color(0.20f, 0.81f, 0.40f); // green
        public static readonly Color SanityMedium = new Color(1.00f, 0.85f, 0.00f); // yellow
        public static readonly Color SanityLow = new Color(1.00f, 0.42f, 0.42f); // red

        public static readonly Color BalanceNormal = Color.white;
        public static readonly Color BalanceTargetReached = new Color(0.20f, 0.81f, 0.40f); // same green

        // Activity Guide status colors
        public static readonly Color ActivityAvailable = new Color(0.8f, 1f, 0.8f);    // light green
        public static readonly Color ActivityLocked    = new Color(0.7f, 0.7f, 0.7f);  // gray
        public static readonly Color ActivityRemoved   = new Color(1f, 0.8f, 0.8f);    // light red
        public static readonly Color ActivityWarning   = new Color(1f, 1f, 0.7f);      // yellow (last day)
    }
}
