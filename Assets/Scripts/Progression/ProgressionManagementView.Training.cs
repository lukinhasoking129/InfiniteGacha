using System;
using UnityEngine;

public sealed partial class ProgressionManagementView
{
    void Training()
    {
        Hint("trainingHint",90);var ground=NexusBaseRules.FindFirst(save,NexusBuildingType.TrainingGround);
        TextRow(ProgressionText.Format("trainingSummary",GameText.Arg("level",ground?.level??0),GameText.Arg("count",TrainingFacilityRules.OccupiedSeats(save)),
            GameText.Arg("capacity",NexusTrainingRules.Capacity(save)),GameText.Arg("supplies",save.trainingSupplies)),64);
        var tabs=Row("TrainingModes",84);string[] names={"weapons","guard","mobility","physical","instructor","duel"};
        for(int i=0;i<names.Length;i++)
        {
            int index=i;var choice=Button(tabs,"TrainingMode-"+i,names[i],()=>{trainingTab=index;page=0;firstDuelId=null;Refresh();});
            if(i>=4)FeatureAvailabilityUI.Apply(choice,ProgressionText.Get(names[i]),FeatureAvailabilityRules.For(save,i==4?GatedFeature.Instructor:GatedFeature.Duel));
        }
        if(trainingTab==4)
        {
            var instructor=save.heroes.Find(h=>h!=null && h.instanceId==save.progression.instructorId);
            TextRow(ProgressionText.Format("instructorStatus",GameText.Arg("hero",instructor?.displayName??"—")),78);
            Button(Row("ClearInstructor",84),"ClearInstructor","clearInstructor",()=>Commit(TrainingFacilityRules.AssignInstructor(save,null,out string m),m));
        }
        if(trainingTab==5)Hint("duelHint",110);
        var heroes=Living();foreach(var h in Page(heroes))
        {
            var person=h;var row=Row("TrainingHero-"+h.instanceId,128);Description(row,Summary(h));
            if(trainingTab==4)Button(row,"Instructor-"+h.instanceId,"instructor",()=>Commit(TrainingFacilityRules.AssignInstructor(save,person,out string m),m));
            else if(trainingTab==5)Button(row,"DuelHero-"+h.instanceId,"assign",()=>{if(firstDuelId==null){firstDuelId=person.instanceId;feedback.text=person.displayName;}else if(firstDuelId!=person.instanceId){confirmationId=person.instanceId;ConfirmDuel();}});
            else
            {
                bool assigned=NexusTrainingRules.IsAssigned(save,h);
                var button=Button(row,"SelectTraining-"+h.instanceId,assigned?"remove":"assign",()=>Commit(NexusTrainingRules.Assign(save,person.instanceId,DateTime.UtcNow.Ticks,out string m),m));
                if(!assigned)button.interactable=NexusTrainingRules.CanAssign(save,h,out _);
            }
        }
        Pagination(heroes.Count);
        if(trainingTab<4)
        {
            Button(Row("StartTraining",84),"StartTraining","train",()=>
            {
                save.nexusTrainingFocus=trainingTab==0?TrainingFocus.WeaponUse:trainingTab==1?TrainingFocus.Defense:trainingTab==2?TrainingFocus.Agility:TrainingFocus.Attack;
                var h=NexusTrainingRules.AssignedHero(save);
                Commit(NexusTrainingRules.TrainAssigned(save,h?.instanceId,out string m),m);
            });
            if(trainingTab==3)
            {
                var weights=Button(Row("TrainingWeights",84),"TrainingWeights","weights",()=>Commit(TrainingFacilityRules.BuyWeights(save,out string m),m));weights.interactable=save.progression.trainingWeights==0;
                foreach(var job in save.progression.physicalSessions)
                {
                    var h=save.heroes.Find(x=>x!=null && x.instanceId==job.heroId);
                    TextRow(ProgressionText.Format("physicalStatus",GameText.Arg("hero",h?.displayName??"—"),GameText.Arg("seconds",Math.Max(0,(job.endsTicks-DateTime.UtcNow.Ticks)/TimeSpan.TicksPerSecond))),64);
                }
            }
        }
    }
    void ConfirmDuel()
    {
        string first=firstDuelId,second=confirmationId;
        foreach(Transform child in rows){child.gameObject.SetActive(false);Destroy(child.gameObject);}
        Hint("duelHint",120);TextRow(save.heroes.Find(x=>x.instanceId==first)?.displayName+" × "+save.heroes.Find(x=>x.instanceId==second)?.displayName,90);
        var row=Row("DuelConfirmation",84);
        Button(row,"ConfirmDuel","duelConfirm",()=>{bool ok=HeroRelationshipRules.TryDuel(save,first,second,false,out string m);firstDuelId=confirmationId=null;Commit(ok,m);});
        Button(row,"CancelDuel","cancel",()=>{firstDuelId=confirmationId=null;Refresh();});
    }
}
