using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[InitializeOnLoad]
public static class V048MobilePlayModeChecks
{
    const string Key = "V048.Mobile.Play.Active";
    static bool checkedScene, finished;
    static double deadline;
    static int exitCode;

    static V048MobilePlayModeChecks()
    { if (SessionState.GetBool(Key, false)) Subscribe(); }

    public static void RunBatch()
    {
        if (!GameSaveService.IsValidationSession ||
            !Array.Exists(Environment.GetCommandLineArgs(), value => value == "-v048TouchTest"))
            throw new InvalidOperationException("Use -infiniteGachaValidation -v048TouchTest.");
        SessionState.SetBool(Key, true);
        checkedScene = finished = false;
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        Subscribe();
        EditorApplication.EnterPlaymode();
    }

    static void Subscribe()
    {
        deadline = EditorApplication.timeSinceStartup + 150;
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
    }

    static void Tick()
    {
        if (finished && !EditorApplication.isPlaying)
        {
            SessionState.EraseBool(Key);
            EditorApplication.update -= Tick;
            EditorApplication.Exit(exitCode);
            return;
        }
        if (EditorApplication.timeSinceStartup > deadline) { Finish(false, "timeout"); return; }
        if (checkedScene || !EditorApplication.isPlaying) return;
        GachaUI ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (ui == null || ui.StartupUI == null || ui.Expedition == null) return;
        checkedScene = true;
        try
        {
            if (!GameInput.TouchMode) throw new InvalidOperationException("Modo de toque não ativado antes da cena.");
            TouchActionButton attack = null, focus = null, mode = null;
            foreach (TouchActionButton button in Resources.FindObjectsOfTypeAll<TouchActionButton>())
            {
                if (button.name == "MobileAttack") attack = button;
                if (button.name == "MobileFocus") focus = button;
                if (button.name == "MobileMode") mode = button;
            }
            if (attack == null || focus == null || mode == null)
                throw new InvalidOperationException("Controles móveis não foram criados na arena.");
            var pointer = new PointerEventData(EventSystem.current) { pointerId = 0 };
            attack.OnPointerDown(pointer);
            if (!GameInput.Held(GameAction.Attack) || !GameInput.Pressed(GameAction.Attack))
                throw new InvalidOperationException("Ataque por toque falhou.");
            attack.OnPointerUp(pointer);
            if (GameInput.Held(GameAction.Attack)) throw new InvalidOperationException("Ataque continuou pressionado.");
            focus.OnPointerDown(pointer);
            if (!GameInput.Pressed(GameAction.FocusNext)) throw new InvalidOperationException("Foco por toque falhou.");
            focus.OnPointerUp(pointer);
            mode.OnPointerDown(pointer);
            if (!GameInput.Pressed(GameAction.ControlMode)) throw new InvalidOperationException("Modo por toque falhou.");
            mode.OnPointerUp(pointer);
            ui.StartCoroutine(CaptureScreens(ui));
        }
        catch (Exception error) { Debug.LogException(error); Finish(false, error.Message); }
    }

