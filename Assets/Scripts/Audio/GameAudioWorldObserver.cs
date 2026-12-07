using System;
using UnityEngine;

/// Read-only observation of presentation transforms. No navmesh, damage or RNG changes.
public sealed partial class GameAudioWorldObserver : MonoBehaviour
{
    struct UnitTrack { public string id; public Vector3 point; public float distance; public bool broken, bleeding, refused, winding; }
    readonly UnitTrack[] tracks = new UnitTrack[128];
    readonly float[] residentDistance = new float[64];
    readonly Vector3[] residentPrevious = new Vector3[64];
    readonly bool[] residentReady = new bool[64];
    AudioListener[] originalListeners;
    bool[] originalEnabled;
    AudioListener listener;
    Camera defaultCamera;
    GachaUI owner;
    GameAudioManager audioManager;
    ExpeditionArenaView arena;
    MissionRun observed;
    float nextPoll, lastElapsed = -1, musicChangedAt;
    GameMusicState previousState = (GameMusicState)(-1);
    string previousAmbience;
    bool intense, blessed;
    public void Initialize(GachaUI ui, GameAudioManager manager)
    {
        owner = ui; audioManager = manager; defaultCamera = Camera.main;
        arena = ui == null ? null : ui.GetComponent<ExpeditionArenaView>();
        originalListeners = FindObjectsOfType<AudioListener>(); originalEnabled = new bool[originalListeners.Length];
        for (int i = 0; i < originalListeners.Length; i++) { originalEnabled[i] = originalListeners[i].enabled; originalListeners[i].enabled = false; }
        listener = new GameObject("AudioListener").AddComponent<AudioListener>(); listener.transform.SetParent(transform, false);
        listener.gameObject.AddComponent<GameAudioSafetyLimiter>();
        manager.SetListener(listener.transform);
    }
    void LateUpdate()
    {
        if (owner == null) return;
        var expedition = owner.Expedition; bool combat = expedition != null && expedition.ArenaOpen;
        audioManager.SetCombatPaused(combat && expedition.SimulationPaused);
        var world = owner.NavigationUI == null ? null : owner.NavigationUI.AudioWorldView;
        Camera camera = combat ? expedition.AudioCamera : world != null && world.AudioCamera != null ? world.AudioCamera : defaultCamera;
        if (camera != null && listener != null)
        {
            Vector3 point = combat && arena != null ? arena.AudioListenerPosition : world != null && world.AudioCamera != null ? world.AudioListenerPosition : camera.transform.position;
            listener.transform.SetPositionAndRotation(point, camera.transform.rotation);
        }
        if (Time.unscaledTime < nextPoll) return; nextPoll = Time.unscaledTime + .1f;
        MissionRun run = combat ? expedition.Run : null;
        if (run != observed) { observed = run; Array.Clear(tracks, 0, tracks.Length); lastElapsed = -1; intense = blessed = false; }
        if (run != null && run.phase == MissionPhase.Active && run.elapsed != lastElapsed)
        {
            int count = 0; foreach (var unit in run.heroes) Observe(unit, count++, run);
            foreach (var unit in run.enemies) { if (count >= tracks.Length) break; Observe(unit, count++, run); }
            lastElapsed = run.elapsed;
            if (!blessed && run.floor == 20 && (run.attackBlessing > 0 || run.defenseBlessing > 0 || run.focusBlessing > 0))
            { blessed = true; GameEventBus.Publish(new DivineBlessingObserved()); }
        }
        else if (!combat && world != null && world.isActiveAndEnabled && world.AudioCamera != null)
            world.ObserveResidentAudio(residentDistance, residentPrevious, residentReady);
        GameMusicState state = Context(run);
        if (state != previousState && (state != GameMusicState.Intense && state != GameMusicState.Combat || Time.unscaledTime > musicChangedAt + 3))
        { previousState = state; musicChangedAt = Time.unscaledTime; GameEventBus.Publish(new MusicStateRequested(state)); }
        string ambience = run == null ? combat || owner.StartupUI != null && owner.StartupUI.Visible ? null : "ambience.nexus" :
            run.weather == MissionWeather.Storm ? "ambience.storm" : run.weather == MissionWeather.Rain ? "ambience.rain" : "ambience.wind";
        if (previousAmbience != ambience) { previousAmbience = ambience; GameEventBus.Publish(new AmbienceRequested(ambience)); }
    }
    void Observe(CombatUnit unit, int index, MissionRun run)
    {
        if (index >= tracks.Length) return;
        ref UnitTrack track = ref tracks[index]; Vector3 point = arena!=null?arena.AudioPosition(unit.id):owner.Expedition.AudioPosition(unit.id);
        if (track.id != unit.id) { track = new UnitTrack { id = unit.id, point = point, broken = unit.weaponBroken }; return; }
        float distance = Vector3.Distance(track.point, point); track.point = point;
        if (!unit.dead && !unit.nearDeath && unit.hp > 0 && distance < 3 && GameAudioMixPolicy.BipedSteps(unit))
        {
            track.distance += distance;
            float stride = unit.enemyVariant == EnemyVariant.Ogre ? 1.3f : unit.enemy && unit.enemyArchetype == WorldEnemyArchetype.Goblins ? .65f : .9f;
            if (track.distance > stride)
            {
                track.distance %= stride;
                float pitch = unit.enemyVariant == EnemyVariant.Ogre ? .75f : unit.enemy && unit.enemyArchetype == WorldEnemyArchetype.Goblins ? 1.12f : 1;
                GameEventBus.Publish(new AudioCueRequested(GameAudioMappings.FootstepCue(run.battlefield), point, true, GameAudioRole.Footstep, unit.id, 1, pitch));
            }
        }
        else track.distance = 0;
        // This signal is an existing committed enemy windup, not a predicted future hit/hero animation phase.
        bool winding = unit.enemy && unit.windup > 0 && !string.IsNullOrEmpty(unit.pendingTargetId) && !unit.dead && !unit.nearDeath && unit.hp > 0;
        if (winding && !track.winding)
            GameEventBus.Publish(new AudioCueRequested(GameAudioMappings.WeaponCue(unit.fightingUnarmed ? HeroWeapon.None : unit.weapon),
                point, true, GameAudioRole.Movement, unit.id, 1, GameAudioMixPolicy.WeaponPitch(unit.weapon), .1f, .18f));
        track.winding = winding;
        if (unit.weaponBroken && !track.broken) GameEventBus.Publish(new AudioCueRequested("weapon.break", point, true));
        if (unit.bleeding && !track.bleeding) GameEventBus.Publish(new AudioCueRequested("combat.bleed", point, true));
        bool refusing = unit.refusalTime > 0;
        if (!unit.enemy && refusing && !track.refused) GameEventBus.Publish(new HeroReactionRequested(unit.id, HeroReactionKind.Refusal));
        track.broken = unit.weaponBroken; track.bleeding = unit.bleeding; track.refused = refusing;
    }
    GameMusicState Context(MissionRun run)
    {
        if (MemorialHallView.OpenView != null && MemorialHallView.OpenView.Visible) return GameMusicState.Mourning;
        if (owner.StartupUI != null && owner.StartupUI.Visible) return GameMusicState.Menu;
        if (owner.Ceremony != null && owner.Ceremony.Busy) return GameMusicState.Summon;
        if (run != null)
        {
            if (run.phase == MissionPhase.Victory) return GameMusicState.Victory;
            if (run.phase == MissionPhase.Defeat) return GameMusicState.Defeat;
            if (run.currentRoomType == TowerRoomType.Boss || run.isSpecialMission) return GameMusicState.Boss;
            if (run.isDailyDungeon || run.isExplorationDungeon) return GameMusicState.Exploration;
            int living = 0; float hp = 0;
            foreach (var hero in run.heroes) { if (!hero.dead) living++; hp += hero.maxHp > 0 ? Mathf.Clamp01(hero.hp / (float)hero.maxHp) : 0; }
            float fraction = run.heroes.Count > 0 ? hp / run.heroes.Count : 1;
            intense = fraction < .4f || living < run.heroes.Count ? true : fraction > .55f ? false : intense;
            return intense ? GameMusicState.Intense : GameMusicState.Combat;
        }
        if (owner.NavigationUI != null && (owner.NavigationUI.CurrentPage == NexusPage.Preparation || owner.NavigationUI.CurrentPage == NexusPage.Party || owner.NavigationUI.CurrentPage == NexusPage.Mission)) return GameMusicState.Preparation;
        // Nexus has no authored day/night clock yet: this is a presentation-only local-time ambience.
        int hour = DateTime.Now.Hour; return hour >= 19 || hour < 6 ? GameMusicState.NexusNight : GameMusicState.NexusDay;
    }
    void OnDestroy()
    {
        if (listener != null) { listener.enabled = false; Destroy(listener.gameObject); }
        if (originalListeners != null) for (int i = 0; i < originalListeners.Length; i++)
            if (originalListeners[i] != null) originalListeners[i].enabled = originalEnabled[i];
        if (audioManager != null) audioManager.SetListener(null);
    }
}
