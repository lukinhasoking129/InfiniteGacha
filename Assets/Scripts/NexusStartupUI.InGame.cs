using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusStartupUI
{
    bool inGameSettings, resumeAfterSettings; MissionRun settingsMission;
    public bool InGameSettingsVisible => inGameSettings && root != null && root.activeSelf;
    public void OpenInGameSettings()
    {
        if (root == null || settingsPanel == null || Visible) return;
        inGameSettings = true; settingsMission = owner.Expedition?.Run;
        resumeAfterSettings = owner.Expedition != null && owner.Expedition.ArenaOpen && !owner.Expedition.SimulationPaused &&
            settingsMission != null && settingsMission.phase == MissionPhase.Active;
        if (resumeAfterSettings) owner.Expedition.PauseForBriefing();
        GameInput.Touch.Reset(); root.SetActive(true); root.transform.SetAsLastSibling();
        var overlay = root.GetComponent<Canvas>(); if (overlay == null) overlay = root.AddComponent<Canvas>();
        overlay.overrideSorting = true; overlay.sortingOrder = 500;
        if (root.GetComponent<GraphicRaycaster>() == null) root.AddComponent<GraphicRaycaster>();
        root.GetComponent<Image>().color = new Color(.006f,.012f,.028f,.98f);
        foreach (Transform child in root.transform) child.gameObject.SetActive(child == settingsPanel.transform);
        settingsPanel.SetActive(true); RefreshLanguage();
    }
    public void CloseInGameSettings()
    {
        if (!inGameSettings) return;
        CloseImpactSettings(); CloseAudioSettings(); GameInput.Touch.Reset();
        settingsPanel.SetActive(false);
        foreach (Transform child in root.transform) if (child != settingsPanel.transform) child.gameObject.SetActive(true);
        root.SetActive(false); var overlay = root.GetComponent<Canvas>(); if (overlay != null) overlay.overrideSorting = false;
        inGameSettings = false;
        if (resumeAfterSettings && owner.Expedition.Run == settingsMission && settingsMission.phase == MissionPhase.Active && owner.Expedition.SimulationPaused)
            owner.Expedition.TogglePause();
        resumeAfterSettings = false; settingsMission = null;
        GameSaveService.Save(); owner.RefreshAfterEquipmentChange();
    }
    void OnApplicationFocus(bool focused) { if (inGameSettings && !focused) resumeAfterSettings = false; }
    void OnApplicationPause(bool paused) { if (inGameSettings && paused) resumeAfterSettings = false; }
}
