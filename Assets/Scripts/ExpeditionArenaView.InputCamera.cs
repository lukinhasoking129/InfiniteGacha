using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed partial class ExpeditionArenaView
{
    public void PickTarget(Vector2 screenPosition, Camera eventCamera)
    {
        if (TowerChoicePopup.BlocksInput || current == null || current.phase != MissionPhase.Active || arenaCamera == null) return;
        Vector2 local;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(image.rectTransform, screenPosition, eventCamera, out local)) return;
        Rect bounds = image.rectTransform.rect;
        Vector2 uv = new Vector2((local.x - bounds.xMin) / bounds.width, (local.y - bounds.yMin) / bounds.height);
        bool automatic = GameSaveService.Current.combatControlMode == CombatControlMode.Automatic;
        if (automatic)
        {
            CombatUnit focused = null;
            float heroBest = 0.09f;
            foreach (CombatUnit hero in current.heroes)
            {
                if (hero.hp <= 0 || !TowerChallengeRules.IsDeployed(current, hero)) continue;
                Vector3 projected = arenaCamera.WorldToViewportPoint(world.transform.position + new Vector3(hero.x, 0.9f, hero.z));
                float distance = Vector2.Distance(uv, new Vector2(projected.x, projected.y));
                if (projected.z > 0 && distance < heroBest) { heroBest = distance; focused = hero; }
            }
            if (focused != null)
            {
                SetCameraFocus(focused.id);
                return;
            }
        }
        CombatUnit selected = null;
        float best = 0.09f;
        foreach (CombatUnit enemy in current.enemies)
        {
            if (enemy.hp <= 0) continue;
            Vector3 projected = arenaCamera.WorldToViewportPoint(world.transform.position + new Vector3(enemy.x, 0.8f, enemy.z));
            float distance = Vector2.Distance(uv, new Vector2(projected.x, projected.y));
            if (projected.z > 0 && distance < best) { best = distance; selected = enemy; }
        }
        if (selected != null) controller.SelectTarget(selected.id);
    }

    public void OrbitCamera(Vector2 pointerDelta)
    {
        if (TowerChoicePopup.BlocksInput || !Visible || arenaCamera == null) return;
        cameraYaw = Mathf.Repeat(cameraYaw + pointerDelta.x * 0.28f, 360f);
        float minPitch = GameSaveService.Current.combatCameraMode == CombatCameraMode.ThirdPerson ? 10f : 24f;
        float maxPitch = GameSaveService.Current.combatCameraMode == CombatCameraMode.ThirdPerson ? 62f : 76f;
        cameraPitch = Mathf.Clamp(cameraPitch - pointerDelta.y * 0.20f, minPitch, maxPitch);
    }

    public void ZoomCamera(float wheelDelta)
    {
        if (TowerChoicePopup.BlocksInput || !Visible || arenaCamera == null || Mathf.Abs(wheelDelta) < 0.001f) return;
        cameraZoom = Mathf.Clamp(cameraZoom * Mathf.Pow(0.86f, wheelDelta), 0.52f, 1.85f);
    }

    public void CycleCameraFocus(int direction)
    {
        if (current == null || current.phase != MissionPhase.Active || direction == 0) return;
        var alive = current.heroes.FindAll(hero => hero.hp > 0 && TowerChallengeRules.IsDeployed(current, hero));
        if (alive.Count == 0) { cameraFocusHeroId = null; return; }
        int index = alive.FindIndex(hero => hero.id == cameraFocusHeroId);
        if (index < 0) index = 0;
        else index = (index + (direction < 0 ? -1 : 1) + alive.Count) % alive.Count;
        SetCameraFocus(alive[index].id);
    }

    void ToggleEnemyIdentity()
    {
        showEnemyIdentity = !showEnemyIdentity;
        if (enemyIdentityButton != null)
            enemyIdentityButton.GetComponentInChildren<Text>().text = showEnemyIdentity ? "INIMIGOS: NOME/NÍVEL" : "INIMIGOS: OCULTOS";
    }

    void ToggleIntel()
    {
        intelExpanded = !intelExpanded;
        if (intelToggleButton != null)
            intelToggleButton.GetComponentInChildren<Text>().text = intelExpanded ? "RESUMIR INTEL" : "ABRIR INTEL";
    }

    public void SetCameraFocus(string heroId)
    {
        if (current == null || current.heroes.Find(hero => hero.id == heroId && hero.hp > 0 && TowerChallengeRules.IsDeployed(current, hero)) == null) return;
        cameraFocusHeroId = heroId;
    }

    public void Close() { combatChoices?.Close(); combatHud?.ReleaseMission(); GameInput.Touch.Reset(); if (screen != null) screen.SetActive(false); ReleaseWorld(); current = null; }

    void ReleaseWorld()
    {
        if (CombatPresentationController.Instance != null) CombatPresentationController.Instance.ResetPresentation();
        foreach (Actor actor in actors.Values)
        {
            if (actor.label != null) Destroy(actor.label.gameObject);
            if (actor.vitals != null) Destroy(actor.vitals.gameObject);
        }
        actors.Clear();
        if (world != null) { world.SetActive(false); Destroy(world); world = null; }
        floorSurface = null;
        floorArtworkSurface = null;
        objectiveMarker = null;
        objectiveRoot = null;
        tacticalNavMesh = null;
        objectiveStageShown = -1;
        guaranteedGroundTileCount = 0;
        cameraFocusReady = false;
        cameraFocusHeroId = null;
        if (image != null) image.texture = null;
        if (battlefieldBackdrop != null) battlefieldBackdrop.texture = null;
        if (texture != null) { texture.Release(); Destroy(texture); texture = null; }
        foreach (Material mat in materials) if (mat != null) Destroy(mat);
        materials.Clear();
        surfaceMaterials.Clear(); glowMaterials.Clear();
        focusRingMaterial=null; selectionRingMaterial=null;
        visibleActorIds.Clear(); removedActorIds.Clear();
        foreach (Texture2D generated in generatedTextures) if (generated != null) Destroy(generated);
        generatedTextures.Clear();
        floorTextureStatus = "não criada";
        activeFloorTexture = null;
    }

}
