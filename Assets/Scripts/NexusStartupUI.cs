using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Safe title flow that keeps campaign resets outside the in-game HUD.</summary>
public sealed partial class NexusStartupUI : MonoBehaviour
{
    const string VolumeKey = "InfiniteGacha_MasterVolume";
    const string AutoEnterKey = "InfiniteGacha_AutoEnter";

    GachaUI owner;
    GameObject root, settingsPanel;
    Text status, newGameCaption, volumeCaption, testModeCaption;
    Button testModeButton;
    bool hadSave, resetArmed;
    float resetDeadline;

    public bool Visible => root != null && root.activeSelf;

    public void Initialize(GachaUI ui, Canvas canvas, bool existingSave)
    {
        owner = ui;
        hadSave = existingSave;
        Build(canvas.transform, ui.gemsText.font);
        GameText.Changed += RefreshLanguage;
        GameAudioPreferences.Ensure(GameSaveService.Current, PlayerPrefs.GetFloat(VolumeKey, 0.8f));
        RefreshVolume();

        if (PlayerPrefs.GetInt(AutoEnterKey, 0) == 1)
        {
            PlayerPrefs.DeleteKey(AutoEnterKey);
            EnterNexus();
        }
    }

    void OnDestroy() { GameText.Changed -= RefreshLanguage; }

    void Build(Transform canvas, Font font)
    {
        root = CreateRect("StartupScreen", canvas, Vector2.zero, Vector2.one).gameObject;
        root.AddComponent<SafeAreaInset>();
        root.AddComponent<Image>().color = new Color(0.006f, 0.012f, 0.025f, 1f);

        Image glow = CreateRect("NexusGlow", root.transform, new Vector2(0.20f, 0.08f), new Vector2(0.80f, 0.92f)).gameObject.AddComponent<Image>();
        glow.color = new Color(0.05f, 0.18f, 0.25f, 0.42f);
        glow.raycastTarget = false;

        RectTransform commandCard = CreateRect("CommandPanel", root.transform, new Vector2(0.315f, 0.145f), new Vector2(0.685f, 0.585f));
        Image commandBackground = commandCard.gameObject.AddComponent<Image>();
        commandBackground.color = new Color(0.012f, 0.025f, 0.060f, 0.86f);
        commandBackground.raycastTarget = false;
        AnimeUiPolish.AddVisibleFrame(commandCard, new Color(0.30f, 0.78f, 1f, 0.82f));

        Text title = CreateText("Title", root.transform, font, GameText.Get("app.title"), new Vector2(0.12f, 0.66f), new Vector2(0.88f, 0.91f), 38);
        title.alignment = TextAnchor.MiddleCenter;
        title.fontStyle = FontStyle.Bold;
        title.color = new Color(0.64f, 0.91f, 1f);
        title.resizeTextForBestFit = true;
        title.resizeTextMinSize = 24;
        title.resizeTextMaxSize = 38;
        string domainName = GameText.LocalizeLiteral(NexusNamingRules.DisplayName(GameSaveService.Current));
        Text subtitle = CreateText("Subtitle", root.transform, font, GameText.Get("startup.subtitle", GameText.Arg("world", domainName)), new Vector2(0.20f, 0.59f), new Vector2(0.80f, 0.67f), 15);
        subtitle.alignment = TextAnchor.MiddleCenter;
        subtitle.color = new Color(0.72f, 0.79f, 0.91f);
        Button continueButton = CreateButton("Continue", root.transform, font, GameText.Get(hadSave ? "startup.continue" : "startup.noSave"), 0.35f, 0.47f, 0.65f, 0.55f, EnterNexus);
        continueButton.interactable = hadSave;
        Button newGame = CreateButton("NewGame", root.transform, font, GameText.Get("startup.newGame"), 0.35f, 0.375f, 0.65f, 0.455f, NewGame);
        newGameCaption = newGame.GetComponentInChildren<Text>();
        CreateButton("Settings", root.transform, font, GameText.Get("startup.settings"), 0.35f, 0.28f, 0.65f, 0.36f, ToggleSettings);
        CreateButton("Quit", root.transform, font, GameText.Get("startup.quit"), 0.35f, 0.185f, 0.65f, 0.265f, Quit);

        status = CreateText("Status", root.transform, font,
            hadSave ? GameSaveService.LastLoadMessage : GameText.Get("startup.firstRun"),
            new Vector2(0.17f, 0.055f), new Vector2(0.83f, 0.16f), 13);
        status.alignment = TextAnchor.MiddleCenter;
        status.color = new Color(0.68f, 0.77f, 0.87f);
        status.resizeTextForBestFit = true;
        status.resizeTextMinSize = 10;
        status.resizeTextMaxSize = 13;
        Text version = CreateText("Version", root.transform, font, "v" + GachaUI.UiVersion,
            new Vector2(0.86f, 0.015f), new Vector2(0.98f, 0.06f), 11);
        version.alignment = TextAnchor.MiddleRight;
        version.color = new Color(0.42f, 0.56f, 0.67f);

        BuildSettings(root.transform, font);
        root.transform.SetAsLastSibling();
    }

    void Update()
    {
        UpdateAudioSettingsSave();
        UpdateKeyCapture();
        if (resetArmed && Time.unscaledTime > resetDeadline)
        {
            resetArmed = false;
            if (newGameCaption != null) newGameCaption.text = GameText.Get("startup.newGame");
        }
    }

