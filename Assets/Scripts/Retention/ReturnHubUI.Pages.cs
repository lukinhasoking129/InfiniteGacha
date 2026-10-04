using System;
using System.IO;
using UnityEngine;

public sealed partial class ReturnHubUI
{
    void Tasks()
    {
        var s = GameSaveService.Current;
        if (!ReturnRules.Unlocked(s)) { Row("Locked", GameText.Get("return.locked"), ReturnGoals.Special(s)); return; }
        var r = s.returnLoop;
        var reward = ReturnRules.Data.login[(r.lastLoginDay == r.day ? Math.Max(0,r.streak - 1) : r.lastLoginDay == r.day - 1 ? r.streak : 0) % ReturnRules.Data.login.Length];
        Row("Login", GameText.Get("return.login", GameText.Arg("streak", r.lastLoginDay >= r.day - 1 ? r.streak : 0)), Reward(reward), GameText.Get(r.loginClaimed ? "return.done" : "return.claim"),
            () => Claim(() => ReturnRules.ClaimLogin(s, DungeonActivityRules.Clock)), !r.loginClaimed);
        Row("Period", GameText.Get(weekly ? "return.weekly" : "return.daily"), GameText.Get("return.utc"), GameText.Get(weekly ? "return.showDaily" : "return.showWeekly"), () => { weekly = !weekly; Render(); });
        foreach (var p in weekly ? r.weekly : r.daily)
        {
            var t = ReturnRules.Task(p.id, weekly); if (t == null) continue; string id = p.id;
            Row(id, GameText.Get(t.nameKey) + "  " + p.count + "/" + t.target, Reward(t.reward), GameText.Get(p.claimed ? "return.done" : "return.claim"),
                () => Claim(() => ReturnRules.ClaimTask(s, id, weekly, DungeonActivityRules.Clock)), !p.claimed && p.count >= t.target);
        }
        Row("MissionLink", GameText.Get("return.activity"), GameText.Get("return.activityBody"), GameText.Get("return.go"), () => { Close(); owner.NavigationUI.Show(NexusPage.Mission); });
    }
    void Codex()
    {
        var s = GameSaveService.Current; ReturnCodex.Observe(s);
        string selected = ReturnCodex.Categories[category];
        Row("Category", GameText.Get("return.category." + selected), GameText.Get("return.codexHint"), GameText.Get("return.next"), () => { category = (category + 1) % ReturnCodex.Categories.Length; codexPage = 0; Render(); });
        foreach (var m in ReturnRules.Data.codex)
        {
            if (m.category != selected) continue;
            string id = m.id; bool claimed = s.returnLoop.codexClaims.Contains(id); int count = ReturnCodex.Count(s, selected);
            Row(id, GameText.Get("return.milestone", GameText.Arg("count", count), GameText.Arg("target", m.target)), Reward(m.reward), GameText.Get(claimed ? "return.done" : "return.claim"),
                () => Claim(() => ReturnCodex.Claim(s,id)), !claimed && count >= m.target);
        }
        var entries = s.collectionJournal.FindAll(e => e != null && e.category == selected && !e.id.StartsWith("banner:",StringComparison.Ordinal));
        int pages = Math.Max(1,(entries.Count + 11)/12); codexPage = Math.Min(codexPage,pages - 1);
        if (pages > 1) Row("CodexPage", (codexPage + 1) + "/" + pages, GameText.Get("return.codexHint"), GameText.Get("return.next"), () => { codexPage = (codexPage + 1) % pages; Render(); });
        for (int i = codexPage * 12; i < Math.Min(entries.Count,(codexPage + 1)*12); i++)
        {
            var entry = entries[i];
            string description = string.IsNullOrWhiteSpace(entry.className) ? entry.origin : entry.className + " · " + entry.origin;
            Row(entry.id, GameText.LocalizeLiteral(entry.name), GameText.LocalizeLiteral(description ?? ""));
        }
        if (ReturnCodex.Count(s, selected) == 0) Row("Undiscovered", GameText.Get("return.unknown"), GameText.Get("return.unknownHint"));
    }
    void Events()
    {
        var s = GameSaveService.Current;
        foreach (var e in ReturnRules.Data.events)
        {
            var p = s.returnLoop.events.Find(x => x.id == e.id); string id = e.id;
            bool active = ReturnRules.EventActive(s,e), ready = p != null && p.count >= e.target && !p.claimed;
            Row(id, GameText.Get(e.nameKey) + " · " + GameText.Get(active ? "return.active" : "return.inactive"),
                GameText.Get(e.bodyKey, GameText.Arg("start", e.startFloor), GameText.Arg("end", e.endFloor), GameText.Arg("count",p?.count ?? 0), GameText.Arg("target",e.target)),
                GameText.Get(p?.claimed == true ? "return.done" : "return.claim"), () => Claim(() => ReturnRules.ClaimEvent(s,id)), ready);
            Row(id + "Reward", GameText.Get("return.eventReward"), Reward(e.reward));
        }
    }
    void Telemetry()
    {
        var s = GameSaveService.Current;
        Row("Privacy", GameText.Get("return.telemetry"), GameText.Get("return.privacy"));
        Row("Consent", GameText.Get(s.returnLoop.telemetryOptIn ? "return.consentOn" : "return.consentOff"), GameText.Get("return.consentBody"),
            GameText.Get(s.returnLoop.telemetryOptIn ? "return.disable" : "return.enable"), () =>
            { LocalReturnTelemetry.SetConsent(s, !s.returnLoop.telemetryOptIn); GameSaveService.Save(); Render(); });
        Row("Export", GameText.Get("return.export"), GameText.Get("return.exportBody", GameText.Arg("count", s.returnLoop.telemetry.Count)), GameText.Get("return.export"), () =>
        {
            bool ok = LocalReturnTelemetry.Export(s, LocalReturnTelemetry.ExportDirectory, out string path);
            feedback.text = ok ? GameText.Get("return.exported", GameText.Arg("path",Path.GetFileName(path))) : GameText.Get("return.exportFailed");
        }, s.returnLoop.telemetryOptIn);
    }
}
