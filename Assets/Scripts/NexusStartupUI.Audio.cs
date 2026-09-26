using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusStartupUI
{
    GameObject audioPanel;
    Text audioTitle, silentCaption, audioBack;
    readonly Text[] audioNames = new Text[6], audioValues = new Text[6];
    readonly Slider[] audioSliders = new Slider[6];
    bool refreshingAudio, audioDirty;
    float audioSaveAt;
    readonly List<GameObject> audioHiddenSiblings = new List<GameObject>();
    public bool AudioSettingsVisible => audioPanel != null && audioPanel.activeInHierarchy;
    static readonly string[] AudioKeys = { "audio.master", "audio.music", "audio.sfx", "audio.ui", "audio.voice", "audio.ambience" };
    void Awake()
    {
        // Must run before BuildSettings refreshes labels: JsonUtility can materialize a missing object.
        GameAudioPreferences.Ensure(GameSaveService.Current, PlayerPrefs.GetFloat(VolumeKey, .8f));
    }
    void BuildAudioSettings(Font font)
    {
        audioPanel = CreateRect("AudioPanel", settingsPanel.transform, Vector2.zero, Vector2.one).gameObject;
        audioPanel.AddComponent<Image>().color = new Color(.012f, .025f, .052f, 1);
        RectTransform content = CreateRect("Content", audioPanel.transform, new Vector2(.05f, .04f), new Vector2(.95f, .96f));
        var layout = content.gameObject.AddComponent<VerticalLayoutGroup>(); layout.spacing = 12; layout.padding = new RectOffset(16, 16, 8, 8);
        layout.childControlHeight = layout.childControlWidth = true; layout.childForceExpandHeight = false; layout.childForceExpandWidth = true;
        audioTitle = AudioLabel(content, font, "Title", 28); audioTitle.alignment = TextAnchor.MiddleCenter; Element(audioTitle.gameObject, 64);
        for (int i = 0; i < 6; i++)
        {
            int group = i; RectTransform row = CreateRect("AudioRow-" + i, content, Vector2.zero, Vector2.one); Element(row.gameObject, 72);
            var horizontal = row.gameObject.AddComponent<HorizontalLayoutGroup>(); horizontal.spacing = 16;
            horizontal.childControlHeight = horizontal.childControlWidth = true; horizontal.childForceExpandWidth = false;
            audioNames[i] = AudioLabel(row, font, "Group", 22); audioNames[i].alignment = TextAnchor.MiddleLeft;
            var nameLayout = audioNames[i].gameObject.AddComponent<LayoutElement>(); nameLayout.preferredWidth = 260; nameLayout.minWidth = 140;
            var sliderRect = CreateRect("Slider", row, Vector2.zero, Vector2.one); var flexible = sliderRect.gameObject.AddComponent<LayoutElement>(); flexible.flexibleWidth = 1; flexible.minWidth = 200;
            var slider = sliderRect.gameObject.AddComponent<Slider>(); slider.minValue = 0; slider.maxValue = 1;
            Image track = CreateRect("Track", sliderRect, new Vector2(0, .36f), new Vector2(1, .64f)).gameObject.AddComponent<Image>(); track.color = new Color(.08f, .16f, .24f);
            Image fill = CreateRect("Fill", track.transform, Vector2.zero, Vector2.one).gameObject.AddComponent<Image>(); fill.color = new Color(.28f, .75f, .91f); fill.raycastTarget = false;
            RectTransform handleArea = CreateRect("HandleArea", sliderRect, Vector2.zero, Vector2.one); handleArea.offsetMin = new Vector2(24, 0); handleArea.offsetMax = new Vector2(-24, 0);
            Image handle = CreateRect("Handle", handleArea, new Vector2(0, .05f), new Vector2(0, .95f)).gameObject.AddComponent<Image>(); handle.color = new Color(.85f, .93f, 1); handle.rectTransform.sizeDelta = new Vector2(48, 0);
            slider.fillRect = fill.rectTransform; slider.handleRect = handle.rectTransform; slider.targetGraphic = handle;
            slider.onValueChanged.AddListener(value => AudioVolumeChanged(group, value)); audioSliders[i] = slider;
            audioValues[i] = AudioLabel(row, font, "Value", 22); audioValues[i].alignment = TextAnchor.MiddleRight;
            var valueLayout = audioValues[i].gameObject.AddComponent<LayoutElement>(); valueLayout.preferredWidth = 100;
        }
        Button silentButton = CreateButton("RespectSilent", content, font, "", 0, 0, 1, 1, () =>
        {
            var prefs = GameAudioPreferences.Ensure(GameSaveService.Current); prefs.respectSilentMode = !prefs.respectSilentMode;
            AudioPreferencesDirty(); RefreshAudioSettings();
        }); Element(silentButton.gameObject, 72); silentCaption = silentButton.GetComponentInChildren<Text>();
        silentCaption.fontSize = silentCaption.resizeTextMaxSize = 22; silentCaption.resizeTextMinSize = 16;
        Button back = CreateButton("AudioBack", content, font, "", 0, 0, 1, 1, CloseAudioSettings);
        Element(back.gameObject, 72); audioBack = back.GetComponentInChildren<Text>(); audioPanel.SetActive(false);
        audioBack.fontSize = audioBack.resizeTextMaxSize = 22; audioBack.resizeTextMinSize = 16;
    }
    static Text AudioLabel(Transform parent, Font font, string name, int size)
    {
        Text text = CreateText(name, parent, font, "", Vector2.zero, Vector2.one, size);
        text.resizeTextForBestFit = true; text.resizeTextMinSize = 14; text.resizeTextMaxSize = size; return text;
    }
    static void Element(GameObject target, float height)
    { var element = target.AddComponent<LayoutElement>(); element.minHeight = height; element.preferredHeight = height; }
    public void OpenAudioSettings()
    {
        if (audioPanel == null) return;
        if (!audioPanel.activeSelf)
        {
            audioHiddenSiblings.Clear();
            foreach (Transform child in settingsPanel.transform)
                if (child.gameObject != audioPanel && child.gameObject.activeSelf)
                { audioHiddenSiblings.Add(child.gameObject); child.gameObject.SetActive(false); }
        }
        audioPanel.SetActive(true); audioPanel.transform.SetAsLastSibling(); RefreshAudioSettings();
    }
    public void CloseAudioSettings()
    {
        FlushAudioSave(); if (audioPanel != null) audioPanel.SetActive(false);
        foreach (GameObject sibling in audioHiddenSiblings) if (sibling != null) sibling.SetActive(true);
        audioHiddenSiblings.Clear();
    }
    void AudioVolumeChanged(int group, float value)
    {
        if (refreshingAudio) return;
        GameAudioPreferences.Ensure(GameSaveService.Current).Set((GameAudioGroup)group, value);
        AudioPreferencesDirty(); RefreshAudioSettings();
    }
    void AudioPreferencesDirty()
    { audioDirty = true; audioSaveAt = Time.unscaledTime + .4f; GameEventBus.Publish(new AudioPreferencesChanged()); }
    void RefreshAudioSettings()
    {
        if (audioTitle == null) return; refreshingAudio = true;
        var prefs = GameAudioPreferences.Ensure(GameSaveService.Current); audioTitle.text = GameText.Get("audio.title");
        for (int i = 0; i < 6; i++) { audioNames[i].text = GameText.Get(AudioKeys[i]); audioValues[i].text = Mathf.RoundToInt(prefs.Get((GameAudioGroup)i) * 100) + "%"; audioSliders[i].SetValueWithoutNotify(prefs.Get((GameAudioGroup)i)); }
        silentCaption.text = GameText.Get(prefs.respectSilentMode ? "audio.silent.on" : "audio.silent.off"); audioBack.text = GameText.Get("startup.back"); refreshingAudio = false;
    }
    void FlushAudioSave() { if (!audioDirty) return; audioDirty = false; GameSaveService.Save(); }
    void UpdateAudioSettingsSave() { if (audioDirty && Time.unscaledTime >= audioSaveAt) FlushAudioSave(); }
}
