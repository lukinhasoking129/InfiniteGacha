using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    GameObject replayLibraryPanel;
    ScrollRect replayScroll;
    RectTransform replayRows;
    Text replayLibraryStatus;
    string pendingReplayDeleteId;
    TowerReplayArchiveView replayArchive;

    void BuildReplayLibrary(Transform missionRoot)
    {
        if (towerView != null)
        {
            var modern = RosterUiElements.Rect("MissionReplayLibrary", missionRoot); RosterUiElements.Stretch(modern);
            replayLibraryPanel = modern.gameObject; modern.gameObject.AddComponent<Image>().color = new Color(.01f,.02f,.04f,1);
            UiPopupLayer.Install(replayLibraryPanel); replayArchive = modern.gameObject.AddComponent<TowerReplayArchiveView>();
            replayArchive.Initialize(ui.gemsText.GetComponentInParent<Canvas>(), font, HideReplayLibrary, WatchReplay, id =>
            { if (GameSaveService.WriteProtected) return; if (MissionReplayRules.Delete(GameSaveService.Current,id)) GameSaveService.Save(); });
            replayLibraryPanel.SetActive(false); return;
        }
        RectTransform panel = Rect("MissionReplayLibrary", missionRoot, 0.015f, 0.015f, 0.985f, 0.985f);
        replayLibraryPanel = panel.gameObject;
        Image background = panel.gameObject.AddComponent<Image>();
        background.color = new Color(0.010f, 0.020f, 0.052f, 0.995f);
        Outline frame = panel.gameObject.AddComponent<Outline>();
        frame.effectColor = new Color(0.25f, 0.82f, 1f, 0.90f);
        frame.effectDistance = new Vector2(2f, -2f);

        Text heading = Label(panel, "ReplayHeading", "ARQUIVO DE REPLAYS", 0.04f, 0.875f, 0.70f, 0.965f, 22);
        heading.fontStyle = FontStyle.Bold;
        heading.color = new Color(0.55f, 0.92f, 1f);
        Button(panel, "CloseReplayLibrary", "VOLTAR À TORRE", 0.73f, 0.885f, 0.96f, 0.96f, HideReplayLibrary);
        Label(panel, "ReplayExplanation",
            "Cada gravação preserva o estado inicial e os comandos táticos do andar. Assistir usa uma cópia isolada: não consome itens, não muda heróis e não repete recompensas.",
            0.04f, 0.785f, 0.96f, 0.87f, 12);
        replayScroll = RowsScroll(panel, "ReplayRows", 0.04f, 0.14f, 0.96f, 0.77f, out replayRows);
        replayLibraryStatus = Label(panel, "ReplayStatus", "", 0.04f, 0.035f, 0.96f, 0.125f, 12, TextAnchor.MiddleCenter);
        replayLibraryPanel.SetActive(false);
    }

    void OpenReplayLibrary()
    {
        if (!RequireTutorialPage(NexusPage.Mission)) return;
        GameSaveData save = GameSaveService.Current;
        if (save == null || save.activeMission != null) return;
        pendingReplayDeleteId = null;
        UiPopupLayer.Show(replayLibraryPanel);
        RefreshReplayLibrary();
    }

    void HideReplayLibrary()
    {
        pendingReplayDeleteId = null;
        if (replayLibraryPanel != null) replayLibraryPanel.SetActive(false);
    }

    void RefreshReplayLibrary()
    {
        if (replayArchive != null) { replayArchive.RefreshData(); return; }
        if (replayRows == null) return;
        ClearRows(replayRows);
        GameSaveData save = GameSaveService.Current;
        var records = new List<MissionReplayRecord>(save.missionReplays ?? new List<MissionReplayRecord>());
        records.Sort((a, b) => (b?.recordedUtcTicks ?? 0).CompareTo(a?.recordedUtcTicks ?? 0));
        foreach (MissionReplayRecord record in records)
        {
            if (record == null) continue;
            RectTransform row = Row(replayRows, "Replay_" + record.replayId);
            string date = ReplayDate(record.recordedUtcTicks);
            string result = record.completed ? OutcomeName(record.outcome) : "PARCIAL";
            Label(row, "ReplayName", record.title.ToUpperInvariant(), 0.025f, 0.51f, 0.63f, 0.93f, 14);
            Label(row, "ReplayDetail", date + "  •  " + MissionReplayRules.Duration(record.durationSeconds) +
                "  •  " + result + "  •  " + record.totalTicks + " quadros táticos",
                0.025f, 0.08f, 0.63f, 0.52f, 10);
            string capturedId = record.replayId;
            Button(row, "Watch", "ASSISTIR", 0.66f, 0.18f, 0.81f, 0.82f, () => WatchReplay(capturedId));
            bool confirming = pendingReplayDeleteId == capturedId;
            Button(row, "Delete", confirming ? "CONFIRMAR" : "EXCLUIR", 0.83f, 0.18f, 0.975f, 0.82f,
                () => RequestDeleteReplay(capturedId));
        }
        replayLibraryStatus.text = records.Count == 0 ? "Nenhuma gravação disponível." :
            records.Count + "/" + MissionReplayRules.MaximumSavedReplays +
            " gravações. As mais antigas são removidas automaticamente ao atingir o limite.";
        RebuildRows(replayRows, replayScroll);
    }

    void WatchReplay(string replayId)
    {
        HideReplayLibrary();
        ui.Expedition.StartReplay(replayId);
    }

    void RequestDeleteReplay(string replayId)
    {
        if (pendingReplayDeleteId != replayId)
        {
            pendingReplayDeleteId = replayId;
            replayLibraryStatus.text = "Clique em CONFIRMAR para excluir somente esta gravação.";
            RefreshReplayLibrary();
            return;
        }
        MissionReplayRules.Delete(GameSaveService.Current, replayId);
        GameSaveService.Save();
        pendingReplayDeleteId = null;
        RefreshReplayLibrary();
        RefreshMission();
    }

    static string OutcomeName(MissionPhase phase)
    {
        switch (phase)
        {
            case MissionPhase.Victory: return "VITÓRIA";
            case MissionPhase.Defeat: return "DERROTA";
            case MissionPhase.Retreated: return "RETIRADA";
            default: return "ENCERRADO";
        }
    }

    static string ReplayDate(long ticks)
    {
        try { return new DateTime(ticks, DateTimeKind.Utc).ToLocalTime().ToString("dd/MM/yyyy HH:mm"); }
        catch { return "data desconhecida"; }
    }
}
