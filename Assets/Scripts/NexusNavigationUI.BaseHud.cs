using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    NexusBaseHudView baseHud;
    RosterUiElements hudUi;
    Text hudBuildingSummary;
    GameObject hudSecondaryActions;
    string hudContextInstance;
    public NexusBaseHudView BaseHud => baseHud;
    public void OpenHudMaterials() { Show(NexusPage.Equipment); if (CurrentPage == NexusPage.Equipment) itemCollection?.SetMaterials(true); }
    void InitializeBaseHud(Transform parent)
    {
        var rect = RosterUiElements.Rect("NexusHud", parent); RosterUiElements.Stretch(rect);
        baseHud = rect.gameObject.AddComponent<NexusBaseHudView>(); hudUi = new RosterUiElements(font, ui.gemsText.GetComponentInParent<Canvas>());
        UnityAction[] actions = { ToggleConstructionCatalog, () => Show(NexusPage.Altar), OpenSynthesisTemple,
            () => Show(NexusPage.Heroes), () => Show(NexusPage.Equipment), () => Show(NexusPage.CombatShop),
            () => Show(NexusPage.Preparation), () => Show(NexusPage.Mission) };
        baseHud.Initialize(ui, nexusWorldView, font, ui.gemsText.GetComponentInParent<Canvas>(), actions, (button,id) =>
        {
            string[] keys={"build","summon","synthesis","heroes","items","shop","prepare","tower"};
            if (id == 0) RememberTutorialShortcut(button,action:"Build",captionKey:"base96."+keys[id]);
            else if (id == 2) RememberTutorialShortcut(button,action:"Synthesis",captionKey:"base96."+keys[id]);
            else RememberTutorialShortcut(button, id == 1 ? NexusPage.Altar : id == 3 ? NexusPage.Heroes : id == 4 ? NexusPage.Equipment : id == 5 ? NexusPage.CombatShop : id == 6 ? NexusPage.Preparation : NexusPage.Mission,captionKey:"base96."+keys[id]);
        });
        baseHud.InspectBuilding += building => { if (building != null) nexusWorldView.SelectHudBuilding(building.instanceId); };
        baseHud.RefreshAccessIndicators=RefreshTutorialIndicators;
    }
    void SetBaseHudChrome(bool active)
    {
        if (ui?.gemsText == null) return;
        if (sharedNavigation != null)
        {
            ui.gemsText.gameObject.SetActive(false); title?.gameObject.SetActive(false);
            NexusCompanionUI.Instance?.EmbedInBase(true);
            var dialogue = ui.GetComponent<WorldDialogueController>(); if (dialogue != null) dialogue.EmbeddedInBase=active;
            if(ReturnHubUI.Instance!=null)ReturnHubUI.Instance.EmbeddedGoals=active;
            return;
        }
        var root = ui.gemsText.GetComponentInParent<Canvas>().transform;
        ui.gemsText.gameObject.SetActive(!active); title?.gameObject.SetActive(!active);
        var header = root.Find("GlobalHeaderPanel"); if (header != null) header.gameObject.SetActive(!active);
        NexusCompanionUI.Instance?.EmbedInBase(active);
        var stories = ui.GetComponent<WorldDialogueController>();
        if (stories != null) stories.EmbeddedInBase = active;
        if (ReturnHubUI.Instance != null) ReturnHubUI.Instance.EmbeddedGoals = active;
    }
    RectTransform HudPanel(string name, Transform parent)
    {
        var panel = hudUi.Stack(name,parent,false,18); panel.gameObject.AddComponent<SummonUiScope>(); hudUi.Plate(panel);
        NexusBaseHudView.ContextGeometry(panel,hudUi.Target,PlayerAccessibility.FontPercent);
        panel.gameObject.AddComponent<NexusHudInputShield>();panel.gameObject.AddComponent<NexusHudContextLayout>(); return panel;
    }
    Text HudHeading(RectTransform panel, string value)
    {
        var row = hudUi.Stack("ContextHeading",panel,true); hudUi.RowSize(row);
        row.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        var text = hudUi.Text("Title",row,value,hudUi.FontSize+3,true); RosterUiElements.Size(text.transform,-1,0,1);
        hudUi.Button("Close",row,"×",CloseBasePopups,hudUi.Target); return text;
    }
    void BuildHudConstructionCatalog(Transform parent)
    {
        var panel = HudPanel("ConstructionCatalog",parent); constructionCatalogPanel=panel.gameObject;
        panel.anchorMin = new Vector2(.015f,.15f); panel.anchorMax = new Vector2(GameInput.TouchMode?.55f:.40f,.88f);
        HudHeading(panel,NexusBaseHudView.T("catalog"));
        constructionCatalogScroll=hudUi.Scroll("Rows",panel,out constructionCatalogRows);
        constructionCatalogPanel.SetActive(false);
    }
    void BuildHudContextPanel(Transform parent)
    {
        var panel=HudPanel("BuildingContext",parent);baseContextPanel=panel.gameObject;
        baseContextTitle=HudHeading(panel,"");
        hudUi.Scroll("ContextScroll",panel,out var content);
        hudBuildingSummary=hudUi.Text("BuildingSnapshot",content,"",hudUi.FontSize);
        baseContextDetails=hudUi.Text("Details",content,"");baseContextDetails.gameObject.SetActive(false);
        hudUi.Button("BuildingDetails",content,NexusBaseHudView.T("details"),()=>{baseContextDetails.gameObject.SetActive(!baseContextDetails.gameObject.activeSelf);panel.GetComponent<NexusHudContextLayout>().Apply();});
        baseContextOpen=hudUi.Button("OpenFunction",panel,NexusBaseHudView.T("open"),OpenSelectedBuilding);
        baseContextUpgrade=hudUi.Button("Upgrade",panel,NexusBaseHudView.T("upgrade"),()=>{if(RequireTutorialAction("Facilities"))nexusWorldView?.UpgradeSelected();});
        baseContextCollect=hudUi.Button("Collect",panel,"",CollectOrCycleTrainingFocus);
        hudUi.Button("BuildingMoreActions",panel,NexusBaseHudView.T("moreActions"),()=>{hudSecondaryActions.SetActive(!hudSecondaryActions.activeSelf);panel.GetComponent<NexusHudContextLayout>().Apply();});
        hudSecondaryActions=hudUi.Stack("SecondaryActions",content).gameObject;
        baseContextStaff=hudUi.Button("Staff",hudSecondaryActions.transform,NexusBaseHudView.T("workers"),OpenStaffing);
        baseContextMove=hudUi.Button("Move",hudSecondaryActions.transform,NexusBaseHudView.T("move"),()=>{if(RequireTutorialAction("Facilities"))nexusWorldView?.BeginMoveSelected();});
        hudUi.Button("GroundStyle",hudSecondaryActions.transform,NexusBaseHudView.T("ground"),()=>nexusWorldView?.CycleGroundStyle());
        hudUi.Button("WallStyle",hudSecondaryActions.transform,NexusBaseHudView.T("walls"),()=>nexusWorldView?.CycleWallStyle());
        baseContextDemolish=hudUi.Button("Demolish",hudSecondaryActions.transform,NexusBaseHudView.T("demolish"),RequestDemolition);
        baseContextDemolish.GetComponent<Image>().color=new Color(.17f,.09f,.11f);
        hudSecondaryActions.SetActive(false); baseContextPanel.SetActive(false);
    }
    void RefreshHudContext(NexusBuildingState building)
    {
        if(hudBuildingSummary==null)return;
        if(hudContextInstance!=building.instanceId){hudContextInstance=building.instanceId;baseContextDetails.gameObject.SetActive(false);hudSecondaryActions.SetActive(false);}
        hudBuildingSummary.text=NexusHudProjection.Building(GameSaveService.Current,building);
        if(!baseContextUpgrade.interactable)hudBuildingSummary.text+="\n"+GameText.LocalizeLiteral(baseContextUpgrade.GetComponentInChildren<Text>().text);
        baseContextDetails.text=GameText.LocalizeLiteral(baseContextDetails.text);
        baseContextTitle.text=GameText.LocalizeLiteral(NexusBaseRules.DisplayName(building));
        baseContextUpgrade.GetComponentInChildren<Text>().text=NexusBaseHudView.T("upgrade");
        RefreshHudContextLabels();
        NexusBaseHudView.ContextGeometry((RectTransform)baseContextPanel.transform,hudUi.Target,PlayerAccessibility.FontPercent);
        baseContextPanel.GetComponent<NexusHudContextLayout>().Apply();
    }
    void BuildHudHeroCard(Transform parent)
    {
        var panel=HudPanel("HeroCard",parent);baseHeroCardPanel=panel.gameObject;
        baseHeroName=HudHeading(panel,"");hudUi.Scroll("ResidentScroll",panel,out var content);
        baseHeroSummary=hudUi.Text("Summary",content,"");hudUi.Button("Details",panel,NexusBaseHudView.T("heroDetails"),OpenSelectedBaseHero);
        baseHeroCardPanel.SetActive(false);
    }
    void BuildHudEditPanel(Transform parent)
    {
        var panel=HudPanel("EditControls",parent);baseEditPanel=panel.gameObject;
        panel.anchorMin=new Vector2(.27f,0);panel.anchorMax=new Vector2(.73f,0);panel.offsetMin=new Vector2(0,96);panel.offsetMax=new Vector2(0,96+hudUi.Target+104);
        baseEditStatus=hudUi.Text("Status",panel,"",hudUi.FontSize,true);
        var row=hudUi.Stack("EditActions",panel,true);hudUi.RowSize(row);
        hudUi.Button("Rotate",row,NexusBaseHudView.T("rotate"),()=>nexusWorldView?.RotateEditing());
        baseEditConfirm=hudUi.Button("Confirm",row,NexusBaseHudView.T("confirm"),()=>nexusWorldView?.ConfirmEditing());
        hudUi.Button("Cancel",row,NexusBaseHudView.T("cancel"),()=>nexusWorldView?.CancelEditing());baseEditPanel.SetActive(false);
    }
}
