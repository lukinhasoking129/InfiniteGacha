using System;
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[InitializeOnLoad]
public static partial class V052PlayModeChecks
{
    const string Key = "V052.Audio.Play.Active";
    static bool started, finished; static int code, checks; static double deadline;
    static V052PlayModeChecks() { if (SessionState.GetBool(Key, false)) Subscribe(); }
    public static void RunBatch()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation flag required");
        SessionState.SetBool(Key, true); started = finished = false;
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity"); Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe() { deadline = EditorApplication.timeSinceStartup + 300; EditorApplication.update -= Tick; EditorApplication.update += Tick; }
    static void Tick()
    {
        if (finished && !EditorApplication.isPlaying) { SessionState.EraseBool(Key); EditorApplication.update -= Tick; EditorApplication.Exit(code); return; }
        if (EditorApplication.timeSinceStartup > deadline) { Finish(false, "timeout"); return; }
        if (started || !EditorApplication.isPlaying) return;
        GachaUI ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (ui == null || ui.StartupUI == null || GameAudioManager.Instance == null) return;
        started = true; ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator work)
    {
        while (true)
        {
            bool more; object next = null;
            try { more = work.MoveNext(); if (more) next = work.Current; }
            catch (Exception e) { Debug.LogException(e); Finish(false, e.Message); yield break; }
            if (!more) { Finish(true, checks + " verificações/capturas de áudio"); yield break; } yield return next;
        }
    }
    static void Assert(bool value, string message) { checks++; if (!value) throw new InvalidOperationException(message); }
    static IEnumerator Run(GachaUI ui)
    {
        var manager = GameAudioManager.Instance; manager.SendMessage("OnApplicationFocus", true);
        yield return new WaitForSecondsRealtime(.25f);
        var clickFixture = new GameObject("TabAudio", typeof(RectTransform), typeof(Button), typeof(GameAudioUiEmitter));
        clickFixture.GetComponent<Button>().onClick.AddListener(() => GameEventBus.Publish(new UiClick("TabAudio")));
        int clickFacts = 0, playedBefore = manager.PlayedCues;
        Action<UiClick> countClick = value => clickFacts++;
        GameEventBus.Subscribe(countClick);
        try
        {
            ExecuteEvents.Execute(clickFixture, new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left }, ExecuteEvents.pointerClickHandler);
            Assert(clickFacts == 1, "Themed button duplicated its owner's UiClick event");
            Assert(manager.PlayedCues == playedBefore + 1, "Builder and fallback played two sounds for one gesture");
        }
        finally { GameEventBus.Unsubscribe(countClick); UnityEngine.Object.Destroy(clickFixture); }
        Canvas canvas = ui.gemsText.GetComponentInParent<Canvas>(); string folder = "Docs/0.52.0/Captures"; Directory.CreateDirectory(folder);
        ui.StartupUI.ShowForAutomatedTest(true); ui.StartupUI.OpenAudioSettings(); yield return null; yield return null;
        Assert(ui.StartupUI.AudioSettingsVisible, "Audio settings not reachable");
        var sliders = canvas.GetComponentsInChildren<Slider>(false); Assert(sliders.Length == 6, "Six sliders missing");
        for (int i = 0; i < 6; i++)
        {
            Slider slider = sliders[i]; slider.value = .2f + i * .1f;
            Assert(Mathf.Approximately(GameSaveService.Current.audioPreferences.Get((GameAudioGroup)i), slider.value), "UI did not save group volume");
        }
        // Same pointer protocol for mouse and injected touch; no keyboard or hover required.
        RectTransform rect = sliders[0].transform as RectTransform; Vector3[] corners = new Vector3[4]; rect.GetWorldCorners(corners);
        var pointer = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left, position = Vector2.Lerp(corners[0], corners[2], .65f) };
        ExecuteEvents.Execute(sliders[0].gameObject, pointer, ExecuteEvents.pointerDownHandler);
        ExecuteEvents.Execute(sliders[0].gameObject, pointer, ExecuteEvents.dragHandler);
        Assert(sliders[0].value > .5f, "Pointer drag slider failed");
        string json = JsonUtility.ToJson(GameSaveService.Current); var restored = JsonUtility.FromJson<GameSaveData>(json);
        Assert(Mathf.Approximately(restored.audioPreferences.master, sliders[0].value), "Audio save roundtrip failed");
        foreach (string locale in new[] { "pt-BR", "en", GameText.PseudoLocale })
        {
            GameText.SetLocale(locale, false); yield return null; CaptureAudioSet(canvas, folder, locale);
        }
        GameText.SetLocale("pt-BR", false); ui.StartupUI.DismissForAutomatedTest(); yield return null;
        Assert(Array.FindAll(UnityEngine.Object.FindObjectsOfType<AudioListener>(), l => l.enabled).Length == 1, "Multiple enabled listeners");
        Assert(UnityEngine.Object.FindObjectsOfType<AudioSource>().Length == manager.VoiceLimit + 3, "Audio source count not bounded");
        int rng = GameSaveService.Current.randomState;
        var observer = manager.GetComponent<GameAudioWorldObserver>(); observer.enabled = false;
        float peak = 0; var output = new float[1024];
        foreach (GameMusicState state in Enum.GetValues(typeof(GameMusicState)))
        {
            GameEventBus.Publish(new MusicStateRequested(state)); Assert(manager.MusicState == state, "Music state missing " + state);
        }
        GameEventBus.Publish(new MusicStateRequested(GameMusicState.Menu));
        GameEventBus.Publish(new AudioCueRequested("summon.diamond")); GameEventBus.Publish(new AudioDuckRequested(3));
        yield return null; yield return null;
        Assert(manager.MusicDuckDb < 0, "Important cue did not duck music");
        for (int i = 0; i < 45; i++) { AudioListener.GetOutputData(output, 0); foreach (float value in output) peak = Mathf.Max(peak, Mathf.Abs(value)); yield return null; }
        Assert(manager.GetComponentInChildren<GameAudioSafetyLimiter>().ProcessedBlocks > 0 && peak <= 1, "Listener DSP limiter did not process output safely");
        foreach (var parameter in new[] { "MasterVolume", "MusicVolume", "SfxVolume", "UiVolume", "VoiceVolume", "AmbienceVolume" })
            Assert(manager.Catalog.mixer.GetFloat(parameter, out float value), "Missing exposed mixer control " + parameter);
        manager.SendMessage("OnApplicationPause", true);
        Assert(!manager.TryPlay("ui.confirm"), "Interrupted app still plays effects");
        manager.SendMessage("OnApplicationPause", false); manager.SendMessage("OnApplicationFocus", true);
        Assert(manager.TryPlay("ui.confirm"), "Audio did not resume");
        foreach (HeroReactionKind kind in Enum.GetValues(typeof(HeroReactionKind)))
        {
            // Different heroes avoid deliberately throttled repeated reactions.
            var hero = ModularCharacterChecks.ReviewHero(kind == HeroReactionKind.Pain); hero.instanceId = "p12-reaction-" + kind;
            GameSaveService.Current.heroes.Add(hero); GameEventBus.Publish(new HeroReactionRequested(hero.instanceId, kind));
        }
        Assert(manager.GetComponent<HeroAudioReactionView>().ShownReactions >= 5, "Personality reaction hooks missing");
        var reactions = manager.GetComponent<HeroAudioReactionView>(); int beforeRepeated = reactions.ShownReactions;
        GameEventBus.Publish(new HeroReactionRequested("p12-reaction-Pain", HeroReactionKind.Pain));
        Assert(reactions.ShownReactions == beforeRepeated, "Repeated pain was not throttled");
        GameEventBus.Publish(new HeroReactionRequested("p12-reaction-Pain", HeroReactionKind.Death));
        Assert(reactions.ShownReactions == beforeRepeated + 1, "Important reaction suppressed by an earlier pain cue");
        yield return null; CaptureAudio(canvas, folder + "/Reacoes-1920x1080.png", 1920, 1080, false);
        Assert(GameSaveService.Current.randomState == rng, "Presentation changed RNG");
        var save = GameSaveService.Current; save.tutorialCompleted = true;
        save.partyHeroIds.Clear();
        for (int i = 0; i < 3; i++)
        {
            var hero = ModularCharacterChecks.ReviewHero(i == 1); hero.instanceId = "p12-combat-reaction-" + i;
            hero.trust = hero.morale = hero.courage = hero.teamwork = 95; hero.temperament = HeroTemperament.Disciplined;
            save.heroes.Add(hero); save.partyHeroIds.Add(hero.instanceId);
        }
        ui.inventory.NotifyProgressChanged(); ui.NavigationUI.Show(NexusPage.Nexus); ui.Expedition.StartOrResume();
        Assert(ui.Expedition.Run != null && ui.Expedition.ArenaOpen, "Combat reaction capture unavailable");
        Transform enter = canvas.transform.Find("ExpeditionScreen/MissionBriefingPopup/Enter");
        Assert(enter != null, "Mission briefing enter control missing"); enter.GetComponent<Button>().onClick.Invoke();
        if (!ui.Expedition.SimulationPaused) ui.Expedition.TogglePause();
        yield return null; yield return null;
        int combatRng = save.randomState;
        for (int i = 0; i < 3; i++) GameEventBus.Publish(new HeroReactionRequested("p12-combat-reaction-" + i, HeroReactionKind.Pain));
        yield return null;
        AuditReactions(canvas);
        CaptureAudio(canvas, folder + "/Reacoes-Combate-1920x1080.png", 1920, 1080, false);
        Assert(save.randomState == combatRng, "Combat reactions consumed campaign RNG");
        File.WriteAllText("Docs/0.52.0/audio-playmode-results.txt", "Checks: " + checks + "\nOutput peak observed: " + peak + "\nPC/touch pointer sliders: passed\nNative mobile interruptions/silent mode: not certified\n");
        observer.enabled = true;
        Debug.Log("[V052 PlayMode] PASSOU: " + checks + " verificações; saída observada=" + peak);
    }
    static void Finish(bool success, string message)
    { if (finished) return; finished = true; code = success ? 0 : 1; Debug.Log("[V052 PlayMode] " + message); if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode(); }
}
