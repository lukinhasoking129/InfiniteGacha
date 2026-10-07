using System;
using UnityEngine;
using UnityEngine.UI;

/// Captures the requested altar/count, never a result or RNG state. No spending on cancel.
public sealed class SummonSpendConfirmation : MonoBehaviour
{
    GameObject root;
    bool executing;
    public bool Busy => root != null;
    // All repeat shortcuts share this currency policy. Gold never opens a modal.
    public void Request(Canvas canvas, string request, int cost, bool gems, Func<string> unavailable, Action repeat, Action<string> rejected)
    {
        if (Busy||executing) return;
        if (gems) { Show(canvas, request, cost, true, unavailable, repeat); return; }
        string reason = unavailable();
        if (!string.IsNullOrEmpty(reason)) { rejected?.Invoke(reason); return; }
        executing=true;try{repeat();}finally{executing=false;}
    }
    public void Show(Canvas canvas, string request, int cost, bool gems, Func<string> unavailable, Action confirm)
    {
        if (Busy) return;
        root = SummonUiElements.Modal("SummonSpendConfirmation", canvas);
        var safe = SummonUiElements.Rect("SafeContent", root.transform, Vector2.zero, Vector2.one); safe.gameObject.AddComponent<SafeAreaInset>();
        var panel = SummonUiElements.Plate("ConfirmationPanel", safe, new Vector2(.16f, .25f), new Vector2(.84f, .75f), new Color(.027f, .045f, .075f));
        SummonUiElements.Label("Heading", panel.transform, new Vector2(.05f, .75f), new Vector2(.95f, .94f), GameText.Get("summon.ceremony.again"), 30);
        string expense = GameText.Get("summon.repeat.expense", GameText.Arg("request", request), GameText.Arg("cost", cost), GameText.Arg("currency", GameText.Get(gems ? "summon.repeat.gems" : "summon.repeat.gold")));
        Text message = SummonUiElements.Label("Expense", panel.transform, new Vector2(.06f, .33f), new Vector2(.94f, .72f), expense, 24);
        bool consumed = false;
        var yes = SummonUiElements.Button("ConfirmSummon", panel.transform, new Vector2(.51f, .06f), new Vector2(.94f, .25f), GameText.Get("summon.repeat.confirm"), () =>
        {
            if (consumed || root == null) return;
            string reason = unavailable();
            if (!string.IsNullOrEmpty(reason)) { message.text = expense + "\n" + reason; return; }
            consumed = true;
            Close(); GameEventBus.Publish(new UiConfirm("summon.repeat")); confirm();
        });
        string initial = unavailable(); if (!string.IsNullOrEmpty(initial)) { message.text = expense + "\n" + initial; yes.interactable = false; }
        SummonUiElements.Button("CancelSummon", panel.transform, new Vector2(.06f, .06f), new Vector2(.49f, .25f), GameText.Get("summon.repeat.cancel"), Close);
    }
    public void Close() { if (root != null) { root.SetActive(false); Destroy(root); root = null; } }
    void OnDisable() => Close();
}
