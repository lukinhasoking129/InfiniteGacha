using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class MissionReturnSummaryView
{
    readonly HashSet<string> expandedHeroDescriptions=new HashSet<string>();
    void BuildCompactHeroChange(MissionHeroChange hero)
    {
        var ui=new RosterUiElements(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"),GetComponentInParent<Canvas>().rootCanvas);
        var block=ui.Stack("HeroChange-"+hero.heroId,rows,false,12);ui.Plate(block,new Color(.035f,.065f,.10f));
        block.GetComponent<VerticalLayoutGroup>().spacing=6;
        var identity=ui.Stack("ChangedHero",block,true);identity.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        var live=TeamPreparationProjection.Find(GameSaveService.Current,hero.heroId);
        var portraitRoot=RosterUiElements.Rect("PersistentPortrait",identity);RosterUiElements.Size(portraitRoot,88,88);
        var texture=live==null?null:HeroCardPortraitService.LoadCurrent(live);
        var portrait=RosterUiElements.Rect("Picture",portraitRoot);RosterUiElements.Stretch(portrait);
        var image=portrait.gameObject.AddComponent<RawImage>();image.texture=texture;image.color=texture==null?Color.clear:Color.white;image.raycastTarget=false;
        var fit=portrait.gameObject.AddComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;fit.aspectRatio=texture==null?1:texture.width/(float)texture.height;
        if(texture==null){var fallback=ui.Text("PortraitUnavailable",portraitRoot,string.IsNullOrEmpty(hero.heroName)?"?":hero.heroName.Substring(0,1),28,true);RosterUiElements.Stretch(fallback.rectTransform);fallback.alignment=TextAnchor.MiddleCenter;}
        var names=ui.Stack("Identity",identity);var flexible=RosterUiElements.Size(names,-1,0,1);flexible.minWidth=0;
        Label("HeroName",names,hero.heroName,22).fontStyle=FontStyle.Bold;
        Label("ChangeSummary",names,hero.died?GameText.Get("missionReturn.died"):CombatHudView.T("recordedChanges"),17).color=hero.died?new Color(1,.69f,.51f):new Color(.66f,.75f,.81f);
        if(!hero.died&&live!=null&&live.isAlive)
            ui.Button("InspectHero",identity,CombatHudView.T("heroDetailsShort"),()=>{var current=TeamPreparationProjection.Find(GameSaveService.Current,hero.heroId);if(current!=null&&current.isAlive)HeroPreviewPanel.Instance?.ShowReadOnly(current);},Mathf.Max(148,ui.FontSize*7));
        if(hero.newLevel!=hero.oldLevel||hero.skills.Count>0)
        {
            Label("DevelopmentGroup",block,CombatHudView.T("developmentChanges"),18).color=new Color(.49f,.84f,.91f);
            if(hero.newLevel!=hero.oldLevel)Label("LevelChange",block,GameText.Get("missionReturn.level",GameText.Arg("before",hero.oldLevel),GameText.Arg("after",hero.newLevel)),20);
            foreach(var skill in hero.skills)Label("SkillChange",block,GameText.Get(skill.combined?"tower99.combinedSkill":"missionReturn."+(skill.oldLevel==0?"learned":"evolved"),
                GameText.Arg("skill",GameText.LocalizeLiteral(skill.name)),GameText.Arg("before",skill.oldLevel),GameText.Arg("after",skill.newLevel)),20);
        }
        bool conditions=hero.died||hero.conditionCaptured&&(hero.oldHealth!=hero.newHealth||hero.oldFatigue!=hero.newFatigue||hero.oldStress!=hero.newStress||hero.oldTrauma!=hero.newTrauma||hero.oldMental!=hero.newMental||hero.oldInjury!=hero.newInjury);
        if(conditions){Label("ConditionGroup",block,CombatHudView.T("conditionChanges"),18).color=new Color(1,.73f,.51f);AddConditionChanges(block,hero);}
        if(hero.died)Label("MemorialHint",block,TowerMissionView.T("memorialAccess"),18);
        if(hero.skills.Exists(s=>!string.IsNullOrEmpty(s.description)))
        {
            var descriptions=ui.Stack("SkillDescriptions",block);
            foreach(var skill in hero.skills)if(!string.IsNullOrEmpty(skill.description))Label("SkillDescription",descriptions,GameText.LocalizeLiteral(skill.name)+" — "+GameText.LocalizeLiteral(skill.description),18);
            bool expanded=detailedReturn||expandedHeroDescriptions.Contains(hero.heroId);descriptions.gameObject.SetActive(expanded);
            var toggle=ui.Button("ToggleDescriptions",block,CombatHudView.T(expanded?"hideSkillDescriptions":"showSkillDescriptions"),()=>{});
            toggle.onClick.AddListener(()=>{bool show=!descriptions.gameObject.activeSelf;descriptions.gameObject.SetActive(show);if(show)expandedHeroDescriptions.Add(hero.heroId);else expandedHeroDescriptions.Remove(hero.heroId);
                toggle.GetComponentInChildren<Text>().text=CombatHudView.T(show?"hideSkillDescriptions":"showSkillDescriptions");});
            toggle.transform.SetSiblingIndex(descriptions.GetSiblingIndex());
        }
    }
}
