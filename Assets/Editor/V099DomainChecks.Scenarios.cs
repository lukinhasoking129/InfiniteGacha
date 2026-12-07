using System.Collections.Generic;
using UnityEngine;

public static partial class V099DomainChecks
{
    static void AdditionalScenarios()
    {
        var save=V069DomainChecks.Fixture();string id=save.heroes[0].instanceId;
        var before=MissionReturnSummaryRules.Capture(save,new[]{id});int random=save.randomState,gold=save.gold;
        var neutral=MissionReturnSummaryRules.Complete(save,before,"daily",5,true);
        Check(neutral.heroes.Count==0&&neutral.gold==0,"Neutral return polluted with participants/zero gains");
        before=MissionReturnSummaryRules.Capture(save,new[]{id});save.heroes[0].isAlive=false;
        var death=MissionReturnSummaryRules.Complete(save,before,"tower",5,false);
        Check(death.heroes.Count==1&&death.heroes[0].died,"Death lost in defeat receipt");
        int count=save.missionReturnSummaries.Count;
        Check(MissionReturnSummaryRules.Acknowledge(save,death)&&!MissionReturnSummaryRules.Acknowledge(save,death)&&save.missionReturnSummaries.Count==count-1,
            "Double return acknowledgement changes queue twice");
        Check(save.gold==gold&&save.randomState==random,"Return description/acknowledgement grants currency or RNG");
        var record=new MissionReplayRecord {replayId="fixture",initialRunJson=JsonUtility.ToJson(new MissionRun {
            heroes=new List<CombatUnit> {new CombatUnit {id="fixture-hero",hp=100,maxHp=100}},phase=MissionPhase.Victory}),totalTicks=0,completed=false};
        string history=JsonUtility.ToJson(record),campaign=JsonUtility.ToJson(save);
        var playback=MissionReplayRules.CreatePlayback(record,out var cursor,out _);
        Check(playback!=null&&cursor!=null,"Readable partial recording cannot be opened");
        MissionReplayRules.StepPlayback(playback,cursor);
        Check(history==JsonUtility.ToJson(record)&&campaign==JsonUtility.ToJson(save),"Watching isolated snapshot mutates history/campaign");
        var legacy=JsonUtility.FromJson<MissionReturnSummary>("{\"version\":1,\"floor\":5,\"activityKey\":\"tower\",\"heroes\":[{\"heroName\":\"Legacy\",\"oldLevel\":1,\"newLevel\":2}]}");
        Check(legacy.heroes.Count==1&&!legacy.heroes[0].conditionCaptured,"Legacy receipt fabricates condition history");
        var challenge=V058DomainChecks.Fixture();challenge.highestTowerFloor=20;challenge.towerChallenges.regenerationStones=2;
        string state=JsonUtility.ToJson(challenge);TowerPresentationProjection.EntryBlock(challenge,20);TowerPresentationProjection.EntryStamp(challenge,20);
        Check(state==JsonUtility.ToJson(challenge),"Replay consultation consumes stone");
        Check(TowerChallengeRules.ConsumeReplayStone(challenge,20)&&challenge.towerChallenges.regenerationStones==1,"Official stone consumption changed");
    }
}
