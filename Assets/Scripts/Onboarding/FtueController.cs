using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Presentation and explicit user commands. No campaign mutations from event callbacks.
public sealed partial class FtueController : MonoBehaviour
{
    GachaUI owner;
    Canvas canvas;
    GameObject guide, dock, helpButton, modal;
    Text title, body, actionLabel, extraLabel, dockTitle, dockActionLabel, dockExtraLabel;
    Button action, extra, dockExtra;
    Outline highlight;
    FtueStep displayed = (FtueStep)(-1);
    float poll;
    bool demoShown, introShown, compact, prologueIntroShown;
    bool guideOccluded;
    public bool ModalVisible => modal != null && modal.activeSelf;
    public void OccludeGuide(bool value) { guideOccluded = value; Refresh(); }
    public FtueStep CurrentStep => GameSaveService.Current.ftue == null ? FtueStep.Complete : GameSaveService.Current.ftue.step;

    public void Initialize(GachaUI ui, Canvas target)
    {
        owner = ui; canvas = target;
        if (canvas == null) return;
        BuildGuide();
        GameText.Changed += Refresh;
    }
    void OnDestroy() { GameText.Changed -= Refresh; ClearHighlight(); }

    void Update()
    {
        if (owner == null || canvas == null || owner.StartupUI == null) return;
        bool playing = !owner.StartupUI.Visible;
        helpButton.SetActive(NexusCompanionUI.Instance == null && playing && !owner.Expedition.ArenaOpen && modal == null);
        if (!playing) { guide.SetActive(false); dock.SetActive(false); var hide = guide.transform.parent.Find("FtueCollapse"); if (hide != null) hide.gameObject.SetActive(false); return; }
        GameSaveData save = GameSaveService.Current;
        if (FtueRules.Active(save)) FtueRules.Tick(save, Time.unscaledDeltaTime);
        poll += Time.unscaledDeltaTime;
        if (poll >= .25f) { poll = 0; Refresh(); }
        // Mission receipt takes precedence over the next lesson/demo ending.
        if (MissionReturnSummaryRules.Pending(save) != null) return;
        if (!introShown && FtueRules.Active(save) && CurrentStep == FtueStep.Opening && modal == null)
        { introShown = true; ShowOpening(); }
        if (!prologueIntroShown && PrologueFlowRules.Entry(save) && save.activeMission == null && modal == null)
        { prologueIntroShown = true; ShowPrologueTransition(); }
        if (DemoBuildRules.Enabled && !demoShown && save.highestTowerFloor >= FtueContent.Definition.demoMaxFloor && save.activeMission == null)
        { demoShown = true; ShowDemoEnd(); }
    }
    void OnApplicationPause(bool paused)
    {
        if (!paused) return;
        FtueRules.Metric(GameSaveService.Current.ftue, "interrupted");
        if (GameSaveService.HasSaveOnDisk) GameSaveService.Save();
    }
    void OnApplicationQuit()
    {
        FtueRules.Metric(GameSaveService.Current.ftue, "session_end");
        if (GameSaveService.HasSaveOnDisk) GameSaveService.Save();
    }
    void Refresh()
    {
        if (guide == null || owner.StartupUI == null) return;
        bool visible = !guideOccluded && !owner.StartupUI.Visible && FtueRules.Active(GameSaveService.Current) &&
            !owner.Expedition.ArenaOpen && !owner.Ceremony.Busy && modal == null && CurrentStep != FtueStep.Opening;
        if (displayed != CurrentStep) { compact = false; displayed = CurrentStep; GameSaveService.Save(); owner.NavigationUI.RefreshTutorialIndicators(); owner.RefreshAfterEquipmentChange(); }
        guide.SetActive(visible && !compact);
        dock.SetActive(visible && compact);
        Transform collapse = guide.transform.parent.Find("FtueCollapse");
        if (collapse != null) collapse.gameObject.SetActive(visible && !compact);
        if (!visible) { ClearHighlight(); return; }
        FtueLesson lesson = FtueContent.Lesson(CurrentStep);
        title.text = GameText.Get(lesson.titleKey);
        body.text = GameText.Get(lesson.bodyKey);
        actionLabel.text = GameText.Get(lesson.actionKey);
        dockTitle.text = title.text;
        dockActionLabel.text = actionLabel.text;
        if (PrologueFlowRules.Entry(GameSaveService.Current))
        {
            title.text = dockTitle.text = GameText.Get("prologue77.entry.title");
            body.text = GameText.Get("prologue77.entry.body");
            actionLabel.text = dockActionLabel.text = GameText.Get("prologue77.entry.action");
        }
        bool secondary = CurrentStep == FtueStep.Party || CurrentStep == FtueStep.Synthesis || CurrentStep == FtueStep.Skill || CurrentStep == FtueStep.Social;
        extra.gameObject.SetActive(secondary);
        dockExtra.gameObject.SetActive(secondary);
        extraLabel.text = GameText.Get(CurrentStep == FtueStep.Synthesis ? "ftue.synth.decline" :
            CurrentStep == FtueStep.Skill ? "ftue.skill.rest" : "ftue.confirm");
        dockExtraLabel.text = extraLabel.text;
        if (CurrentStep == FtueStep.Skill)
        {
            HeroSkillInstance learned = FtueRules.DiscoveredSkill(GameSaveService.Current, out HeroInstance learner);
            if (learned != null)
            {
                body.text = GameText.Get("ftue.skill.actual", GameText.Arg("hero", learner.displayName), GameText.Arg("skill", GameText.LocalizeLiteral(learned.displayName)));
                dockTitle.text = GameText.Get("ftue.skill.notice", GameText.Arg("hero", learner.displayName), GameText.Arg("skill", GameText.LocalizeLiteral(learned.displayName)));
                actionLabel.text = dockActionLabel.text = GameText.Get("ftue.skill.review");
            }
            else if (GameSaveService.Current.trainingSupplies <= 0) actionLabel.text = dockActionLabel.text = GameText.Get("ftue.skill.mission");
        }
        if (CurrentStep == FtueStep.Social)
        {
            HeroInstance hero = TutorialRules.Hero(GameSaveService.Current);
            if (hero != null) body.text = GameText.Get("ftue.social.actual", GameText.Arg("hero", hero.displayName), GameText.Arg("trust", hero.trust));
        }
        Highlight(lesson.highlight);
    }