    void EnterNexus()
    {
        if (!hadSave && !GameSaveService.HasSaveOnDisk)
        {
            status.text = GameText.Get("startup.needNewGame");
            return;
        }
        root.SetActive(false);
        owner.NavigationUI.Show(NexusPage.Nexus);
    }

    void NewGame()
    {
        if (hadSave && (!resetArmed || Time.unscaledTime > resetDeadline))
        {
            resetArmed = true;
            resetDeadline = Time.unscaledTime + 8f;
            newGameCaption.text = GameText.Get("startup.confirmNewGame");
            status.text = GameText.Get("startup.resetWarning");
            return;
        }
        GameSaveService.StartNewGame();
        PlayerPrefs.SetInt(AutoEnterKey, 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void ToggleSettings()
    {
        if (inGameSettings) { CloseInGameSettings(); return; }
        root.transform.SetAsLastSibling();
        bool opening = !settingsPanel.activeSelf;
        var popupLayer = root.GetComponent<UiPopupLayer>();
        Image backdrop = popupLayer == null ? root.GetComponent<Image>() : popupLayer.Backdrop;
        if (backdrop != null) backdrop.color = opening ? new Color(0.005f, 0.009f, 0.025f, 1f) :
            new Color(0.005f, 0.009f, 0.025f, 0.34f);
        Transform art = root.transform.Find("__ManhwaScreenArt");
        if (art != null) art.gameObject.SetActive(!opening);
        // Settings is a real modal screen. Keeping the title/menu active below
        // it made every caption and button frame show through the panel.
        foreach (Transform child in root.transform)
            if (child != settingsPanel.transform && child != backdrop?.transform) child.gameObject.SetActive(!opening);
        settingsPanel.SetActive(opening);
        if (opening) settingsPanel.transform.SetAsLastSibling();
    }

    void ChangeVolume(float amount)
    {
        var prefs = GameAudioPreferences.Ensure(GameSaveService.Current);
        prefs.master = Mathf.Clamp01(prefs.master + amount);
        GameEventBus.Publish(new AudioPreferencesChanged());
        GameSaveService.Save();
        RefreshVolume();
    }

    void RefreshVolume()
    {
        if (volumeCaption != null) volumeCaption.text = GameText.Get("audio.open", GameText.Arg("value", Mathf.RoundToInt(GameAudioPreferences.Ensure(GameSaveService.Current).master * 100f)));
        RefreshAudioSettings();
    }

    void ToggleTestMode()
    {
        GameSaveData save = GameSaveService.Current;
        string message;
        TestModeRules.SetEnabled(save, !save.testMode, out message);
        TestModeRules.EnsureInfinite(save);
        GameSaveService.Save();
        owner.currency.RefreshFromSave();
        owner.inventory.NotifyProgressChanged();
        status.text = message;
        RefreshTestMode();
    }

    void RefreshTestMode()
    {
        if (testModeCaption == null) return;
        bool active = GameSaveService.Current.testMode;
        testModeCaption.text = GameText.Get(active ? "settings.testOn" : "settings.testOff");
        if (testModeButton != null) testModeButton.GetComponent<Image>().color = active ?
            new Color(0.38f, 0.20f, 0.52f, 1f) : new Color(0.075f, 0.27f, 0.38f, 1f);
    }

    void Quit()
    {
#if UNITY_EDITOR
        status.text = GameText.Get("startup.quitEditor");
#else
        Application.Quit();
#endif
    }

    public void DismissForAutomatedTest()
    {
        if (root != null) root.SetActive(false);
        owner.NavigationUI.Show(NexusPage.Nexus);
    }

    public void ShowForAutomatedTest(bool settings)
    {
        if (root == null) return;
        root.SetActive(true);
        root.transform.SetAsLastSibling();
        if (settingsPanel.activeSelf != settings) ToggleSettings();
        RefreshLanguage();
    }

    static RectTransform CreateRect(string objectName, Transform parent, Vector2 min, Vector2 max)
    {
        GameObject gameObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer));
        gameObject.layer = parent.gameObject.layer;
        gameObject.transform.SetParent(parent, false);
        RectTransform rect = gameObject.GetComponent<RectTransform>();
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }

    static Text CreateText(string objectName, Transform parent, Font font, string value, Vector2 min, Vector2 max, int size)
    {
        Text text = CreateRect(objectName, parent, min, max).gameObject.AddComponent<Text>();
        text.font = font;
        text.text = value;
        text.fontSize = size;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    static Button CreateButton(string objectName, Transform parent, Font font, string value,
        float xMin, float yMin, float xMax, float yMax, UnityEngine.Events.UnityAction action)
    {
        RectTransform rect = CreateRect(objectName, parent, new Vector2(xMin, yMin), new Vector2(xMax, yMax));
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = new Color(0.075f, 0.27f, 0.38f, 1f);
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(action);
        button.onClick.AddListener(() => GameEventBus.Publish(new UiClick(objectName)));
        Text caption = CreateText("Label", rect, font, value, new Vector2(0.03f, 0.05f), new Vector2(0.97f, 0.95f), 15);
        caption.alignment = TextAnchor.MiddleCenter;
        caption.fontStyle = FontStyle.Bold;
        caption.resizeTextForBestFit = true;
        caption.resizeTextMinSize = 10;
        caption.resizeTextMaxSize = 15;
        return button;
    }
}
