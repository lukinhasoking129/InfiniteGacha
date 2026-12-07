using UnityEngine;

public partial class HeroPreviewPanel
{
    HeroDetailsView detailsView;
    public HeroDetailsView DetailsView => detailsView;
    public bool DetailsNavigationAllowed => !summonDetails && !readOnlyDetails;
    public bool HandleDetailsBack()
    {
        if (!Visible || UiPopupLayer.LastClosedFrame == Time.frameCount || !DetailsOwnsInput()) return false;
        if (!detailsView.Back()) Hide();
        return true;
    }
    public string DetailsRole(HeroRole role) => TranslateRole(role);
    public string DetailsTemperament(HeroTemperament temperament) => TranslateTemperament(temperament);
    void ConfigureModernDetails()
    {
        SetRect(panelRoot.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);
        foreach (Transform child in panelRoot.transform) child.gameObject.SetActive(false);
        var backdrop = panelRoot.GetComponent<UnityEngine.UI.Image>();
        if (backdrop == null) backdrop = panelRoot.AddComponent<UnityEngine.UI.Image>();
        backdrop.color = new Color(.012f, .019f, .033f, 1);
        UiPopupLayer.Install(panelRoot);
        var root = RosterUiElements.Rect("SharedHeroDetails", panelRoot.transform); RosterUiElements.Stretch(root);
        detailsView = root.gameObject.AddComponent<HeroDetailsView>();
        var font = statsText != null ? statsText.font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        detailsView.Initialize(this, font);
    }
    void OpenModernDetails(HeroInstance hero, bool readOnly)
    {
        if (hero == null || panelRoot == null) return;
        currentData = hero; readOnlyDetails = readOnly; summonDetails = false;
        UiPopupLayer.Show(panelRoot); detailsView.Show(hero, readOnly);
    }
    bool DetailsOwnsInput()
    {
        var canvas = panelRoot.GetComponent<Canvas>();
        foreach (var other in canvas.rootCanvas.GetComponentsInChildren<Canvas>())
            if (other.isActiveAndEnabled && other.overrideSorting && other.sortingOrder > canvas.sortingOrder &&
                !other.transform.IsChildOf(detailsView.transform)) return false;
        return true;
    }
}
