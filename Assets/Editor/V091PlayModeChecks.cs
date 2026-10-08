using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[InitializeOnLoad]
public static partial class V091PlayModeChecks
{
    const string Flag="V091.Active",Graphics="V091.Graphics";
    static bool started,finished;static int checks,code;static double deadline;static string failure,folder;
    static V091PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunHeadlessBatch()=>Begin(false);
    public static void RunBatch()=>Begin(true);
    public static void RunPolishHeadlessBatch(){SessionState.SetString("V091.Version","0.91.1");Begin(false);}
    public static void RunPolishBatch(){SessionState.SetString("V091.Version","0.91.1");Begin(true);}
    static void Begin(bool graphics)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation save required");
        SessionState.SetBool(Flag,true);SessionState.SetBool(Graphics,graphics);
        SessionState.SetString("V091.Folder","Docs/"+SessionState.GetString("V091.Version","0.91.0")+"/"+(graphics ? "UI-" : "PlayMode-")+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=finished=false;checks=code=0;failure=null;folder=SessionState.GetString("V091.Folder","");deadline=EditorApplication.timeSinceStartup+300;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string value,string trace,LogType type){if(!finished && (type==LogType.Error || type==LogType.Exception))failure=value;}
    static void Check(bool value,string why){checks++;if(!value)throw new InvalidOperationException(why);}
    static void Tick()
    {
        if(finished && !EditorApplication.isPlaying)
        {SessionState.EraseBool(Flag);SessionState.EraseBool(Graphics);SessionState.EraseString("V091.Version");EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(code);return;}
        if(failure!=null || EditorApplication.timeSinceStartup>deadline){Finish(false,failure??"Timeout");return;}
        if(started || !EditorApplication.isPlaying)return;
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();if(ui?.NavigationUI==null || ui.StartupUI==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while(!finished)
        {
            bool more;object value=null;
            try{more=run.MoveNext();if(more)value=run.Current;}catch(Exception e){Finish(false,e.ToString());yield break;}
            if(!more){Finish(true,"Real roster controls, mouse/touch, preferences, selection/scroll, all duties/races, pooled 10/50/200/500 fixtures. Device validation not implied.");yield break;}
            yield return value;
        }
    }
    static void InstallFixture(GachaUI ui,int count)
    {
        var save=GameSaveService.Current;var fixture=V091DomainChecks.Fixture(count);
        // Upgrade legacy records before installing deliberate UI coverage roles.
        // Mark the explicit race as migrated so Party.Initialize/Save.Upgrade do
        // not reroll this isolated all-races fixture through legacy AssignRace.
        foreach(var hero in fixture.heroes){var duty=hero.squadDuty;HeroIdentityRules.UpgradeHero(hero);hero.squadDuty=duty;hero.raceVersion=WorldGenerationRules.CurrentProfileVersion;}
        save.heroes.Clear();save.heroes.AddRange(fixture.heroes);save.partyPresets=fixture.partyPresets;save.partyHeroIds=fixture.partyHeroIds;save.activePartyIndex=0;
        save.tutorialCompleted=true;save.ftue=null;save.story=null;save.returnLoop=null;save.activeMission=null;save.missionReturnSummaries=null;
        ui.Party.Initialize(ui.inventory);ui.StartupUI.DismissForAutomatedTest();ui.inventory.NotifyProgressChanged();
        foreach(var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>())world.enabled=false;
    }
    static IEnumerator Run(GachaUI ui)
    {
        InstallFixture(ui,50);GameText.SetLocale("pt-BR",false);ui.NavigationUI.Show(NexusPage.Heroes);yield return null;yield return null;yield return null;
        var view=ui.NavigationUI.HeroCollection;Check(view!=null,"New collection not integrated");view.Preferences.RestoreDefault();view.RefreshData();yield return null;
        int rng=GameSaveService.Current.randomState;Check(view.Results.Count==50,"Collection lost living heroes");Check(view.ActiveCardCount>0 && view.ActiveCardCount<50,"Collection not virtualized");
        Check(view.TeamLabel(0).Contains("Aurora") && view.TeamLabel(1).Contains("Horizonte"),"Team names absent");checks+=V0911PlayModeChecks.ValidateLayout(view);Capture(ui,"Collection");
        foreach(HeroSquadDuty duty in Enum.GetValues(typeof(HeroSquadDuty)))
        {
            Click("RosterFilters",-1);yield return null;Click("FilterRole",0);yield return null;Click("Choice_"+(int)duty,0);yield return null;Click("CloseRosterDialog",-1);yield return null;
            Check(view.Results.Count>0 && view.Results.All(h=>h.squadDuty==duty && ui.Party.TeamForHero(h.instanceId)>=0),"UI duty selection "+duty+" filter="+view.Preferences.filter.duty+" count="+view.Results.Count+" results="+string.Join(",",view.Results.Select(h=>h.instanceId+":"+h.squadDuty+":"+ui.Party.TeamForHero(h.instanceId))));Capture(ui,"Duty-"+duty);
        }
        Click("ClearRosterFilters",0);yield return null;
        foreach(HeroRace race in Enum.GetValues(typeof(HeroRace)))
        {
            Click("RosterFilters",-1);yield return null;Click("FilterRace",0);yield return null;Click("Choice_"+(int)race,0);yield return null;Click("CloseRosterDialog",-1);yield return null;
            Check(view.Results.Count>0 && view.Results.All(h=>h.race==race),"UI race selection "+race+" filter="+JsonUtility.ToJson(view.Preferences.filter)+" count="+view.Results.Count+" roster="+string.Join(",",GameSaveService.Current.heroes.Select(h=>h.instanceId+":"+h.race+":"+h.isAlive))+" results="+string.Join(",",view.Results.Select(h=>h.instanceId+":"+h.race)));
        }
        Click("ClearRosterFilters",0);yield return null;Click("RosterScope3",0);yield return null;
        Check(view.Results.All(h=>h.isFavorite),"Favorites shortcut");Capture(ui,"Favorites");Click("RosterScope0",-1);yield return null;
        var search=GameObject.Find("Search").GetComponent<InputField>();search.text="alvaro";yield return null;Check(view.Results.Count==1 && view.Results[0].displayName=="Álvaro","UI accented search");
        search.text="missing91";yield return null;Check(view.Results.Count==0 && GameObject.Find("EmptyCollection")!=null,"Missing empty search help");Click("ClearRosterFilters",0);yield return null;
        var hero=GameSaveService.Current.heroes[0];view.Select(hero);yield return null;Check(view.Selected==hero,"Selection missing");Capture(ui,"Selected");
        var rosterLayout=view.GetComponentsInChildren<RectTransform>().First(r=>r.name=="HeroCollectionLayout");
        if(!HeroRosterLayout.UseDrawer(rosterLayout.rect.width,21,GameInput.TouchMode))
        {
            Click("ToggleRosterSummary",0);yield return null;Check(view.Preferences.collapseSummary,"Summary does not collapse");
            view.Select(hero);yield return null;Check(GameObject.Find("SelectedHeroDrawer")==null,"Collapsed PC summary opens intrusive modal");
            Click("ToggleRosterSummary",0);yield return null;Check(!view.Preferences.collapseSummary,"Summary does not restore");
        }
        Click("ManageSelectedHero",0);yield return null;Check(GameObject.Find("HeroManagementActions")!=null,"Management is not reachable");
        Click("LeaderSuggestion",0);yield return null;Check(GameObject.Find("PreparationSuggestionModal")!=null,"Leader suggestion not visible from collection");Click("ClosePreparationSuggestion",-1);yield return null;
        bool wasFavorite=hero.isFavorite;Click("Favorite",-1);yield return null;Check(hero.isFavorite!=wasFavorite,"Favorite action lost");
        Click("SetHeroDuty",0);yield return null;Click("Choice_"+(int)HeroSquadDuty.Ranged,0);yield return null;Check(hero.squadDuty==HeroSquadDuty.Ranged,"Manual duty action");
        var next=GameSaveService.Current.heroes[1];view.Select(next);yield return null;Click("MakeHeroLeader",-1);yield return null;Check(ui.Party.MemberAt(0)==next,"Leader action");
        var scroll=view.CollectionScroll;scroll.verticalNormalizedPosition=.45f;yield return null;float position=scroll.content.anchoredPosition.y;
        Click("OpenFullHeroDetails",0);yield return null;Check(HeroPreviewPanel.Instance.Visible,"Full sheet missing");Capture(ui,"Details");HeroPreviewPanel.Instance.Hide();yield return null;
        Check(view.Selected==next && Mathf.Abs(position-scroll.content.anchoredPosition.y)<2,"Sheet loses scroll/selection");
        Click("RosterViewOptions",0);yield return null;Click("ViewList",0);yield return null;Click("CloseRosterDialog",-1);yield return null;
        Check(view.Preferences.compact,"Compact list not applied");Capture(ui,"Compact");
        Click("RosterViewOptions",-1);yield return null;GameObject.Find("SavedViewName").GetComponent<InputField>().text="QA Favoritos";Click("SaveRosterView",0);yield return null;
        Check(view.Preferences.savedViews.Any(v=>v.name=="QA Favoritos"),"Named view missing");Capture(ui,"Personalization");Click("RestoreRosterDefault",0);yield return null;
        GameInput.ForceTouchForTests=true;yield return null;view.Select(hero);yield return null;Check(GameObject.Find("SelectedHeroDrawer")!=null,"Touch summary drawer missing");
        bool touchFavorite=hero.isFavorite;Click("Favorite",0);yield return null;
        Check(GameObject.Find("SelectedHeroDrawer")!=null && hero.isFavorite!=touchFavorite,"Touch update closed/staled summary");
        Check(GameObject.Find("Favorite").GetComponentInChildren<Text>().text==GameText.Get(hero.isFavorite ? "roster91.unfavorite" : "roster91.favorite"),"Touch summary values stale");
        Click("CloseHeroSummary",0);yield return null;GameInput.ForceTouchForTests=false;yield return null;
        Check(GameSaveService.Current.randomState==rng,"Presentation consumed campaign RNG");
        var performance=new List<string>{"heroes,refresh_ms,pooled_cards,active_cards,scope"};
        foreach(int size in new[]{10,50,200,500})
        {
            InstallFixture(ui,size);var timer=System.Diagnostics.Stopwatch.StartNew();view.RefreshData();timer.Stop();yield return null;yield return null;
            Check(view.Results.Count==size,"Fixture size changed real capacity");Check(view.PooledCardCount<80,"Pool grows with inventory");
            for(int step=0;step<8;step++){view.CollectionScroll.verticalNormalizedPosition=1-step/7f;yield return null;Check(view.PooledCardCount<80,"Pool grows during scroll");}
            performance.Add(size+","+timer.Elapsed.TotalMilliseconds.ToString("F4",System.Globalization.CultureInfo.InvariantCulture)+","+view.PooledCardCount+","+view.ActiveCardCount+",Editor_refresh_only_not_FPS");
        }
        Directory.CreateDirectory(folder);File.WriteAllLines(folder+"/ui-benchmark.csv",performance.ToArray());
    }
    static void Click(string name,int pointer)
    {
        if(GameObject.Find(name)==null && (name=="Favorite" || name=="SetHeroDuty" || name=="MakeHeroLeader" || name=="LeaderSuggestion" || name=="ToggleParty"))
        {UnityEngine.Object.FindObjectOfType<HeroRosterView>().EnsureManagementActions();Canvas.ForceUpdateCanvases();}
        var b=GameObject.Find(name)?.GetComponent<Button>();Check(b!=null && b.interactable,"Missing/disabled "+name);
        Canvas.ForceUpdateCanvases();var canvas=b.GetComponentInParent<Canvas>().rootCanvas;
        var scroll=b.GetComponentInParent<ScrollRect>();
        if(scroll!=null && b.transform.IsChildOf(scroll.content))
        {
            float delta=scroll.viewport.rect.center.y-scroll.viewport.InverseTransformPoint(b.transform.TransformPoint(((RectTransform)b.transform).rect.center)).y;
            scroll.content.anchoredPosition=new Vector2(0,Mathf.Clamp(scroll.content.anchoredPosition.y+delta,0,Mathf.Max(0,scroll.content.rect.height-scroll.viewport.rect.height)));Canvas.ForceUpdateCanvases();
        }
        var data=new PointerEventData(EventSystem.current){pointerId=pointer,button=PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(canvas.renderMode==RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,b.transform.TransformPoint(((RectTransform)b.transform).rect.center))};
        if(SessionState.GetBool(Graphics,false))
        {
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(data,hits);
            Check(hits.Count>0 && ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject)==b.gameObject,"Occluded "+name);
        }
        ExecuteEvents.Execute(b.gameObject,data,ExecuteEvents.pointerClickHandler);
    }
    static void Finish(bool success,string reason)
    {
        if(finished)return;finished=true;code=success ? 0 : 1;GameInput.ForceTouchForTests=false;
        Directory.CreateDirectory(folder);File.WriteAllText(folder+"/result.txt",(success ? "PASS " : "FAIL ")+checks+"\n"+reason);
        Debug.Log("V091_PLAY_"+(success ? "PASS " : "FAIL ")+checks+" "+reason);if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}
