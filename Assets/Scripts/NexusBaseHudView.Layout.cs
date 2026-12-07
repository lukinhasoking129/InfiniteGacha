using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusBaseHudView
{
    public void Layout()
    {
        if (header == null) return;
        layoutSize = ((RectTransform)transform).rect.size; observedFont = PlayerAccessibility.FontPercent;
        observedTouch = GameInput.TouchMode; observedScale = canvas.scaleFactor;
        float scale = observedFont / 100f;
        foreach (var text in GetComponentsInChildren<Text>(true)) text.fontSize = Mathf.RoundToInt(20 * scale);
        identity.fontSize = Mathf.RoundToInt(24 * scale); progress.fontSize = Mathf.RoundToInt(17 * scale);
        progress.color = new Color(.67f,.78f,.85f);
        foreach (var label in fixedLabels) label.Key.GetComponentInChildren<Text>().text = T(label.Value);
        if (menuRows.Find("BaseTeams") != null) menuRows.Find("BaseTeams").GetComponentInChildren<Text>().text = TeamPreparationView.T("teamsTitle");
        string[] keys = { "build", "summon", "synthesis", "heroes", "items", "shop", "prepare", "tower" };
        for (int i = 0; i < 8; i++) shortcuts[i].GetComponentInChildren<Text>().text = T(keys[i]);
        RefreshAccessIndicators?.Invoke();
        foreach (var button in GetComponentsInChildren<Button>(true)) RosterUiElements.Size(button.transform, Target);
        // One header. Narrow screens/large text get a second utility row, never crushed labels.
        float utilityWidth = Mathf.Max(330 * scale, Target * 3 + 32);
        float goldWidth = Mathf.Max(176 * scale, Target), gemsWidth = Mathf.Max(150 * scale, Target);
        RosterUiElements.Size(gold.transform, Target, goldWidth); RosterUiElements.Size(gems.transform, Target, gemsWidth);
        RosterUiElements.Size(utilities, Target, utilityWidth);
        float nameWidth = layoutSize.x * .97f - utilityWidth - goldWidth - gemsWidth - 76;
        bool twoRows = nameWidth < 360 * scale;
        utilities.SetParent(twoRows ? transform : header, false);
        if (twoRows) RosterUiElements.Size(utilities, Target, -1);
        float identityWidth = Mathf.Max(120, nameWidth + (twoRows ? utilityWidth : 0));
        float identityHeight = Mathf.Max(identity.fontSize * 1.5f, TextHeight(identity, identityWidth));
        float progressHeight = Mathf.Max(progress.fontSize * 1.5f, TextHeight(progress, identityWidth));
        // Text's initial LayoutElement is not automatically resized when accessibility changes.
        RosterUiElements.Size(identity.transform, identityHeight); RosterUiElements.Size(progress.transform, progressHeight);
        float top = Mathf.Max(Target + 24, identityHeight + progressHeight + 34);
        top = Mathf.Max(top, LabelHeight(gold,goldWidth) + 24, LabelHeight(gems,gemsWidth) + 24);
        foreach (var button in utilities.GetComponentsInChildren<Button>()) top = Mathf.Max(top, LabelHeight(button,(utilityWidth-32)/3) + 24);
        Place(header,new Vector2(.015f,1),new Vector2(.985f,1),new Vector2(0,-top-12),new Vector2(0,-12));
        if (twoRows) Place(utilities,new Vector2(.59f,1),new Vector2(.985f,1),new Vector2(0,-top-Target-28),new Vector2(0,-top-20));
        header.GetComponent<HorizontalLayoutGroup>().spacing = 8;
        bool tutorial = TutorialNavigationRules.Pending(GameSaveService.Current);
        int count = prefs.expanded || tutorial ? 8 : observedTouch ? 4 : 5;
        for (int i = 0; i < 8; i++)
        {
            var button = shortcuts[prefs.shortcuts[i]]; button.transform.SetParent(i < count ? dock : menuRows, false);
            button.transform.SetSiblingIndex(i); RosterUiElements.Size(button.transform,Target,0,1);
        }
        stories.transform.SetAsLastSibling(); more.transform.SetAsLastSibling(); more.gameObject.SetActive(true);
        float width = count == 8 ? .97f : observedTouch ? .74f : .68f;
        float left = prefs.dockLeft ? .015f : (1-width)/2;
        float cell = (layoutSize.x*width-24-8*count)/(count+1);
        float bottom = Target+20;
        for (int i=0; i<count; i++) bottom = Mathf.Max(bottom,LabelHeight(shortcuts[prefs.shortcuts[i]],cell)+20);
        bottom = Mathf.Max(bottom,LabelHeight(more,cell)+20);
        Place(dock,new Vector2(left,0),new Vector2(left+width,0),new Vector2(0,12),new Vector2(0,12+bottom));
        float menuHeight = 24;
        foreach (var button in menuRows.GetComponentsInChildren<Button>(true))
            if (button.gameObject.activeSelf) menuHeight += LabelHeight(button,layoutSize.x*.285f-24)+10;
        Place(menuRows,new Vector2(.70f,0),new Vector2(.985f,0),new Vector2(0,bottom+24),new Vector2(0,bottom+24+menuHeight));
        float goalWidth = Mathf.Min(layoutSize.x*.33f,440*scale);
        float goalHeight = (prefs.showObjectives ? LabelHeight(goals.Find("BaseObjectives").GetComponent<Button>(),goalWidth-20)+20 : 0)+(prefs.showActivities ? Target+10 : 0);
        Place(goals,new Vector2(.015f,1),new Vector2(.015f+goalWidth/layoutSize.x,1),new Vector2(0,-top-24-goalHeight),new Vector2(0,-top-24));
        goals.gameObject.SetActive(!Reduced && (prefs.showObjectives || prefs.showActivities));
        goals.Find("BaseObjectives").gameObject.SetActive(prefs.showObjectives); goals.Find("BaseActivities").gameObject.SetActive(prefs.showActivities);
        // Rotation/reset/zoom/pan are consolidated in the camera panel.
        cameraTools.Find("BaseRotateCamera").gameObject.SetActive(false); cameraTools.Find("BaseResetCamera").gameObject.SetActive(false);
        cameraTools.Find("BaseObserve").GetComponentInChildren<Text>().text = T(Reduced ? "restoreHud" : "observe");
        cameraTools.Find("BaseObserve").SetAsLastSibling();
        float cameraWidth = Mathf.Min(layoutSize.x*.45f, Mathf.Max(320*scale,Target*2+32));
        float cameraHeight = Target;
        foreach (var button in cameraTools.GetComponentsInChildren<Button>()) cameraHeight = Mathf.Max(cameraHeight,LabelHeight(button,(cameraWidth-32)/2));
        Place(cameraTools,new Vector2(.015f,0),new Vector2(.015f+cameraWidth/layoutSize.x,0),new Vector2(0,bottom+24),new Vector2(0,bottom+cameraHeight+40));
        float feedbackHeight = Mathf.Max(Target,TextHeight(feedback,layoutSize.x*.41f-Target-48))+24;
        Place((RectTransform)notice.transform,new Vector2(.29f,.72f),new Vector2(.70f,.72f),Vector2.zero,new Vector2(0,feedbackHeight));
        header.gameObject.SetActive(!Reduced); dock.gameObject.SetActive(!Reduced);
        utilities.gameObject.SetActive(!Reduced && owner?.Expedition?.ArenaOpen != true);
        ApplySharedChrome();
        LayoutNavigationPolish();
    }
    float LabelHeight(Button button,float width)
    {
        var text = button.GetComponentInChildren<Text>(); var sizer = button.GetComponent<RosterButtonLabelSizer>();
        return Mathf.Max(Target,text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(new Vector2(Mathf.Max(1,width-sizer.HorizontalInset),10000)))/text.pixelsPerUnit+sizer.VerticalInset);
    }
    static float TextHeight(Text text,float width) => text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(new Vector2(Mathf.Max(1,width),10000)))/text.pixelsPerUnit;
    static void Place(RectTransform rect,Vector2 min,Vector2 max,Vector2 offsetMin,Vector2 offsetMax)
    { rect.anchorMin=min; rect.anchorMax=max; rect.offsetMin=offsetMin; rect.offsetMax=offsetMax; }
    public static void ContextGeometry(RectTransform rect,float target,int fontPercent)
    { Place(rect,new Vector2(GameInput.TouchMode ? .62f : .71f,.14f),new Vector2(.985f,.82f),Vector2.zero,Vector2.zero); }
}
