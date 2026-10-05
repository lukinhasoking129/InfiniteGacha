using System;

/// Presentation-only ordering; no save, simulation clock or campaign RNG.
public static class UiPopupOrder
{
    public const int FirstPopup = 1000;
    public const int Maximum = short.MaxValue;

    // Refreshing an already-topmost popup must not ratchet the sorting order.
    public static int Above(int current, int highestOther)
    {
        if (highestOther >= Maximum)
            throw new InvalidOperationException("UI sorting order exhausted; reserve room below 32767 for popups.");
        return Math.Min(Maximum, Math.Max(FirstPopup, Math.Max(current, highestOther + 1)));
    }
}
