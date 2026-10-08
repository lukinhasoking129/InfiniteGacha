using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusBaseHudView
{
    public void Layout()
    {
        if (header == null) return;
        layoutSize = ((RectTransform)transform).rect.size; observedFont = PlayerAccessibility.FontPercent; observedTouch = GameInput.TouchMode; observedScale=canvas.scaleFactor;
        bool touch = GameInput.TouchMode; float height = layoutSize.y;
        foreach(var text in GetComponentsInChildren<Text>(true))text.fontSize=Mathf.RoundToInt(20*observedFont/100f);
        identity.fontSize=Mathf.RoundToInt(24*observedFont/100f);progress.fontSize=Mathf.RoundToInt(17*observedFont/100f);
        foreach(var label in fixedLabels) label.Key.GetComponentInChildren<Text>().text=T(label.Value);
        string[] keys = { "build", "summon", "synthesis", "heroes", "items", "shop", "prepare", "tower" };
        for (int i = 0; i < 8; i++) shortcuts[i].GetComponentInChildren<Text>().text = T(keys[i]);
        RefreshAccessIndicators?.Invoke();
        float top = Mathf.Max(Target + 24, 82 * observedFont / 100f);
        top=Mathf.Max(top,LabelHeight(gold,180*observedFont/100f)+24,LabelHeight(gems,150*observedFont/100f)+24);
        float nameWidth=layoutSize.x*(touch?.625f:.655f)-40-330*observedFont/100f;
        top=Mathf.Max(top,TextHeight(identity,nameWidth)+TextHeight(progress,nameWidth)+34);
        float utilityWidth=(layoutSize.x*(touch?.335f:.305f)-32)/3;
        foreach(var button in utilities.GetComponentsInChildren<Button>())top=Mathf.Max(top,LabelHeight(button,utilityWidth)+16);
        float bottom = Target + 20;
        foreach(var button in GetComponentsInChildren<Button>(true))RosterUiElements.Size(button.transform,Target);
        RosterUiElements.Size(gold.transform,Target,180 * observedFont/100f);RosterUiElements.Size(gems.transform,Target,150 * observedFont/100f);
        Place(header, new Vector2(.015f,1), new Vector2(touch ? .64f : .67f,1), new Vector2(0,-top-12), new Vector2(0,-12));
        Place(utilities, new Vector2(touch ? .65f : .68f,1), new Vector2(.985f,1), new Vector2(0,-top-12), new Vector2(0,-12));
        var headerGroup = header.GetComponent<HorizontalLayoutGroup>(); headerGroup.spacing = 8;
        // Normal observation keeps only four/five quick destinations; the rest remain in More.
        bool tutorial = TutorialNavigationRules.Pending(GameSaveService.Current);
        int count = prefs.expanded || tutorial ? 8 : touch ? 4 : 5;
        for (int i = 0; i < 8; i++)
        {
            var button = shortcuts[prefs.shortcuts[i]]; button.transform.SetParent(i < count ? dock : menuRows, false);
            button.transform.SetSiblingIndex(i); RosterUiElements.Size(button.transform, Target, 0, 1);
        }
        more.transform.SetAsLastSibling(); more.gameObject.SetActive(count < 8);
        float width = prefs.expanded || tutorial ? .93f : touch ? .73f : .67f;
        float left = prefs.dockLeft ? .015f : (1 - width)/2;
        float cellWidth=(layoutSize.x*width-20-10*(count+(count<8?1:0)-1))/(count+(count<8?1:0));
        for(int i=0;i<count;i++)bottom=Mathf.Max(bottom,LabelHeight(shortcuts[prefs.shortcuts[i]],cellWidth)+20);
        Place(dock, new Vector2(left,0), new Vector2(left + width,0), new Vector2(0,12), new Vector2(0,12+bottom));
        Place((RectTransform)menu.transform, new Vector2(.71f,0), new Vector2(.985f,0), new Vector2(0,24+bottom), new Vector2(0,24+bottom+(Target+10)*4+24));
        float goalWidth=layoutSize.x*(touch?.295f:.22f)-20;
        float goalHeight = (prefs.showObjectives?LabelHeight(goals.Find("BaseObjectives").GetComponent<Button>(),goalWidth)+20:0)+(prefs.showActivities?Target+10:0);
        Place(goals, new Vector2(.015f,1), new Vector2(touch ? .31f : .235f,1), new Vector2(0,-top-24-goalHeight), new Vector2(0,-top-24));
        goals.gameObject.SetActive(!Reduced && (prefs.showObjectives || prefs.showActivities));
        goals.Find("BaseObjectives").gameObject.SetActive(prefs.showObjectives);
        goals.Find("BaseActivities").gameObject.SetActive(prefs.showActivities);
        cameraTools.Find("BaseObserve").GetComponentInChildren<Text>().text=T(Reduced?"restoreHud":"observe");
        float cameraCell=Target;
        foreach(var button in cameraTools.GetComponentsInChildren<Button>())
        {
            var caption=button.GetComponentInChildren<Text>();
            cameraCell=Mathf.Max(cameraCell,caption.cachedTextGeneratorForLayout.GetPreferredWidth(caption.text,caption.GetGenerationSettings(new Vector2(10000,10000)))/caption.pixelsPerUnit+20);
        }
        float cameraWidth=Mathf.Clamp((cameraCell*4+40)/layoutSize.x,touch?.345f:.275f,.60f);
        float cameraHeight=Target;foreach(var button in cameraTools.GetComponentsInChildren<Button>())cameraHeight=Mathf.Max(cameraHeight,LabelHeight(button,(layoutSize.x*cameraWidth-40)/4));
        Place(cameraTools, new Vector2(.015f,0), new Vector2(.015f+cameraWidth,0), new Vector2(0,bottom+24), new Vector2(0,bottom+cameraHeight+40));
        float feedbackHeight=Mathf.Max(Target,TextHeight(feedback,layoutSize.x*.41f-Target-48))+24;
        Place((RectTransform)notice.transform, new Vector2(.29f,.72f), new Vector2(.70f,.72f), Vector2.zero, new Vector2(0,feedbackHeight));
        header.gameObject.SetActive(!Reduced); dock.gameObject.SetActive(!Reduced); utilities.gameObject.SetActive(owner?.Expedition?.ArenaOpen != true);
    }
    float LabelHeight(Button button,float width)
    {
        var text=button.GetComponentInChildren<Text>();var sizer=button.GetComponent<RosterButtonLabelSizer>();
        return Mathf.Max(Target,text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(new Vector2(Mathf.Max(1,width-sizer.HorizontalInset),10000)))/text.pixelsPerUnit+sizer.VerticalInset);
    }
    static float TextHeight(Text text,float width)=>text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(new Vector2(Mathf.Max(1,width),10000)))/text.pixelsPerUnit;
    static void Place(RectTransform rect, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
    { rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = offsetMin; rect.offsetMax = offsetMax; }
    public static void ContextGeometry(RectTransform rect, float target, int fontPercent)
    {
        bool touch = GameInput.TouchMode; float fraction = touch ? .38f : .29f;
        Place(rect, new Vector2(1-fraction,.14f), new Vector2(.985f,.82f), Vector2.zero, Vector2.zero);
    }
}
