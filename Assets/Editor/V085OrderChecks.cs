using System;

/// Pure production ordering, runnable in Unity or .NET without native rendering.
public static class V085OrderChecks
{
    public sealed class Result
    {
        public int checks, legacyOccludedCases, maximumNestedOrder;
    }
    static void Check(Result result, bool ok, string why)
    { result.checks++; if (!ok) throw new InvalidOperationException(why); }

    public static Result Run()
    {
        var result = new Result();
        foreach (int opener in new[] { 0, 120, 200, 240, 250, 300, 350, 380, 400, 500, 900, 920, 930, 940, 960 })
        {
            int order = UiPopupOrder.Above(UiPopupOrder.FirstPopup, opener);
            Check(result, order > opener, "Popup hidden by opener " + opener);
            Check(result, order >= UiPopupOrder.FirstPopup, "Not in popup band");
            Check(result, UiPopupOrder.Above(order, opener) == order, "Refresh ratchets order");
        }
        // These reproduce the numerical conflict, NOT a before screenshot.
        foreach (var pair in new[] { new[] { 200, 940 }, new[] { 350, 380 }, new[] { 0, 120 }, new[] { 500, 930 } })
        {
            Check(result, pair[0] < pair[1], "Legacy overlap fixture invalid");
            result.legacyOccludedCases++;
            Check(result, UiPopupOrder.Above(UiPopupOrder.FirstPopup, pair[1]) > pair[1], "Legacy conflict not resolved");
        }
        int parent = UiPopupOrder.Above(UiPopupOrder.FirstPopup, 940);
        for (int depth = 0; depth < 32; depth++)
        {
            int child = UiPopupOrder.Above(UiPopupOrder.FirstPopup, parent);
            Check(result, child > parent, "Nested popup under parent"); parent = child;
        }
        result.maximumNestedOrder = parent;
        // Closing resets to FirstPopup. Repeatedly opening a nested dialog is
        // bounded by the currently-visible stack, not the number of clicks.
        for (int cycle = 0; cycle < 10000; cycle++)
        {
            int a = UiPopupOrder.Above(UiPopupOrder.FirstPopup, 940);
            int b = UiPopupOrder.Above(UiPopupOrder.FirstPopup, a);
            Check(result, a == 1000 && b == 1001, "Closed popup left high-water mark");
            Check(result, UiPopupOrder.Above(a, 940) == a, "Open refresh increased order");
            Check(result, UiPopupOrder.Above(b, a) == b, "Nested refresh increased order");
        }
        Check(result, UiPopupOrder.Above(1000, 32000) == 32001, "High custom opener");
        Check(result, UiPopupOrder.Above(1000, 32766) == 32767, "Last supported slot");
        bool rejected = false;
        try { UiPopupOrder.Above(1000, 32767); } catch (InvalidOperationException) { rejected = true; }
        Check(result, rejected, "Sorting exhaustion silently overflowed");
        return result;
    }
}
