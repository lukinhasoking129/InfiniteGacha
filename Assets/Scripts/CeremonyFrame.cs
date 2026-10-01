using System;
using UnityEngine;
using UnityEngine.UI;

/// Shared hero/item ceremony shell, timing and summary layout. Presentation only.
public sealed class CeremonyFrame
{
    public GameObject Root { get; private set; }
    public RectTransform Safe, Stage;
    public Text Heading, Subtitle, Position;
    public Button Next, Skip, Repeat;
    public SummonPortalGraphic Portal;

    public static float Duration(int grade, bool equipment, bool reduced)
        => reduced ? (equipment ? 1.05f : 1.3f) : equipment ? 1.45f + Mathf.Clamp(grade, 1, 7) * .23f : 2.2f + Mathf.Clamp(grade, 1, 7) * .48f;
    public static float RevealPoint(int grade, bool reduced) => reduced ? .4f : .43f + Mathf.Clamp(grade, 1, 7) * .03f;

    public static CeremonyFrame Create(Canvas canvas, string name, Action next, Action skip)
    {
        var f = new CeremonyFrame { Root = SummonUiElements.Modal(name, canvas) };
        f.Safe = SummonUiElements.Rect("SafeContent", f.Root.transform, Vector2.zero, Vector2.one);
        f.Safe.gameObject.AddComponent<SafeAreaInset>();
        var rail = SummonUiElements.Plate("CeremonyRail", f.Safe, new Vector2(.04f, .875f), new Vector2(.96f, .98f), new Color(.018f, .03f, .06f));
        SummonUiElements.Plate("Accent", rail.transform, new Vector2(0, 0), new Vector2(1, .025f), new Color(.30f, .66f, .76f));
        f.Heading = SummonUiElements.Label("CeremonyHeading", f.Safe, new Vector2(.06f, .89f), new Vector2(.76f, .97f), "", 36);
        f.Subtitle = SummonUiElements.Label("CeremonySubtitle", f.Safe, new Vector2(.1f, .135f), new Vector2(.9f, .205f), "", 24);
        f.Position = SummonUiElements.Label("CeremonyPosition", f.Safe, new Vector2(.02f, .027f), new Vector2(.14f, .105f), "", 19);
        f.Stage = SummonUiElements.Rect("Stage", f.Safe, new Vector2(.20f, .22f), new Vector2(.80f, .85f));
        f.Portal = SummonUiElements.Rect("Portal", f.Stage, Vector2.zero, Vector2.one).gameObject.AddComponent<SummonPortalGraphic>();
        f.Portal.raycastTarget = false;
        f.Next = SummonUiElements.Button("NextReveal", f.Safe, new Vector2(.75f, .025f), new Vector2(.96f, .11f), GameText.Get("summon.ceremony.reveal"), () => next());
        f.Skip = SummonUiElements.Button("SkipAll", f.Safe, new Vector2(.80f, .89f), new Vector2(.96f, .97f), GameText.Get("summon.ceremony.skip"), () => skip());
        return f;
    }

    public void Animate(float seconds, float progress, int grade)
    {
        Portal.Animate(seconds);
        float strength = PlayerAccessibility.ReduceMotion ? 1 : Mathf.Lerp(.6f, 1.1f, Mathf.SmoothStep(0, 1, progress));
        Portal.transform.localScale = Vector3.one * strength;
        // No full-screen flash: concentrated, bounded energy around the reveal.
        if (!PlayerAccessibility.ReduceMotion && progress > RevealPoint(grade, false))
            Portal.transform.localScale *= 1 + .04f * Mathf.Sin(Mathf.Clamp01((progress - RevealPoint(grade, false)) * 5) * Mathf.PI);
    }
    public void Complete(Action repeat)
    {
        Skip.gameObject.SetActive(false);
        Next.GetComponentInChildren<Text>().text = GameText.Get("summon.ceremony.done");
        if (repeat != null) Repeat = SummonUiElements.Button("SummonAgain", Safe, new Vector2(.45f, .025f), new Vector2(.73f, .11f), GameText.Get("summon.ceremony.again"), () => repeat());
    }
    public RectTransform SummaryRow(out ScrollRect scroll, bool single=false)
    {
        RectTransform row = SummonUiElements.Rect("ResultsRow", Safe, new Vector2(.04f, .23f), new Vector2(.96f, .84f));
        scroll = row.gameObject.AddComponent<ScrollRect>(); scroll.horizontal = !single; scroll.vertical = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        RectTransform viewport = SummonUiElements.Rect("Viewport", row, Vector2.zero, Vector2.one);
        viewport.gameObject.AddComponent<RectMask2D>(); viewport.gameObject.AddComponent<Image>().color = Color.clear;
        RectTransform content = SummonUiElements.Rect("Cards", viewport, Vector2.zero, new Vector2(0, 1)); content.pivot = new Vector2(0, .5f);
        if(single){content.anchorMin=new Vector2(.5f,0);content.anchorMax=new Vector2(.5f,1);content.pivot=new Vector2(.5f,.5f);}
        var layout = content.gameObject.AddComponent<HorizontalLayoutGroup>(); layout.spacing = 20; layout.padding = new RectOffset(12, 12, 12, 12);
        layout.childControlWidth = layout.childControlHeight = true; layout.childForceExpandWidth = false; layout.childForceExpandHeight = true;
        content.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.viewport = viewport; scroll.content = content;
        return content;
    }
    public void FocusButton(ScrollRect scroll, int best)
    {
        SummonUiElements.Button("FocusBest", Safe, new Vector2(.16f, .025f), new Vector2(.43f, .11f), GameText.Get("summon.ceremony.best"), () =>
        {
            if(scroll.content.childCount<2)return;
            Canvas.ForceUpdateCanvases();
            float max = Mathf.Max(1, scroll.content.rect.width - scroll.viewport.rect.width);
            var selected = scroll.content.GetChild(best) as RectTransform;
            scroll.horizontalNormalizedPosition = Mathf.Clamp01((selected.anchoredPosition.x - scroll.viewport.rect.width * .5f) / max);
        });
    }
    public void Close()
    { if (Root != null) { Root.SetActive(false); UnityEngine.Object.Destroy(Root); Root = null; } }
}
