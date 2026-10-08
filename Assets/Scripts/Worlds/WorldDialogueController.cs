using UnityEngine;
using UnityEngine.UI;

/// Presentation consumes notifications; choices call domain commands explicitly.
public sealed partial class WorldDialogueController : MonoBehaviour
{
    GachaUI owner; Canvas canvas; GameObject modal, book;
    Text speaker, line, speedLabel; Button next;
    GameObject choices; string refusedHero, presentedKey, fullText;
    float poll, reveal;
    public bool Visible => modal != null;
    public bool EmbeddedInBase { get; set; }
    public bool CanOpenLog => owner != null && owner.StartupUI != null && !owner.StartupUI.Visible &&
        WorldIdentityRules.IsGenerated(GameSaveService.Current) && !TutorialNavigationRules.Pending(GameSaveService.Current) &&
        MissionReturnSummaryRules.Pending(GameSaveService.Current) == null && !owner.Expedition.ArenaOpen && !owner.Ceremony.Busy && modal == null;
    public void OpenLogFromHud() { if (CanOpenLog) ShowLog(); }
    public void Initialize(GachaUI ui, Canvas target)
    {
        owner = ui; canvas = target;
        var dock=SummonUiElements.Rect("WorldStoryDock",canvas.transform,Vector2.zero,Vector2.one);
        var overlay=dock.gameObject.AddComponent<Canvas>(); overlay.overrideSorting=true; overlay.sortingOrder=210;
        dock.gameObject.AddComponent<GraphicRaycaster>(); dock.gameObject.AddComponent<SafeAreaInset>();
        book = SummonUiElements.Button("WorldStories", dock, new Vector2(.81f,.78f), new Vector2(.975f,.855f), GameText.Get("story.open"), ShowLog).gameObject;
        GameEventBus.Subscribe<HeroReactionRequested>(ObserveReaction);
        GameText.Changed += Refresh;
        book.SetActive(false);
    }
    void ObserveReaction(HeroReactionRequested value)
    { if (value.kind == HeroReactionKind.Refusal) refusedHero = value.heroId; } // Presentation-only queue.
    void OnDestroy() { GameEventBus.Unsubscribe<HeroReactionRequested>(ObserveReaction); GameText.Changed -= Refresh; }
    void Update()
    {
        if (owner == null || owner.StartupUI == null) return;
        if(MemorialHallView.OpenView!=null && MemorialHallView.OpenView.Visible)return;
        var save = GameSaveService.Current;
        if (MissionReturnSummaryRules.Pending(save) != null) { book.SetActive(false); return; }
        bool playing = !owner.StartupUI.Visible && WorldIdentityRules.IsGenerated(save) && !TutorialNavigationRules.Pending(save);
        book.SetActive(!EmbeddedInBase && CanOpenLog && owner.NavigationUI.CurrentPage==NexusPage.Nexus);
        if (!playing || owner.Expedition.IsReplayPlayback) return;
        if (modal != null && line != null) {
            reveal += Time.unscaledDeltaTime * Mathf.Clamp(save.story.charactersPerSecond, 20, 120);
            int visible = Mathf.Min(fullText.Length, Mathf.FloorToInt(reveal));
            line.text = fullText.Substring(0, visible);
            return;
        }
        if (modal != null) return;
        if (owner.Expedition.ArenaOpen || owner.Ceremony.Busy || save.activeMission != null) return;
        poll += Time.unscaledDeltaTime; if (poll < .3f) return; poll = 0;
        if (save.story == null || save.story.schemaVersion != 1) return;
        if (!string.IsNullOrEmpty(save.story.activeScene)) { ShowScene(); return; }
        if (!string.IsNullOrEmpty(refusedHero)) {
            var hero = WorldStoryRules.Hero(save, refusedHero);
            if (WorldStoryRules.Queue(save,"refusal", save.highestTowerFloor, hero)) refusedHero = null;
        }
        foreach (var hero in save.heroes) {
            if (hero == null) continue;
            if (!hero.isAlive) WorldStoryRules.Queue(save,"named_death", hero.deathFloor, hero);
            else WorldStoryRules.Queue(save,"first_named",save.highestTowerFloor,hero);
        }
        var leader = WorldStoryRules.Leader(save);
        foreach (var floor in save.towerFloorRecords) if (floor.clears > 0)
            WorldStoryRules.Queue(save,"floor_cleared",floor.floor,leader);
        if (owner.NavigationUI.CurrentPage == NexusPage.Mission && save.highestTowerFloor >= 4)
            WorldStoryRules.Queue(save,"pre_mission",TowerRules.SelectedFloor(save),leader);
        WorldStoryRules.Queue(save,"nexus",save.highestTowerFloor,leader);
        if (WorldStoryRules.BeginPending(save)) { GameSaveService.Save(); ShowScene(); }
    }
    public bool OpenPending()
    {
        if (TutorialNavigationRules.Pending(GameSaveService.Current) || MissionReturnSummaryRules.Pending(GameSaveService.Current) != null) return false;
        if (!WorldStoryRules.BeginPending(GameSaveService.Current)) return false;
        ShowScene(); return true;
    }
    void Refresh()
    {
        if (modal == null || line == null || GameSaveService.Current.story == null) return;
        var save = GameSaveService.Current; var state = save.story;
        var hero = WorldStoryRules.Hero(save,state.activeHero);
        speaker.text = hero == null ? save.worldName : hero.displayName;
        fullText = WorldStoryRules.CurrentText(save); reveal = 0; line.text = "";
        var scene = WorldContent.Scene(state.activeScene);
        next.gameObject.SetActive(state.line < scene.lineKeys.Length - 1);
        choices.SetActive(state.line >= scene.lineKeys.Length - 1);
        speedLabel.text = GameText.Get("story.speed", GameText.Arg("speed",state.charactersPerSecond));
        string key = scene.lineKeys[state.line];
        if (presentedKey != key) {
            presentedKey = key; var role = hero == null ? null : WorldContent.Role(hero.namedRoleId);
            GameEventBus.Publish(new StoryLinePresented(role == null ? "" : role.id, role == null ? "" : role.voiceSlot, key, state.activeHero));
            GameEventBus.Publish(new AudioDuckRequested(.8f));
        }
    }
    public void NextLine()
    {
        if (reveal < fullText.Length) { reveal = fullText.Length; line.text = fullText; return; }
        if (WorldStoryRules.Next(GameSaveService.Current)) { GameSaveService.Save(); Refresh(); }
    }
    public void Choose(string id)
    { if (WorldStoryRules.Complete(GameSaveService.Current,id)) { GameSaveService.Save(); Close(); } }
    public void Skip()
    { if (WorldStoryRules.Complete(GameSaveService.Current)) { GameSaveService.Save(); Close(); } }
    public void Close()
    { if (modal != null) { modal.SetActive(false); Destroy(modal); } modal = null; line = null; presentedKey = null; }
}
