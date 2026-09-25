using System;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusStartupUI
{
    static readonly KeyCode[] KeyboardCodes = (KeyCode[])Enum.GetValues(typeof(KeyCode));
    Text languageCaption, fontCaption, paletteCaption, motionCaption, subtitlesCaption;
    Text touchCaption, actionCaption, keyCaption, settingsHint, qualityCaption;
    PlayerAction selectedAction;
    bool waitingForKey;

    void BuildSettings(Transform parent, Font font)
    {
        settingsPanel = CreateRect("SettingsPanel", parent, new Vector2(0.11f, 0.07f), new Vector2(0.89f, 0.93f)).gameObject;
        settingsPanel.AddComponent<Image>().color = new Color(0.015f, 0.030f, 0.055f, 0.99f);
        Text heading = CreateText("Title", settingsPanel.transform, font, GameText.Get("startup.settings"),
            new Vector2(0.08f, 0.88f), new Vector2(0.92f, 0.98f), 25);
        heading.alignment = TextAnchor.MiddleCenter;
        heading.fontStyle = FontStyle.Bold;

        languageCaption = CaptionButton("Language", font, 0.06f, 0.75f, 0.47f, 0.85f, CycleLanguage);
        fontCaption = CreateText("FontScale", settingsPanel.transform, font, "", new Vector2(0.15f, 0.62f), new Vector2(0.38f, 0.72f), 15);
        fontCaption.alignment = TextAnchor.MiddleCenter;
        CreateButton("FontDown", settingsPanel.transform, font, "−", 0.06f, 0.62f, 0.15f, 0.72f,
            () => { PlayerAccessibility.SetFontPercent(PlayerAccessibility.FontPercent - 10); RefreshSettings(); });
        CreateButton("FontUp", settingsPanel.transform, font, "+", 0.38f, 0.62f, 0.47f, 0.72f,
            () => { PlayerAccessibility.SetFontPercent(PlayerAccessibility.FontPercent + 10); RefreshSettings(); });
        paletteCaption = CaptionButton("Palette", font, 0.06f, 0.49f, 0.47f, 0.59f,
            () => { PlayerAccessibility.SetPalette(PlayerAccessibility.Palette + 1); RefreshSettings(); });
        motionCaption = CaptionButton("ReduceMotion", font, 0.06f, 0.36f, 0.47f, 0.46f,
            () => { PlayerAccessibility.SetReduceMotion(!PlayerAccessibility.ReduceMotion); RefreshSettings(); });
        subtitlesCaption = CaptionButton("Subtitles", font, 0.06f, 0.23f, 0.47f, 0.33f,
            () => { PlayerAccessibility.SetSubtitles(!PlayerAccessibility.Subtitles); RefreshSettings(); });

        volumeCaption = CreateText("Volume", settingsPanel.transform, font, "", new Vector2(0.62f, 0.75f), new Vector2(0.84f, 0.85f), 15);
        volumeCaption.alignment = TextAnchor.MiddleCenter;
        CreateButton("VolumeDown", settingsPanel.transform, font, "−", 0.53f, 0.75f, 0.62f, 0.85f, () => ChangeVolume(-0.1f));
        CreateButton("VolumeUp", settingsPanel.transform, font, "+", 0.84f, 0.75f, 0.93f, 0.85f, () => ChangeVolume(0.1f));
        touchCaption = CaptionButton("TouchSize", font, 0.53f, 0.62f, 0.93f, 0.72f,
            () => { int next = PlayerAccessibility.TouchButtonPercent + 10; PlayerAccessibility.SetTouchButtonPercent(next > 150 ? 80 : next); RefreshSettings(); });
        testModeButton = CreateButton("TestMode", settingsPanel.transform, font, "", 0.53f, 0.49f, 0.93f, 0.59f, ToggleTestMode);
        testModeCaption = testModeButton.GetComponentInChildren<Text>();
        actionCaption = CaptionButton("ControlAction", font, 0.53f, 0.36f, 0.73f, 0.46f,
            () => { selectedAction = (PlayerAction)(((int)selectedAction + 1) % 7); RefreshSettings(); });
        keyCaption = CaptionButton("ControlKey", font, 0.74f, 0.36f, 0.93f, 0.46f,
            () => { waitingForKey = true; RefreshSettings(); });
        settingsHint = CreateText("KeyHint", settingsPanel.transform, font, "", new Vector2(0.53f, 0.23f), new Vector2(0.93f, 0.33f), 13);
        settingsHint.alignment = TextAnchor.MiddleCenter;
        settingsHint.resizeTextForBestFit = true;
        settingsHint.resizeTextMinSize = 10;
        settingsHint.resizeTextMaxSize = 13;
        qualityCaption = CaptionButton("GraphicsQuality", font, 0.06f, 0.10f, 0.31f, 0.20f,
            () => { GameQualityProfile.Cycle(); RefreshSettings(); });
        CreateButton("Back", settingsPanel.transform, font, GameText.Get("startup.back"),
            0.34f, 0.055f, 0.66f, 0.155f, ToggleSettings);
        RefreshSettings();
        settingsPanel.SetActive(false);
    }

    Text CaptionButton(string name, Font font, float xMin, float yMin, float xMax, float yMax,
        UnityEngine.Events.UnityAction action)
    {
        Button button = CreateButton(name, settingsPanel.transform, font, "", xMin, yMin, xMax, yMax, action);
        return button.GetComponentInChildren<Text>();
    }

    void CycleLanguage()
    {
        string next = GameText.Locale == "pt-BR" ? "en" : GameText.Locale == "en" ? GameText.PseudoLocale : "pt-BR";
        GameText.SetLocale(next);
        RefreshSettings();
    }

    void RefreshLanguage()
    {
        if (root == null) return;
        string world = GameText.LocalizeLiteral(NexusNamingRules.DisplayName(GameSaveService.Current));
        SetLabel(root.transform.Find("Title"), GameText.Get("app.title"));
        SetLabel(root.transform.Find("Subtitle"), GameText.Get("startup.subtitle", GameText.Arg("world", world)));
        SetLabel(root.transform.Find("CommandPanel/InterfaceLabel"), GameText.Get("startup.interface", GameText.Arg("world", world)));
        SetLabel(root.transform.Find("Continue"), GameText.Get(hadSave ? "startup.continue" : "startup.noSave"));
        SetLabel(root.transform.Find("NewGame"), GameText.Get(resetArmed ? "startup.confirmNewGame" : "startup.newGame"));
        SetLabel(root.transform.Find("Settings"), GameText.Get("startup.settings"));
        SetLabel(root.transform.Find("Quit"), GameText.Get("startup.quit"));
        if (!hadSave && status != null) status.text = GameText.Get("startup.firstRun");
        if (settingsPanel != null)
        {
            SetLabel(settingsPanel.transform.Find("Title"), GameText.Get("startup.settings"));
            SetLabel(settingsPanel.transform.Find("Back"), GameText.Get("startup.back"));
            RefreshSettings();
        }
    }

    static void SetLabel(Transform target, string value)
    {
        if (target == null) return;
        Text label = target.GetComponentInChildren<Text>(true);
        if (label != null) label.text = value;
    }

    void RefreshSettings()
    {
        if (languageCaption == null) return;
        string localeLabel = GameText.Locale == GameText.PseudoLocale ? "PSEUDO" : GameText.Locale.ToUpperInvariant();
        languageCaption.text = GameText.Get("settings.language", GameText.Arg("value", localeLabel));
        fontCaption.text = GameText.Get("settings.fontScale", GameText.Arg("value", PlayerAccessibility.FontPercent));
        string[] paletteKeys = { "settings.palette.default", "settings.palette.deuteranopia",
            "settings.palette.protanopia", "settings.palette.tritanopia" };
        paletteCaption.text = GameText.Get("settings.palette", GameText.Arg("value", GameText.Get(paletteKeys[PlayerAccessibility.Palette])));
        motionCaption.text = GameText.Get(PlayerAccessibility.ReduceMotion ? "settings.flashesOn" : "settings.flashesOff");
        subtitlesCaption.text = GameText.Get(PlayerAccessibility.Subtitles ? "settings.subtitlesOn" : "settings.subtitlesOff");
        touchCaption.text = GameText.Get("settings.touchSize", GameText.Arg("value", PlayerAccessibility.TouchButtonPercent));
        string tierKey = GameQualityProfile.Current == GameQualityTier.Low ? "settings.quality.low" :
            GameQualityProfile.Current == GameQualityTier.Medium ? "settings.quality.medium" : "settings.quality.high";
        string tier = GameText.Get(tierKey);
        qualityCaption.text = GameText.Get("settings.quality", GameText.Arg("value",
            GameQualityProfile.Automatic ? GameText.Get("settings.quality.auto", GameText.Arg("tier", tier)) : tier));
        actionCaption.text = GameText.Get("settings.action." + selectedAction.ToString().ToLowerInvariant());
        keyCaption.text = waitingForKey ? "…" : PlayerAccessibility.Binding(selectedAction).ToString().ToUpperInvariant();
        settingsHint.text = waitingForKey ? GameText.Get("settings.pressKey", GameText.Arg("action", actionCaption.text)) :
            GameText.Get("settings.remap", GameText.Arg("action", actionCaption.text), GameText.Arg("key", keyCaption.text));
        RefreshVolume();
        RefreshTestMode();
    }

    void UpdateKeyCapture()
    {
        if (!waitingForKey || !Input.anyKeyDown) return;
        foreach (KeyCode code in KeyboardCodes)
        {
            if (code == KeyCode.None || (int)code >= (int)KeyCode.Mouse0 || !Input.GetKeyDown(code)) continue;
            PlayerAccessibility.Remap(selectedAction, code);
            waitingForKey = false;
            RefreshSettings();
            break;
        }
    }
}
