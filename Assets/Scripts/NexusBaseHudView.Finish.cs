using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public sealed partial class NexusBaseHudView
{
    Texture2D guideSnapshot;
    RawImage guideImage;
    bool guideCapturePending;
    void ApplyHudFinish()
    {
        header.GetComponent<Image>().color = new Color(.014f,.027f,.045f,.90f);
        dock.GetComponent<Image>().color = new Color(.014f,.025f,.043f,.94f);
        utilities.GetComponent<Image>().color = Color.clear;
        goals.GetComponent<Image>().color = new Color(.018f,.038f,.058f,.89f);
        cameraTools.GetComponent<Image>().color = new Color(.014f,.025f,.043f,.88f);
        menu.GetComponent<Image>().color = new Color(.014f,.027f,.045f,.98f);
        foreach (var button in utilities.GetComponentsInChildren<Button>()) button.GetComponent<Image>().color = new Color(.08f,.12f,.17f,.55f);
        foreach (var button in goals.GetComponentsInChildren<Button>()) button.GetComponent<Image>().color = Color.clear;
        foreach (var button in cameraTools.GetComponentsInChildren<Button>()) button.GetComponent<Image>().color = new Color(.04f,.075f,.105f,.8f);
        gold.GetComponent<Image>().color = new Color(.11f,.10f,.07f,.8f);
        gems.GetComponent<Image>().color = new Color(.045f,.10f,.14f,.8f);
        AddGlyph(gold,8,new Color(.91f,.74f,.38f)); AddGlyph(gems,9,new Color(.50f,.84f,.95f));
        foreach (var shortcut in shortcuts) shortcut.GetComponent<Image>().color = new Color(.038f,.063f,.085f,.72f);
        shortcuts[1].GetComponent<Image>().color = new Color(.18f,.135f,.085f,.95f);
        shortcuts[7].GetComponent<Image>().color = new Color(.085f,.24f,.31f,.98f);
        AddGlyph(stories,10,new Color(.67f,.82f,.88f));
        var guide = utilities.Find("PersistentGuide").GetComponent<Button>();
        var portrait = RosterUiElements.Rect("GuidePortrait",guide.transform);
        portrait.anchorMin = portrait.anchorMax = new Vector2(0,.5f); portrait.anchoredPosition = new Vector2(27,0); portrait.sizeDelta = new Vector2(38,38);
        guideImage = portrait.gameObject.AddComponent<RawImage>(); guideImage.raycastTarget = false;
        guide.GetComponentInChildren<Text>().rectTransform.offsetMin = new Vector2(49,8);
        guide.GetComponent<RosterButtonLabelSizer>().HorizontalInset = 58;
        // Only a one-off original preview photograph, not another persistent HUD camera/RT.
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) portrait.gameObject.SetActive(false);
        EnsureGuideSnapshot();
    }
    void EnsureGuideSnapshot()
    {
        if (!isActiveAndEnabled || guideImage == null || guideSnapshot != null || guideCapturePending || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
        guideCapturePending = true; StartCoroutine(CaptureGuide());
    }
    static void AddGlyph(Button button,int code,Color tint)
    {
        var rect = RosterUiElements.Rect("HudGlyph",button.transform);
        rect.anchorMin = rect.anchorMax = new Vector2(0,.5f); rect.anchoredPosition = new Vector2(23,0); rect.sizeDelta = new Vector2(26,26);
        var graphic = rect.gameObject.AddComponent<NexusHudGlyph>(); graphic.Code = code; graphic.color = tint; graphic.raycastTarget = false;
        button.GetComponentInChildren<Text>().rectTransform.offsetMin = new Vector2(42,8);
        button.GetComponent<RosterButtonLabelSizer>().HorizontalInset = 50;
    }
    IEnumerator CaptureGuide()
    {
        yield return null;
        guideCapturePending = false;
        if (PreviewRenderer.Instance == null || guideImage == null) yield break;
        var handle = PreviewRenderer.Instance.CreateIselPreview(guideImage,128);
        if (handle == null) { guideImage.gameObject.SetActive(false); yield break; }
        var previous = RenderTexture.active;
        try
        {
            handle.cam.Render(); RenderTexture.active = handle.rt;
            guideSnapshot = new Texture2D(128,128,TextureFormat.RGB24,false) { name = "NexusGuideSnapshot" };
            guideSnapshot.ReadPixels(new Rect(0,0,128,128),0,0); guideSnapshot.Apply(false,true);
        }
        finally { RenderTexture.active = previous; PreviewRenderer.Instance.ReleasePreview(handle); }
        guideImage.texture = guideSnapshot;
    }
}