    public void Primary()
    {
        GameSaveData save = GameSaveService.Current;
        if (modal != null || !FtueRules.Active(save)) return;
        compact = true;
        switch (CurrentStep)
        {
            case FtueStep.Summon:
                if (PrologueFlowRules.Entry(save)) { ShowPrologueTransition(); break; }
                if (!save.ftue.starterClaimed && !FtueRules.ClaimStarter(owner)) return;
                var heroes = new List<HeroInstance>();
                HeroInstance first = TutorialRules.Hero(save);
                if (first != null && first.isAlive) heroes.Add(first);
                foreach (HeroInstance hero in save.heroes) if (hero != null && hero != first && heroes.Count < 3) heroes.Add(hero);
                owner.NavigationUI.Show(NexusPage.Altar);
                owner.Ceremony.Begin(heroes, () => { FtuePlayerCommands.CompleteStarterReveal(save); SaveRefresh(); });
                GameSaveService.Save();
                break;
            case FtueStep.Construction: owner.NavigationUI.BeginGuidedConstruction(); break;
            case FtueStep.Party: owner.NavigationUI.Show(NexusPage.Party); break;
            case FtueStep.FirstFloor:
            case FtueStep.Climb:
                save.selectedTowerFloor = Math.Min(5, Math.Max(1, save.highestTowerFloor + 1));
                owner.NavigationUI.Show(NexusPage.Mission);
                // Start is still the real mission button; the briefing must be acknowledged.
                break;
            case FtueStep.Synthesis: owner.NavigationUI.OpenGuidedSynthesis(); break;
            case FtueStep.Skill:
                if (FtueRules.DiscoveredSkill(save, out _) != null)
                { FtuePlayerCommands.ReviewSkill(save); owner.NavigationUI.Show(NexusPage.Heroes); SaveRefresh(); break; }
                if (save.trainingSupplies <= 0) { owner.NavigationUI.Show(NexusPage.Mission); break; }
                HeroInstance trainee = owner.Party.MemberAt(0);
                if (trainee == null) { owner.NavigationUI.Show(NexusPage.Party); break; }
                string result;
                if (!NexusTrainingRules.IsAssigned(save, trainee)) NexusTrainingRules.Assign(save, trainee.instanceId, 0, out result);
                save.nexusTrainingFocus = TrainingFocus.WeaponUse;
                NexusTrainingRules.TrainAssigned(save, trainee.instanceId, out result);
                owner.inventory.NotifyProgressChanged();
                owner.NavigationUI.RefreshAfterGuidedAction(result);
                SaveRefresh(); break;
            case FtueStep.Social: owner.NavigationUI.Show(NexusPage.Heroes); break;
            case FtueStep.Hook: FtuePlayerCommands.CompleteHook(save); SaveRefresh(); break;
        }
        Refresh();
    }
    public void Secondary()
    {
        GameSaveData save = GameSaveService.Current;
        if (!FtueRules.Active(save)) return;
        if (CurrentStep == FtueStep.Party) FtueRules.ConfirmParty(save);
        else if (CurrentStep == FtueStep.Synthesis) save.ftue.synthesisDeclined = true;
        else if (CurrentStep == FtueStep.Social) FtuePlayerCommands.ReviewSocial(save);
        else if (CurrentStep == FtueStep.Skill) owner.Expedition.Rest();
        SaveRefresh();
    }
    void SaveRefresh() { FtueRules.Tick(GameSaveService.Current, 0); GameSaveService.Save(); owner.NavigationUI.RefreshTutorialIndicators(); owner.RefreshAfterEquipmentChange(); Refresh(); }
    void ClearHighlight() { if (highlight != null) Destroy(highlight); highlight = null; }
    void Highlight(string id)
    {
        // Legacy lesson ID remains valid; the dedicated editor owns composition now.
        if (id == "TabParty" && owner.NavigationUI.CurrentPage == NexusPage.Party) id = "ChooseHeroes";
        if (string.IsNullOrEmpty(id)) { ClearHighlight(); return; }
        if (highlight != null && highlight.gameObject.activeInHierarchy && highlight.name == id) return;
        ClearHighlight();
        foreach (Button button in canvas.GetComponentsInChildren<Button>())
            if (button.name == id && button.interactable && button.transform != action.transform)
            { highlight = button.gameObject.AddComponent<Outline>(); highlight.effectColor = new Color(.9f,.74f,.36f); highlight.effectDistance = new Vector2(3,3); return; }
    }
}