    static IEnumerator CaptureScreens(GachaUI ui)
    {
        string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../Docs/0.48.0/Captures"));
        Directory.CreateDirectory(folder);
        Canvas canvas = ui.gemsText.GetComponentInParent<Canvas>();
        yield return null;
        Capture(canvas, Path.Combine(folder, "Touch-title-16x9.png"), 1280, 720);
        Capture(canvas, Path.Combine(folder, "Touch-title-21x9.png"), 2520, 1080);
        ui.StartupUI.DismissForAutomatedTest();
        if (ui.NavigationUI == null) { Finish(false, "Nexus indisponível no fluxo de toque."); yield break; }
        yield return null;
        yield return null;
        Capture(canvas, Path.Combine(folder, "Touch-nexus-16x9.png"), 1280, 720);
        Capture(canvas, Path.Combine(folder, "Touch-nexus-21x9.png"), 2520, 1080);
        GameSaveData save = GameSaveService.Current;
        save.heroes.Clear();
        save.partyHeroIds.Clear();
        HeroInstance first = ModularCharacterChecks.ReviewHero(false);
        HeroInstance second = ModularCharacterChecks.ReviewHero(true);
        first.instanceId += "-touch-check";
        second.instanceId += "-touch-check";
        foreach (HeroInstance hero in new[] { first, second })
        {
            hero.trust = hero.morale = hero.courage = hero.teamwork = 95;
            hero.temperament = HeroTemperament.Disciplined;
            save.heroes.Add(hero);
            save.partyHeroIds.Add(hero.instanceId);
        }
        save.activeMission = null;
        save.missionInProgress = false;
        save.tutorialCompleted = true;
        save.combatControlMode = CombatControlMode.Automatic;
        ui.inventory.NotifyProgressChanged();
        ui.Expedition.StartOrResume();
        yield return null;
        yield return null;
        if (ui.Expedition.Run == null) { Finish(false, "Combate não iniciou no teste móvel."); yield break; }
        Transform enter = canvas.transform.Find("ExpeditionScreen/MissionBriefingPopup/Enter");
        if (enter != null && enter.gameObject.activeInHierarchy)
            enter.GetComponent<Button>().onClick.Invoke();
        else ui.Expedition.AcceptBriefing();
        yield return null;
        Transform secondCard = canvas.transform.Find("ExpeditionScreen/MobileControls/MobileHeroCards/FocusCardsContent/MobileHeroCard1");
        ExpeditionArenaView arena = UnityEngine.Object.FindObjectOfType<ExpeditionArenaView>();
        if (secondCard == null || arena == null)
        { Finish(false, "Mini-cartas de foco ausentes no combate móvel."); yield break; }
        if (secondCard.GetComponent<LayoutElement>().minWidth < 48 ||
            secondCard.Find("HealthTrack/HealthFill") == null ||
            secondCard.Find("ManaTrack/ManaFill") == null ||
            secondCard.Find("EnergyTrack/EnergyFill") == null ||
            secondCard.parent.parent.GetComponent<ScrollRect>() == null)
        { Finish(false, "Cartas móveis sem barras, tamanho mínimo ou rolagem."); yield break; }
        secondCard.GetComponent<Button>().onClick.Invoke();
        if (arena.FocusedHeroId != second.instanceId)
        { Finish(false, "Toque na mini-carta não selecionou o herói para a câmera."); yield break; }
        ui.Expedition.ToggleControlMode();
        yield return null;
        Transform joystick = canvas.transform.Find("ExpeditionScreen/MobileControls/MoveJoystick");
        if (ui.Expedition.AutomaticControl || joystick == null || !joystick.gameObject.activeInHierarchy)
        { Finish(false, "Joystick manual não ficou disponível após troca de modo."); yield break; }
        RectTransform joystickRect = joystick as RectTransform;
        var joystickPointer = new PointerEventData(EventSystem.current)
        {
            pointerId = 3,
            position = RectTransformUtility.WorldToScreenPoint(null,
                joystickRect.TransformPoint(new Vector3(joystickRect.rect.width * 0.3f, 0f, 0f)))
        };
        TouchJoystick touchJoystick = joystick.GetComponent<TouchJoystick>();
        touchJoystick.OnPointerDown(joystickPointer);
        if (GameInput.Move.x < 0.3f)
        { Finish(false, "Joystick por toque não moveu a ação lógica."); yield break; }
        touchJoystick.OnPointerUp(joystickPointer);
        if (GameInput.Move.sqrMagnitude > 0.001f)
        { Finish(false, "Joystick não voltou ao repouso ao soltar."); yield break; }
        ui.Expedition.ToggleControlMode();
        yield return null;
        Capture(canvas, Path.Combine(folder, "Touch-combat-16x9.png"), 1280, 720);
        Capture(canvas, Path.Combine(folder, "Touch-combat-21x9.png"), 2520, 1080);
        if (!ui.Expedition.CaptureArenaFrame(Path.Combine(folder, "Touch-combat-world.png")))
        { Finish(false, "RenderTexture de combate não gerou imagem legível."); yield break; }
        Debug.Log("[V048 Mobile PlayMode] PASSOU: UI móvel, ataque, foco, modo, Nexus, combate e 7 capturas simuladas.");
        Finish(true, "ok");
    }

    static void Capture(Canvas canvas, string path, int width, int height)
    {
        RenderMode previousMode = canvas.renderMode;
        Camera previousCamera = canvas.worldCamera;
        float previousDistance = canvas.planeDistance;
        RenderTexture previousTarget = RenderTexture.active;
        GameObject cameraObject = new GameObject("V048CaptureCamera");
        Camera camera = cameraObject.AddComponent<Camera>();
        RenderTexture target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
        Texture2D frame = new Texture2D(width, height, TextureFormat.RGB24, false);
        try
        {
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.cullingMask = 1 << canvas.gameObject.layer;
            camera.targetTexture = target;
            target.Create();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            Canvas.ForceUpdateCanvases();
            camera.Render();
            RenderTexture.active = target;
            frame.ReadPixels(new Rect(0, 0, width, height), 0, 0, false);
            frame.Apply(false, false);
            File.WriteAllBytes(path, frame.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode = previousMode;
            canvas.worldCamera = previousCamera;
            canvas.planeDistance = previousDistance;
            RenderTexture.active = previousTarget;
            target.Release();
            UnityEngine.Object.Destroy(target);
            UnityEngine.Object.Destroy(frame);
            UnityEngine.Object.Destroy(cameraObject);
        }
    }

    static void Finish(bool passed, string message)
    {
        if (finished) return;
        finished = true;
        exitCode = passed ? 0 : 1;
        if (!passed) Debug.LogError("[V048 Mobile PlayMode] " + message);
        EditorApplication.ExitPlaymode();
    }
}
