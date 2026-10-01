using UnityEngine;
using UnityEngine.UI;

/// <summary>Clickable fixed portrait used by the hero inventory cards.</summary>
public sealed class HeroRosterCardFlip : MonoBehaviour
{
    RawImage portrait;
    Text caption;
    HeroInstance hero;
    Texture2D fixedPortrait;
    PreviewRenderer.PreviewHandle livePreview;
    bool showingModel;

    public bool ShowingModel => showingModel;
    public Texture FixedPortrait => fixedPortrait;
    public PreviewRenderer.PreviewHandle LivePreview => livePreview;

    public void Initialize(HeroInstance value, RawImage target, Text label)
    {
        hero = value;
        portrait = target;
        caption = label;
        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.RemoveListener(Toggle);
            button.onClick.AddListener(Toggle);
        }
        fixedPortrait = HeroCardPortraitService.GetOrCapture(hero, portrait, 320, 1f);
        ShowFront();
    }

    public void Toggle()
    {
        if (hero == null || portrait == null) return;
        if (!showingModel)
        {
            livePreview = PreviewRenderer.Instance == null ? null : PreviewRenderer.Instance.CreateHeroPreview(hero, portrait, 320, 1f,
                new Color(0.018f, 0.026f, 0.055f, 1f));
            showingModel = livePreview != null;
            if (caption != null) caption.text = hero.Stars + " • " + GameText.Get(showingModel ? "roster68.live" : "roster68.unavailable");
        }
        else ShowFront();
    }

    void ShowFront()
    {
        ReleaseLive();
        showingModel = false;
        if (fixedPortrait == null) fixedPortrait = HeroCardPortraitService.LoadCurrent(hero);
        if (portrait != null)
        {
            portrait.texture = fixedPortrait;
            portrait.color = fixedPortrait == null ? new Color(1f, 1f, 1f, 0.15f) : Color.white;
        }
        if (caption != null) caption.text = (hero == null ? "" : hero.Stars) + " • " + GameText.Get(fixedPortrait == null ? "roster68.unavailable" : "roster68.flip");
    }

    void ReleaseLive()
    {
        if (livePreview == null) return;
        PreviewRenderer.Instance?.ReleasePreview(livePreview);
        livePreview = null;
    }

    void OnDisable() => ShowFront();
    void OnDestroy() => ReleaseLive();
}
