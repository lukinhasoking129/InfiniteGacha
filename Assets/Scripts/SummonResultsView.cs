using System.Text;
using UnityEngine;
using UnityEngine.UI;

/// Owns the results hierarchy. No layout, mask or scrollbar is inherited from
/// the legacy scene. This same view is used by the Play Mode smoke checks.
public sealed class SummonResultsView : MonoBehaviour
{
    public ScrollRect Scroll { get; private set; }
    public RectTransform Content { get; private set; }
    public GridLayoutGroup Grid { get; private set; }
    public Text EmptyLabel { get; private set; }
    private float lastWidth = -1f;
    private int lastCount = -1;

    public int CardCount => Content == null ? 0 : Content.GetComponentsInChildren<ResultSlot>().Length;

    public static SummonResultsView Create(Transform parent, Font font)
    {
        var area = NewRect("SummonResultsArea_v050", parent);
        Stretch(area, new Vector2(0.055f, 0.19f), new Vector2(0.945f, 0.72f));
        area.gameObject.AddComponent<Image>().color = new Color(0.025f, 0.040f, 0.070f, 1f);
        var view = area.gameObject.AddComponent<SummonResultsView>();

        var scrollRoot = NewRect("Scroll", area);
        Stretch(scrollRoot, new Vector2(0.018f, 0.035f), new Vector2(0.982f, 0.965f));
        scrollRoot.gameObject.AddComponent<Image>().color = new Color(0.018f, 0.030f, 0.052f, 1f);
        view.Scroll = scrollRoot.gameObject.AddComponent<ScrollRect>();
        view.Scroll.horizontal = false;
        view.Scroll.vertical = true;
        view.Scroll.movementType = ScrollRect.MovementType.Clamped;
        view.Scroll.scrollSensitivity = 40f;
        // Do not assign the scene's AutoHideAndExpandViewport scrollbars.
        view.Scroll.horizontalScrollbar = null;
        view.Scroll.verticalScrollbar = null;
        view.Scroll.horizontalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
        view.Scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;

        var viewport = NewRect("Viewport", scrollRoot);
        Stretch(viewport, Vector2.zero, Vector2.one);
        // RectMask2D clips geometry, independently of any Image's alpha/stencil.
        viewport.gameObject.AddComponent<RectMask2D>();
        viewport.gameObject.AddComponent<Image>().color = Color.clear;
        view.Scroll.viewport = viewport;

        view.Content = NewRect("Content", viewport);
        Stretch(view.Content, new Vector2(0f, 1f), new Vector2(1f, 1f));
        view.Content.pivot = new Vector2(0.5f, 1f);
        view.Grid = view.Content.gameObject.AddComponent<GridLayoutGroup>();
        view.Grid.padding = new RectOffset(16, 16, 16, 16);
        view.Grid.spacing = new Vector2(16f, 16f);
        view.Grid.cellSize = new Vector2(200f, 220f);
        view.Grid.childAlignment = TextAnchor.UpperCenter;
        view.Grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        view.Grid.constraintCount = 3;
        var fitter = view.Content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        view.Scroll.content = view.Content;

        var emptyRect = NewRect("EmptyResultsMessage", area);
        Stretch(emptyRect, new Vector2(0.08f, 0.3f), new Vector2(0.92f, 0.7f));
        view.EmptyLabel = emptyRect.gameObject.AddComponent<Text>();
        view.EmptyLabel.font = font;
        view.EmptyLabel.text = "ISEL AGUARDA SUA ORDEM\nEscolha uma invocação para revelar novos heróis.";
        view.EmptyLabel.fontSize = 18;
        view.EmptyLabel.alignment = TextAnchor.MiddleCenter;
        view.EmptyLabel.color = new Color(0.65f, 0.76f, 0.87f, 1f);
        view.EmptyLabel.raycastTarget = false;
        return view;
    }

    public void Refresh(bool resetScroll)
    {
        if (Scroll == null || Content == null) return;
        Canvas.ForceUpdateCanvases();
        float available = Mathf.Max(1f, Scroll.viewport.rect.width - Grid.padding.horizontal);
        int count = CardCount;
        int columns = Mathf.Clamp(Mathf.FloorToInt((available + Grid.spacing.x) / (200f + Grid.spacing.x)), 1, 3);
        Grid.constraintCount = Mathf.Min(columns, Mathf.Max(1, count));
        Grid.cellSize = new Vector2(Mathf.Min(200f, available), 220f);
        LayoutRebuilder.ForceRebuildLayoutImmediate(Content);
        if (resetScroll)
        {
            Scroll.StopMovement();
            Scroll.verticalNormalizedPosition = 1f;
        }
        EmptyLabel.gameObject.SetActive(count == 0);
        lastWidth = Scroll.viewport.rect.width;
        lastCount = count;
    }

    void LateUpdate()
    {
        if (Scroll != null && (Mathf.Abs(lastWidth - Scroll.viewport.rect.width) > 0.5f || lastCount != CardCount))
            Refresh(false);
    }

    public string Describe()
    {
        var report = new StringBuilder();
        report.AppendLine($"Resultados: cards ativos={CardCount}, filhos={Content.childCount}");
        report.AppendLine($"Viewport: {Scroll.viewport.rect}, escala={Scroll.viewport.lossyScale}, ativo={Scroll.viewport.gameObject.activeInHierarchy}");
        report.AppendLine($"Content: {Content.rect}, posição={Content.anchoredPosition}, colunas={Grid.constraintCount}");
        foreach (ResultSlot slot in Content.GetComponentsInChildren<ResultSlot>(true))
        {
            RectTransform rect = slot.transform as RectTransform;
            report.AppendLine($"Card {slot.name}: ativo={slot.gameObject.activeInHierarchy}, rect={rect.rect}, pos={rect.anchoredPosition}, escala={rect.lossyScale}");
            report.AppendLine($"  nome={slot.nameText?.text}, textura={slot.previewRaw?.texture != null}, preview={slot.previewRaw?.rectTransform.rect}");
            report.AppendLine($"  texto: fonte={slot.nameText?.font?.name}, alpha={slot.nameText?.color.a}, cull={slot.nameText?.canvasRenderer.cull}; preview cull={slot.previewRaw?.canvasRenderer.cull}");
        }
        return report.ToString();
    }

    static RectTransform NewRect(string objectName, Transform parent)
    {
        var go = new GameObject(objectName, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    public static void Stretch(RectTransform rect, Vector2 min, Vector2 max)
    {
        rect.localRotation = Quaternion.identity;
        rect.localScale = Vector3.one;
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Vector3 position = rect.anchoredPosition3D;
        position.z = 0f;
        rect.anchoredPosition3D = position;
    }
}
