using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public static partial class V098PlayModeChecks
{
    static bool allocatedCounterAvailable;
    static IEnumerator Robustness(GachaUI owner)
    {
        var s = GameSaveService.Current; var nav = owner.NavigationUI;
        nav.Show(NexusPage.Preparation); yield return null;
        var prep = nav.PreparationView; int day = s.campaignDay;
        prep.ReviewRest(); var confirm = Named("ConfirmTeamRest");
        Check(confirm != null,"Rest review missing"); confirm.onClick.Invoke();
        Check(s.campaignDay == day,"Opening frame can confirm rest");
        yield return null; confirm.onClick.Invoke(); confirm.onClick.Invoke();
        Check(s.campaignDay == day + 1,"Duplicate callback repeats rest");
        prep.ReviewRest(); confirm = Named("ConfirmTeamRest"); yield return null;
        s.activeMission = new MissionRun(); string blocked = JsonUtility.ToJson(s);
        confirm.onClick.Invoke(); Check(blocked == JsonUtility.ToJson(s),"Stale confirmation bypasses active mission"); s.activeMission = null;
        string selected = prep.SelectedId;
        var detailScroll = prep.GetComponentsInChildren<ScrollRect>().First(v=>v.name=="ParticipantDetails");
        detailScroll.verticalNormalizedPosition = .25f;
        string snapshot = JsonUtility.ToJson(s); prep.ShowDetails(); yield return null;
        Check(HeroPreviewPanel.Instance.Visible,"Read-only ficha missing"); HeroPreviewPanel.Instance.Hide(); yield return null;
        Check(prep.SelectedId==selected && Mathf.Abs(detailScroll.verticalNormalizedPosition-.25f)<.02f && snapshot==JsonUtility.ToJson(s),"Details lose selection/scroll or mutate save");
        nav.Show(NexusPage.Party); yield return null;
        var teams = nav.TeamsView; var oldHeroes = s.heroes; var oldPrefs = s.teamPresentation;
        teams.OpenRename(); yield return null;
        var renameConfirm=Named("ConfirmTeamRename");
        var protection=typeof(GameSaveService).GetField("writeProtected",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
        Check(protection!=null && renameConfirm!=null,"Protected-state fixture unavailable");
        bool originalProtection=(bool)protection.GetValue(null);
        try {protection.SetValue(null,true);snapshot=JsonUtility.ToJson(s);renameConfirm.onClick.Invoke();Check(snapshot==JsonUtility.ToJson(s),"Stale rename confirmation modifies protected save");}
        finally {protection.SetValue(null,originalProtection);teams.CloseDialog();}
        teams.OpenPreferences(); yield return null; Click("TeamSummaryVisibility"); yield return null;
        var footer=teams.transform.Find("TeamSafeArea/TeamLayout/ReadinessSummary/NextActivity/SummaryText");
        Check(!footer.gameObject.activeInHierarchy,"Optional summary was not hidden");
        Check(Named("ReturnToActivity")!=null,"Hiding optional summary hides return action");teams.CloseDialog();
        var demanding=teams.Members[0];demanding.deploymentRefusalActive=true;demanding.deploymentDemandType="Trust";demanding.masterApproval=31;demanding.deploymentDemandTarget=53;teams.RefreshData();
        Check(footer.gameObject.activeInHierarchy,"Presentation preference hides critical demand");
        demanding.deploymentDemandTarget=demanding.masterApproval;snapshot=JsonUtility.ToJson(s);
        teams.RefreshData();nav.Show(NexusPage.Preparation);yield return null;nav.Show(NexusPage.Party);yield return null;
        Check(snapshot==JsonUtility.ToJson(s) && demanding.deploymentRefusalActive,"Opening team/preparation clears fulfilled consent");
        demanding.deploymentRefusalActive=false;teams.RefreshData();
        teams.OpenPreferences();yield return null;Click("RestoreTeamView");yield return null;teams.CloseDialog();
        nav.Show(NexusPage.Preparation);yield return null;
        prep=nav.PreparationView;Click("MainHand");yield return null;
        var candidate=GameObject.Find("SelectEquipment_v098-compare").GetComponentsInChildren<Button>().First(b=>b.name=="Choose");
        Click(candidate);yield return null;var equipConfirm=Named("ConfirmEquipmentChange");snapshot=JsonUtility.ToJson(s);
        equipConfirm.onClick.Invoke();Check(snapshot!=JsonUtility.ToJson(s),"Valid equipment confirmation did not execute");snapshot=JsonUtility.ToJson(s);
        equipConfirm.onClick.Invoke();Check(snapshot==JsonUtility.ToJson(s),"Duplicate confirmation executes equipment twice");
        Check(GameObject.Find("EquipmentSelection")==null,"Successful equipment change leaves picker open");yield return null;
        Click("MainHand");yield return null;
        var alternate=GameObject.Find("EquipmentSelection").GetComponentsInChildren<Button>().FirstOrDefault(b=>b.name=="Choose" && b.interactable);
        Check(alternate!=null,"Stale comparison fixture requires alternate item");Click(alternate);yield return null;
        equipConfirm=Named("ConfirmEquipmentChange");var altered=s.heroes.Find(h=>h.instanceId==prep.SelectedId);altered.strength++;
        snapshot=JsonUtility.ToJson(s);equipConfirm.onClick.Invoke();equipConfirm.onClick.Invoke();
        Check(snapshot==JsonUtility.ToJson(s) && GameObject.Find("EquipmentChangeConfirm")!=null,"Updated comparison accepts same-frame duplicate confirmation");
        yield return null;Click("CancelEquipmentChange");yield return null;Click("Keep");yield return null;
        nav.Show(NexusPage.Party);yield return null;
        oldPrefs=s.teamPresentation;
        var report = new List<string> {"heroes,operation,synchronous_ms,allocated_thread_bytes,active_candidate_cells,render_textures_delta,scope"};
        long counter=GC.GetAllocatedBytesForCurrentThread();var probe=new byte[4096];GC.KeepAlive(probe);
        allocatedCounterAvailable=GC.GetAllocatedBytesForCurrentThread()>counter;
        try
        {
            foreach (int count in new[] {10,50,200,500})
            {
                var sample = V060DomainChecks.Fixture(count-oldHeroes.Count);
                // These isolated candidates never replace the real campaign.
                for(int i=0;i<sample.heroes.Count;i++) {var h=sample.heroes[i];h.instanceId="v098-sample-"+count+"-"+i;h.isAlive=true;h.equippedMainHandId=h.equippedOffHandId=h.storedSecondaryWeaponId=h.equippedArmorId=null;}
                s.heroes = new List<HeroInstance>(oldHeroes); s.heroes.AddRange(sample.heroes);
                Check(s.heroes.Count==count,"UI metric sample size is not exact");
                s.teamPresentation = new TeamPresentationPreferences(); teams.Enter(); teams.RefreshData();
                int textures = Resources.FindObjectsOfTypeAll<RenderTexture>().Length;
                RecordCandidateMetric(report,count,"open",teams,()=>teams.OpenCandidates(),textures);
                yield return null; Canvas.ForceUpdateCanvases();
                Check(teams.ActiveCandidateViews > 0 && teams.ActiveCandidateViews < 30,"Candidate virtualization not bounded");
                var scroll = GameObject.Find("TeamCandidatesScroll").GetComponent<ScrollRect>();
                RecordCandidateMetric(report,count,"scroll_10_jumps",teams,()=>{for(int i=0;i<10;i++)scroll.verticalNormalizedPosition=i%2;},textures);
                yield return null;
                Check(teams.ActiveCandidateViews < 30,"Scrolling grows active candidate cells");
                var input = GameObject.Find("SearchTeamCandidate").GetComponent<InputField>();
                RecordCandidateMetric(report,count,"filter_empty",teams,()=>input.text="V098 absent candidate",textures);
                yield return null; Check(teams.ActiveCandidateViews==0,"Filter leaves stale recycled candidates");
                RecordCandidateMetric(report,count,"filter_clear",teams,()=>input.text="",textures);
                yield return null;
                foreach(var graphic in GameObject.Find("TeamCandidates").GetComponentsInChildren<Graphic>())
                    Check(graphic.GetComponent<CanvasRenderer>()!=null,"Candidate CanvasRenderer absent");
                Check(Resources.FindObjectsOfTypeAll<RenderTexture>().Length==textures,"Candidate picker creates RenderTextures");
                if(count==500)
                {
                    Click("CandidateViewMode"); yield return null;
                    Check(teams.ActiveCandidateViews < 40,"Card mode is not virtualized");
                }
                teams.CloseDialog(); yield return null;
            }
        }
        finally
        {
            teams.CloseDialog(); teams.Hide(); s.heroes=oldHeroes; s.teamPresentation=oldPrefs;
            teams.Enter(); teams.RefreshData();
            Directory.CreateDirectory(Output); File.WriteAllLines(Output+"/ui-query-metrics.csv",report);
        }
    }
    static void RecordCandidateMetric(List<string> report,int heroes,string operation,TeamPreparationView view,Action action,int textures)
    {
        long start = GC.GetAllocatedBytesForCurrentThread(); var clock=System.Diagnostics.Stopwatch.StartNew();
        action(); Canvas.ForceUpdateCanvases(); clock.Stop(); long allocated=GC.GetAllocatedBytesForCurrentThread()-start;
        report.Add(heroes+","+operation+","+clock.Elapsed.TotalMilliseconds.ToString("F3",CultureInfo.InvariantCulture)+","+(allocatedCounterAvailable?allocated.ToString(CultureInfo.InvariantCulture):"")+","+view.ActiveCandidateViews+","+(Resources.FindObjectsOfTypeAll<RenderTexture>().Length-textures)+",Editor headless synchronous UI; total includes context heroes; no before baseline or GPU/frame timing"+(allocatedCounterAvailable?"":"; allocation API unavailable (probe returned zero)"));
    }
}
