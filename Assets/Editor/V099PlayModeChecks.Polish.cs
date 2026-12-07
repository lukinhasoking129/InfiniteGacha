using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public static partial class V099PlayModeChecks
{
    static IEnumerator ExercisePolish(GachaUI owner)
    {
        var save=GameSaveService.Current;var nav=owner.NavigationUI;var tower=nav.TowerView;
        tower.SelectFloor(2);yield return null;
        string before=JsonUtility.ToJson(save);
        Check(tower.GetComponentsInChildren<TowerFloorCardView>(true).Length==10,"Real floor-card pool absent");
        Check(tower.GetComponentsInChildren<TowerHeroSummaryRow>().Length>0,"Entry review still a paragraph");
        tower.SelectTab(2);yield return null;
        var archive=Object.FindObjectOfType<TowerReplayArchiveView>();Check(archive!=null,"Recordings still require an intermediate button");
        Click("CloseReplayLibrary");yield return null;
        nav.OpenDungeonActivityPage(1);yield return null;
        var planner=DungeonManagementView.ActiveView;Check(planner!=null&&planner.SelectedPage==1,"Activity deep link lost");
        var time=GameObject.Find("MoreTravelTime").GetComponent<Button>();int timeId=time.GetInstanceID();
        var field=GameObject.Find("ExplorationTime").transform.Find("Description").GetComponent<Text>();string duration=field.text;
        Click("MoreTravelTime");yield return null;
        Check(time!=null&&time.GetInstanceID()==timeId&&field.text!=duration,"Duration rebuilt controls or did not update");
        Capture(owner,"ExplorationPlanner",1920,1080);
        var fixedTabs=GameObject.Find("FixedDungeonTabs");Check(fixedTabs!=null&&fixedTabs.GetComponentInParent<ScrollRect>()==null,"Planner tabs scroll away");
        planner.SelectPage(2);yield return null;planner.SelectPage(1);yield return null;
        Check(time!=null&&GameObject.Find("MoreTravelTime").GetComponent<Button>()==time,"Switching pages recreates unchanged controls");
        Click("CloseDungeons");yield return null;nav.OpenDungeonActivities();yield return null;
        Check(DungeonManagementView.ActiveView.SelectedPage==1,"Reopening reset planner context");
        Click("CloseDungeons");yield return null;Check(before==JsonUtility.ToJson(save),"Read-only planner/clock/roster changed save");
        tower.SelectTab(0);tower.SelectFloor(2);yield return null;
        var receipt=new MissionReturnSummary{activityKey="tower",floor=2,victory=true,gold=17};
        var view=MissionReturnSummaryView.Create(owner.gemsText.GetComponentInParent<Canvas>().rootCanvas,_=>{});view.Show(receipt);yield return null;
        Check(GameObject.Find("CreditedRewardGrid")!=null&&GameObject.Find("NoHeroChanges")!=null,"Grouped receipt/neutral return missing");
        foreach(var graphic in view.GetComponentsInChildren<Graphic>())Check(graphic.GetComponent<CanvasRenderer>()!=null,"Receipt graphic lacks renderer");
        view.Hide();Object.Destroy(view.gameObject);yield return null;
        Check(before==JsonUtility.ToJson(save),"Displaying receipt credited rewards");
    }
}
