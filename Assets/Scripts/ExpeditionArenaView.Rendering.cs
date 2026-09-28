using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed partial class ExpeditionArenaView
{
    void ApplyCamera(MissionRun run)
    {
        if (arenaCamera == null || world == null || run == null) return;
        GameSaveData save = GameSaveService.Current;
        if (save.isometricCameraQuarterTurns != lastSavedQuarterTurns)
        {
            int oldQuarter = lastSavedQuarterTurns;
            lastSavedQuarterTurns = save.isometricCameraQuarterTurns;
            cameraYaw = Mathf.Repeat(cameraYaw + Mathf.DeltaAngle(oldQuarter * 90f, lastSavedQuarterTurns * 90f), 360f);
        }
        CombatUnit leader = FocusedHero(run) ?? MissionSimulation.Controlled(run) ?? run.heroes.Find(hero => hero.hp > 0);
        Vector3 desiredFocus = leader == null ? Vector3.zero : new Vector3(leader.x, 0, leader.z);
        if (!cameraFocusReady)
        {
            smoothedCameraFocus = desiredFocus;
            cameraFocusReady = true;
        }
        else
        {
            float follow = 1f - Mathf.Exp(PresentationDelta * -6.5f);
            smoothedCameraFocus = Vector3.Lerp(smoothedCameraFocus, desiredFocus, follow);
        }
        Vector3 focus = smoothedCameraFocus;
        if (save.combatCameraMode == CombatCameraMode.ThirdPerson)
        {
            cameraPitch = Mathf.Clamp(cameraPitch, 10f, 62f);
            Vector3 forward = Quaternion.Euler(0, cameraYaw, 0) * Vector3.forward;
            arenaCamera.orthographic = false;
            arenaCamera.fieldOfView = 50f;
            Vector3 orbit = Quaternion.Euler(cameraPitch, cameraYaw, 0) * Vector3.back * (8.0f * cameraZoom);
            arenaCamera.transform.localPosition = focus + orbit;
            arenaCamera.transform.LookAt(world.transform.position + focus + forward * (2.8f * cameraZoom) + Vector3.up * 1.15f);
        }
        else
        {
            // Elevated perspective keeps tactical readability while giving
            // characters, trees and ruins the depth expected from a modern
            // anime RPG. The saved quarter-turn still rotates this view.
            arenaCamera.orthographic = !run.openWorld;
            arenaCamera.fieldOfView = 42f;
            cameraPitch = Mathf.Clamp(cameraPitch, 24f, 76f);
            if (!run.openWorld) arenaCamera.orthographicSize = 9.4f * cameraZoom;
            Vector3 offset = Quaternion.Euler(cameraPitch, cameraYaw, 0) * Vector3.back * (21.75f * cameraZoom);
            Vector3 cameraFocus = run.openWorld ? focus : focus * 0.25f;
            arenaCamera.transform.localPosition = cameraFocus + offset;
            arenaCamera.transform.LookAt(world.transform.position + cameraFocus + Vector3.up * 0.45f);
        }
    }

    void EnsureCameraFocus(MissionRun run, bool automatic)
    {
        if (run == null) { cameraFocusHeroId = null; return; }
        CombatUnit controlled = MissionSimulation.Controlled(run);
        if (!automatic && controlled != null)
            cameraFocusHeroId = controlled.id;
        if (run.heroes.Find(hero => hero.id == cameraFocusHeroId && hero.hp > 0 && TowerChallengeRules.IsDeployed(run, hero)) == null)
            cameraFocusHeroId = controlled != null && TowerChallengeRules.IsDeployed(run, controlled) ? controlled.id :
                run.heroes.Find(hero => hero.hp > 0 && TowerChallengeRules.IsDeployed(run, hero))?.id;
    }

    CombatUnit FocusedHero(MissionRun run)
    {
        return run == null ? null : run.heroes.Find(hero => hero.id == cameraFocusHeroId && hero.hp > 0 && TowerChallengeRules.IsDeployed(run, hero));
    }

    static int AliveHeroCount(MissionRun run)
    {
        int count = 0;
        if (run != null) for (int i = 0; i < run.heroes.Count; i++) if (run.heroes[i].hp > 0) count++;
        return count;
    }

    GameObject Primitive(string objectName, Transform parent, PrimitiveType type, Vector3 position, Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = objectName; obj.layer = worldLayer;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position; obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = Material(color);
        StylizedBiomeMeshesP22.Apply(obj, objectName);
        Collider collider = obj.GetComponent<Collider>();
        if (collider != null) { collider.enabled = false; Destroy(collider); }
        return obj;
    }

    GameObject ObstaclePrimitive(string objectName, PrimitiveType type, Vector3 position, Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = objectName;
        obj.layer = worldLayer;
        obj.transform.SetParent(world.transform, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = Material(color);
        StylizedBiomeMeshesP22.Apply(obj, objectName);
        return obj;
    }

    GameObject GlowPrimitive(string objectName, PrimitiveType type, Vector3 position, Vector3 scale, Color color, float intensity)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = objectName;
        obj.layer = worldLayer;
        obj.transform.SetParent(world.transform, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = GlowMaterial(color, intensity);
        Collider collider = obj.GetComponent<Collider>();
        if (collider != null) { collider.enabled = false; Destroy(collider); }
        bool floating = objectName.Contains("Orb") || objectName.Contains("Crystal") || objectName.Contains("Rune") ||
            objectName.Contains("Sigil") || objectName.Contains("Shard") || objectName.Contains("Beacon");
        if (floating)
            obj.AddComponent<AnimeWorldMotion>().Configure(0.025f, 0.025f, 12f, objectName.GetHashCode() * 0.0003f);
        return obj;
    }

    static Color RoleColor(HeroRole role)
    {
        switch (role)
        {
            case HeroRole.Guardian: return new Color(0.3f, 0.55f, 0.95f);
            case HeroRole.Support: return new Color(0.25f, 0.95f, 0.55f);
            case HeroRole.Arcanist: return new Color(0.7f, 0.4f, 1);
            case HeroRole.Ranger: return new Color(0.3f, 0.85f, 0.85f);
            default: return new Color(0.95f, 0.72f, 0.3f);
        }
    }

    static Color RoomColor(TowerRoomType type)
    {
        switch (type)
        {
            case TowerRoomType.Elite: return new Color(0.24f, 0.12f, 0.17f);
            case TowerRoomType.Boss: return new Color(0.23f, 0.10f, 0.28f);
            default: return new Color(0.12f, 0.21f, 0.25f);
        }
    }

    static Color BattlefieldColor(BattlefieldType type)
    {
        switch (type)
        {
            case BattlefieldType.OpenPlains: return new Color(0.20f, 0.34f, 0.15f);
            case BattlefieldType.Forest: return new Color(0.08f, 0.22f, 0.13f);
            case BattlefieldType.BurningVillage: return new Color(0.27f, 0.10f, 0.06f);
            case BattlefieldType.Cavern: return new Color(0.10f, 0.15f, 0.24f);
            case BattlefieldType.Swamp: return new Color(0.11f, 0.22f, 0.18f);
            case BattlefieldType.FrozenPass: return new Color(0.35f, 0.52f, 0.62f);
            default: return new Color(0.20f, 0.21f, 0.22f);
        }
    }

    static RectTransform Rect(string name, Transform parent, float x0, float y0, float x1, float y1)
    {
        var obj = new GameObject(name, typeof(RectTransform)); obj.layer = parent.gameObject.layer;
        obj.transform.SetParent(parent, false);
        var rect = obj.GetComponent<RectTransform>();
        SummonResultsView.Stretch(rect, new Vector2(x0, y0), new Vector2(x1, y1));
        return rect;
    }

    Text Label(Transform parent, string name, string caption, float x0, float y0, float x1, float y1, int size)
    {
        Text text = Rect(name, parent, x0, y0, x1, y1).gameObject.AddComponent<Text>();
        text.font = font; text.fontSize = size; text.text = caption; text.color = new Color(0.88f, 0.95f, 1);
        text.alignment = TextAnchor.MiddleLeft; text.raycastTarget = false; text.supportRichText = false;
        Shadow shadow = text.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.82f);
        shadow.effectDistance = new Vector2(1.2f, -1.2f);
        return text;
    }

    Button Button(Transform parent, string name, string caption, float x0, float y0, float x1, float y1, UnityAction action)
    {
        GameObject template = Resources.Load<GameObject>("UI/Prefabs/ActionButtonP22");
        RectTransform rect = template == null ? Rect(name, parent, x0, y0, x1, y1) :
            Object.Instantiate(template, parent).GetComponent<RectTransform>();
        rect.name = name;
        rect.gameObject.layer = parent.gameObject.layer;
        SummonResultsView.Stretch(rect, new Vector2(x0, y0), new Vector2(x1, y1));
        Image background = rect.GetComponent<Image>() ?? rect.gameObject.AddComponent<Image>();
        background.color = new Color(0.07f, 0.20f, 0.31f);
        Outline outline = rect.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.16f, 0.62f, 0.82f, 0.68f);
        outline.effectDistance = new Vector2(1.2f, -1.2f);
        Button button = rect.GetComponent<Button>() ?? rect.gameObject.AddComponent<Button>(); button.targetGraphic = background;
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.18f, 1.18f, 1.18f, 1f);
        colors.pressedColor = new Color(0.66f, 0.82f, 0.92f, 1f);
        colors.disabledColor = new Color(0.38f, 0.42f, 0.48f, 0.65f);
        colors.colorMultiplier = 1f;
        button.colors = colors;
        button.navigation = new Navigation { mode = Navigation.Mode.None }; button.onClick.AddListener(action);
        Text label = template == null ? Label(rect, "Label", caption, 0.02f, 0, 0.98f, 1, 13) :
            rect.GetComponentInChildren<Text>();
        label.name = "Label";
        label.text = caption;
        label.font = font;
        AnimeUiTheme uiTheme = Resources.Load<AnimeUiTheme>("UI/AnimeUiThemeP22");
        label.fontSize = uiTheme == null ? 17 : uiTheme.actionFontSize;
        SummonResultsView.Stretch(label.rectTransform, new Vector2(.02f, 0), new Vector2(.98f, 1));
        label.alignment = TextAnchor.MiddleCenter;
        label.resizeTextForBestFit = true; label.resizeTextMinSize = 12; label.resizeTextMaxSize = label.fontSize;
        return button;
    }

    void OnDestroy() { ReleaseWorld(); if (screen != null) Destroy(screen); }
}
