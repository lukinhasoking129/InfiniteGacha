using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Safe title flow that keeps campaign resets outside the in-game HUD.</summary>
public sealed class NexusStartupUI : MonoBehaviour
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
        AudioListener.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 0.8f));
        RefreshVolume();

        if (PlayerPrefs.GetInt(AutoEnterKey, 0) == 1)
        {
            PlayerPrefs.DeleteKey(AutoEnterKey);
            EnterNexus();
        }
    }

    void Build(Transform canvas, Font font)
    {
        root = CreateRect("StartupScreen", canvas, Vector2.zero, Vector2.one).gameObject;
        root.AddComponent<Image>().color = new Color(0.006f, 0.012f, 0.025f, 1f);

        Image glow = CreateRect("NexusGlow", root.transform, new Vector2(0.20f, 0.08f), new Vector2(0.80f, 0.92f)).gameObject.AddComponent<Image>();
        glow.color = new Color(0.05f, 0.18f, 0.25f, 0.42f);
        glow.raycastTarget = false;

        RectTransform commandCard = CreateRect("CommandPanel", root.transform, new Vector2(0.315f, 0.145f), new Vector2(0.685f, 0.585f));
        Image commandBackground = commandCard.gameObject.AddComponent<Image>();
        commandBackground.color = new Color(0.012f, 0.025f, 0.060f, 0.86f);
        commandBackground.raycastTarget = false;
        AnimeUiPolish.AddVisibleFrame(commandCard, new Color(0.30f, 0.78f, 1f, 0.82f));

        Text title = CreateText("Title", root.transform, font, "PICK ME UP\nINFINITE GACHA", new Vector2(0.12f, 0.66f), new Vector2(0.88f, 0.91f), 38);
        title.alignment = TextAnchor.MiddleCenter;
        title.fontStyle = FontStyle.Bold;
        title.color = new Color(0.64f, 0.91f, 1f);
        title.resizeTextForBestFit = true;
        title.resizeTextMinSize = 24;
        title.resizeTextMaxSize = 38;
        string domainName = NexusNamingRules.DisplayName(GameSaveService.Current);
        Text subtitle = CreateText("Subtitle", root.transform, font, domainName + " AGUARDA SEU MESTRE", new Vector2(0.20f, 0.59f), new Vector2(0.80f, 0.67f), 15);
        subtitle.alignment = TextAnchor.MiddleCenter;
        subtitle.color = new Color(0.72f, 0.79f, 0.91f);
        Text interfaceLabel = CreateText("InterfaceLabel", commandCard, font, domainName + " // INTERFACE DO MESTRE", new Vector2(0.08f, 0.87f), new Vector2(0.92f, 0.98f), 11);
        interfaceLabel.alignment = TextAnchor.MiddleCenter;
        interfaceLabel.color = new Color(0.88f, 0.72f, 0.36f);

        Button continueButton = CreateButton("Continue", root.transform, font, hadSave ? "CONTINUAR" : "NENHUM SAVE", 0.35f, 0.47f, 0.65f, 0.55f, EnterNexus);
        continueButton.interactable = hadSave;
        Button newGame = CreateButton("NewGame", root.transform, font, "NOVO JOGO", 0.35f, 0.375f, 0.65f, 0.455f, NewGame);
        newGameCaption = newGame.GetComponentInChildren<Text>();
        CreateButton("Settings", root.transform, font, "CONFIGURAÇÕES", 0.35f, 0.28f, 0.65f, 0.36f, ToggleSettings);
        CreateButton("Quit", root.transform, font, "SAIR", 0.35f, 0.185f, 0.65f, 0.265f, Quit);

        status = CreateText("Status", root.transform, font,
            hadSave ? GameSaveService.LastLoadMessage : "Comece com 0 gemas e 1000 de ouro. Seu progresso será salvo localmente.",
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

    void BuildSettings(Transform parent, Font font)
    {
        settingsPanel = CreateRect("SettingsPanel", parent, new Vector2(0.29f, 0.30f), new Vector2(0.71f, 0.70f)).gameObject;
        settingsPanel.AddComponent<Image>().color = new Color(0.015f, 0.030f, 0.055f, 0.99f);
        Text heading = CreateText("Title", settingsPanel.transform, font, "CONFIGURAÇÕES", new Vector2(0.08f, 0.76f), new Vector2(0.92f, 0.94f), 21);
        heading.alignment = TextAnchor.MiddleCenter;
        heading.fontStyle = FontStyle.Bold;
        volumeCaption = CreateText("Volume", settingsPanel.transform, font, "", new Vector2(0.22f, 0.57f), new Vector2(0.78f, 0.72f), 16);
        volumeCaption.alignment = TextAnchor.MiddleCenter;
        CreateButton("VolumeDown", settingsPanel.transform, font, "−", 0.09f, 0.57f, 0.22f, 0.72f, () => ChangeVolume(-0.1f));
        CreateButton("VolumeUp", settingsPanel.transform, font, "+", 0.78f, 0.57f, 0.91f, 0.72f, () => ChangeVolume(0.1f));
        testModeButton = CreateButton("TestMode", settingsPanel.transform, font, "", 0.12f, 0.32f, 0.88f, 0.51f, ToggleTestMode);
        testModeCaption = testModeButton.GetComponentInChildren<Text>();
        CreateButton("Back", settingsPanel.transform, font, "VOLTAR", 0.24f, 0.08f, 0.76f, 0.27f, ToggleSettings);
        RefreshTestMode();
        settingsPanel.SetActive(false);
    }

    void Update()
    {
        if (resetArmed && Time.unscaledTime > resetDeadline)
        {
            resetArmed = false;
            if (newGameCaption != null) newGameCaption.text = "NOVO JOGO";
        }
    }

    void EnterNexus()
    {
        if (!hadSave && !GameSaveService.HasSaveOnDisk)
        {
            status.text = "Crie um Novo Jogo para iniciar sua campanha.";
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
            newGameCaption.text = "CONFIRMAR NOVO JOGO";
            status.text = "O progresso atual será preservado no backup. Clique novamente para confirmar.";
            return;
        }
        GameSaveService.StartNewGame();
        PlayerPrefs.SetInt(AutoEnterKey, 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void ToggleSettings()
    {
        bool opening = !settingsPanel.activeSelf;
        // Settings is a real modal screen. Keeping the title/menu active below
        // it made every caption and button frame show through the panel.
        foreach (Transform child in root.transform)
            if (child != settingsPanel.transform) child.gameObject.SetActive(!opening);
        settingsPanel.SetActive(opening);
        if (opening) settingsPanel.transform.SetAsLastSibling();
    }

    void ChangeVolume(float amount)
    {
        AudioListener.volume = Mathf.Clamp01(AudioListener.volume + amount);
        PlayerPrefs.SetFloat(VolumeKey, AudioListener.volume);
        PlayerPrefs.Save();
        RefreshVolume();
    }

    void RefreshVolume()
    {
        if (volumeCaption != null) volumeCaption.text = "VOLUME  " + Mathf.RoundToInt(AudioListener.volume * 100f) + "%";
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
        testModeCaption.text = active ? "MODO TESTE ∞ • ATIVO\nDESATIVAR E RESTAURAR ESTOQUE" :
            "MODO TESTE ∞ • DESATIVADO\nATIVAR RECURSOS INFINITOS";
        if (testModeButton != null) testModeButton.GetComponent<Image>().color = active ?
            new Color(0.38f, 0.20f, 0.52f, 1f) : new Color(0.075f, 0.27f, 0.38f, 1f);
    }

    void Quit()
    {
#if UNITY_EDITOR
        status.text = "SAIR será aplicado no executável final.";
#else
        Application.Quit();
#endif
    }

    public void DismissForAutomatedTest()
    {
        if (root != null) root.SetActive(false);
        owner.NavigationUI.Show(NexusPage.Nexus);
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
        Text caption = CreateText("Label", rect, font, value, new Vector2(0.03f, 0.05f), new Vector2(0.97f, 0.95f), 15);
        caption.alignment = TextAnchor.MiddleCenter;
        caption.fontStyle = FontStyle.Bold;
        caption.resizeTextForBestFit = true;
        caption.resizeTextMinSize = 10;
        caption.resizeTextMaxSize = 15;
        return button;
    }
}
