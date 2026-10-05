using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum ProgressionViewMode { Advance, Conversion, Training }
public sealed partial class ProgressionManagementView : MonoBehaviour
{
    GameSaveData save;
    ProgressionViewMode mode;
    Action changed;
    int heroIndex, page, trainingTab;
    string confirmationId, firstDuelId;
    public static ProgressionManagementView ActiveView { get; private set; }
    public static ProgressionManagementView Create(Transform parent, Font font)
    {
        var root = new GameObject("ProgressionManagement",typeof(RectTransform));root.transform.SetParent(parent,false);
        root.layer=parent.gameObject.layer;var view=root.AddComponent<ProgressionManagementView>();view.font=font;
        view.Build();root.SetActive(false);return view;
    }
    public void Show(GameSaveData data,ProgressionViewMode viewMode,HeroInstance target,Action callback)
    {
        save=data;mode=viewMode;changed=callback;page=0;trainingTab=0;confirmationId=firstDuelId=null;
        var heroes=Living();heroIndex=target==null?0:Math.Max(0,heroes.IndexOf(target));
        gameObject.SetActive(true);transform.SetAsLastSibling();ActiveView=this;
        GameText.Changed-=Refresh;GameText.Changed+=Refresh;Refresh();
    }
    public void Hide(){GameText.Changed-=Refresh;gameObject.SetActive(false);if(ActiveView==this)ActiveView=null;}
    void OnDestroy(){GameText.Changed-=Refresh;if(ActiveView==this)ActiveView=null;}
    List<HeroInstance> Living()=> save?.heroes?.FindAll(h=>h!=null && h.isAlive) ?? new List<HeroInstance>();
    HeroInstance Selected(){var heroes=Living();heroIndex=Mathf.Clamp(heroIndex,0,Math.Max(0,heroes.Count-1));return heroes.Count==0?null:heroes[heroIndex];}
    void Commit(bool success,string message)
    {
        if(success){GameSaveService.Save();changed?.Invoke();}Refresh();feedback.text=message;
    }
    public void Refresh()
    {
        if(save==null || !gameObject.activeInHierarchy)return;
        foreach(Transform child in rows){child.gameObject.SetActive(false);Destroy(child.gameObject);}
        title.text=ProgressionText.Get(mode==ProgressionViewMode.Advance?"classTitle":mode==ProgressionViewMode.Conversion?"conversionTitle":"trainingTitle");
        feedback.text="";
        if(mode==ProgressionViewMode.Advance) Advance();else if(mode==ProgressionViewMode.Conversion) Conversion();else Training();
        Canvas.ForceUpdateCanvases();LayoutRebuilder.ForceRebuildLayoutImmediate(rows);
    }
    string Summary(HeroInstance h)=>ProgressionText.Format("heroSummary",GameText.Arg("hero",h.displayName),GameText.Arg("stars",h.Stars),
        GameText.Arg("level",h.level),GameText.Arg("cap",NexusRules.LevelCap(h)),GameText.Arg("class",HeroClassRules.DisplayClass(h)),
        GameText.Arg("str",h.strength),GameText.Arg("int",h.intelligence),GameText.Arg("vit",h.resistance),GameText.Arg("agi",h.agility));
    void Advance()
    {
        Hint("classHint",64);var h=Selected();if(h==null){Hint("noHeroes");return;}
        TextRow(Summary(h),84);
        var navigation=Row("HeroNavigation",84);
        Button(navigation,"PreviousHero","previous",()=>{heroIndex--;if(heroIndex<0)heroIndex=Living().Count-1;Refresh();});
        Button(navigation,"NextHero","next",()=>{heroIndex=(heroIndex+1)%Living().Count;Refresh();});
        if(HeroProgressionRules.ClassPending(h))
        {
            Button(navigation,"DeferClass","defer",()=>Commit(HeroProgressionRules.Defer(save,h,out string m),m));
            foreach(var option in h.progression.options)
            {
                string id=option.id;var row=Row("ClassOption-"+id,104);
                string[] stat={"FOR","INT","VIT","DES"};
                Description(row,option.name+"\n"+ProgressionText.Format("optionDetails",GameText.Arg("weapon",CampaignRules.WeaponName(option.weapon)),
                    GameText.Arg("duty",HeroIdentityRules.SquadDutyName(option.duty)),GameText.Arg("stat",stat[option.growthAxis])));
                Button(row,"ChooseClass-"+id,"choose",()=>Commit(HeroProgressionRules.Choose(save,h,id,out string m),m));
            }
        }
        else
        {
            Hint("classNone",78);TextRow(ConversionRules.Requirement(save,h.starGrade),58);
            var advance=Button(Row("PromoteHero",84),"PromoteHero","advance",()=>Commit(NexusRules.Promote(save,h.instanceId,out string m),m));
            FeatureAvailabilityUI.Apply(advance,ProgressionText.Get("advance"),FeatureAvailabilityRules.For(save,GatedFeature.Advancement),save.activeMission==null);
        }
        var recipes=Row("CatalystRecipes",84);
        var low=Button(recipes,"LowStoneRecipe","lowRecipe",()=>Commit(AdvancementRules.TrySynthesizeLowStone(save,out string m),m));
        var intermediate=Button(recipes,"IntermediateRecipe","intermediateButton",()=>Commit(ConversionRules.SynthesizeIntermediate(save,out string m),m));
        var access=FeatureAvailabilityRules.For(save,GatedFeature.Advancement);
        FeatureAvailabilityUI.Apply(low,ProgressionText.Get("lowRecipe"),access,save.activeMission==null);
        FeatureAvailabilityUI.Apply(intermediate,ProgressionText.Get("intermediateButton"),access,save.activeMission==null);
    }
    void Conversion()
    {
        Hint("conversionWarning",88);
        if(confirmationId!=null)
        {
            var h=save.heroes.Find(x=>x!=null && x.instanceId==confirmationId);
            if(h==null){confirmationId=null;Refresh();return;}
            TextRow(ProgressionText.Format("confirmConversion",GameText.Arg("hero",h.displayName)),100);
            TextRow(Summary(h),116);var row=Row("ConversionConfirmation",88);
            Button(row,"ConfirmConversion","confirm",()=>{bool ok=ConversionRules.Convert(save,h,true,out string m);confirmationId=null;Commit(ok,m);});
            Button(row,"CancelConversion","cancel",()=>{confirmationId=null;Refresh();});return;
        }
        var heroes=Living();foreach(var h in Page(heroes))
        {
            var person=h;var row=Row("ConversionHero-"+h.instanceId,160);Description(row,Summary(h));
            bool ready=ConversionRules.CanConvert(save,h,out string reason);
            var button=Button(row,"ConvertHero-"+h.instanceId,"convert",()=>{confirmationId=person.instanceId;Refresh();});
            FeatureAvailabilityUI.Apply(button,ProgressionText.Get("convert"),FeatureAvailabilityRules.For(save,GatedFeature.Conversion),ready);
            if(!ready)Description(row,reason);
        }
        Pagination(heroes.Count);
    }
    IEnumerable<HeroInstance> Page(List<HeroInstance> heroes)
    {page=Mathf.Clamp(page,0,Math.Max(0,(heroes.Count-1)/3));for(int i=page*3;i<Math.Min(heroes.Count,page*3+3);i++)yield return heroes[i];}
    void Pagination(int count)
    {
        if(count==0){Hint("noHeroes");return;}var row=Row("RosterPages",84);
        Button(row,"PreviousPage","previous",()=>{page=Math.Max(0,page-1);Refresh();});Description(row,(page+1)+" / "+Math.Max(1,(count+2)/3));
        Button(row,"NextPage","next",()=>{page=Math.Min(Math.Max(0,(count-1)/3),page+1);Refresh();});
    }
}
