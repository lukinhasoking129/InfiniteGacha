using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

[InitializeOnLoad]
public static class V042PlayModeChecks
{
    const string ActiveKey = "InfiniteGacha.V042Play.Active";
    const string StartedKey = "InfiniteGacha.V042Play.Started";
    const string ResultKey = "InfiniteGacha.V042Play.Result";
    const string DeadlineKey = "InfiniteGacha.V042Play.Deadline";

    static V042PlayModeChecks() { if (SessionState.GetBool(ActiveKey, false)) Subscribe(); }

    public static void RunBatch()
    {
        SessionState.SetBool(ActiveKey, true);
        SessionState.SetBool(StartedKey, false);
        SessionState.SetInt(ResultKey, 2);
        SessionState.SetString(DeadlineKey, (EditorApplication.timeSinceStartup + 90d).ToString("R", CultureInfo.InvariantCulture));
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        Subscribe(); EditorApplication.EnterPlaymode();
    }

    static void Subscribe() { EditorApplication.update -= Tick; EditorApplication.update += Tick; }

    static void Tick()
    {
        if (!SessionState.GetBool(ActiveKey, false)) { EditorApplication.update -= Tick; return; }
        if (double.TryParse(SessionState.GetString(DeadlineKey, "0"), NumberStyles.Float, CultureInfo.InvariantCulture,
            out double deadline) && deadline > 0 && EditorApplication.timeSinceStartup > deadline)
        { Debug.LogError("[v0.42 PlayMode] tempo limite excedido."); Finish(3); return; }
        int result = SessionState.GetInt(ResultKey, 2);
        if (result != 2)
        {
            if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return;
            Clear(); EditorApplication.Exit(result); return;
        }
        if (!EditorApplication.isPlaying || SessionState.GetBool(StartedKey, false)) return;
        GachaUI ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (ui == null || ui.NavigationUI == null || ui.StartupUI == null) return;
        SessionState.SetBool(StartedKey, true); ui.StartCoroutine(Validate(ui));
    }

    static IEnumerator Validate(GachaUI ui)
    {
        var issues = new List<string>();
        ui.StartupUI.DismissForAutomatedTest(); yield return null;
        GameSaveData save = GameSaveService.Current;
        save.activeMission = null; save.missionInProgress = false; save.tutorialCompleted = true;
        HeroInstance hero = save.heroes.Find(value => value != null && value.isAlive);
        if (hero == null)
        {
            hero = new HeroInstance { instanceId = "v042-carrier", displayName = "Portador", profession = "Mensageiro",
                isAlive = true, isCombatant = true, starGrade = 1, level = 1, maxHealth = 80, currentHealth = 80,
                strength = 8, intelligence = 6, resistance = 7, agility = 9, attack = 8, defense = 7, focus = 6 };
            save.heroes.Add(hero);
        }
        save.cargoItems = new List<CargoItemInstance>
        {
            new CargoItemInstance { instanceId = "v042-bag", displayName = "Bolsa de cintura de couro", rank = EquipmentRank.E,
                smallConsumableCapacity = 3, mediumConsumableCapacity = 1, generalItemCapacity = 2, protectionPercent = 45 }
        };
        save.potions = new List<PotionInstance>
        {
            new PotionInstance { instanceId = "v042-potion", displayName = "Poção de Cura", type = PotionType.Healing,
                rank = EquipmentRank.D, potency = 20, quantity = 3, carryVersion = 1, size = ConsumableSize.Small, fragilityPercent = 7 }
        };
        hero.equippedCargoId = null; hero.equippedConsumableId = null;
        hero.carriedConsumableIds = new List<string>(); hero.consumableLoadoutVersion = CargoItemRules.CurrentLoadoutVersion;
        CargoItemRules.UpgradeSave(save);

        ui.NavigationUI.Show(NexusPage.Preparation); yield return null;
        Transform canvas = ui.gemsText.GetComponentInParent<Canvas>().transform;
        Button cargo = canvas.Find("PreparationPanel/Cargo")?.GetComponent<Button>();
        Button consumable = canvas.Find("PreparationPanel/Consumable")?.GetComponent<Button>();
        if (cargo == null || consumable == null) issues.Add("Preparação não expôs Item de Carga e Consumíveis.");
        else
        {
            cargo.onClick.Invoke(); yield return null;
            consumable.onClick.Invoke(); consumable.onClick.Invoke(); consumable.onClick.Invoke(); yield return null;
            if (hero.equippedCargoId != "v042-bag" || hero.carriedConsumableIds.Count != 3)
                issues.Add("A bolsa não equipou três doses pequenas pela UI de preparação.");
            Text cargoText = cargo.GetComponentInChildren<Text>();
            if (cargoText == null || !cargoText.text.Contains("3 pequenos")) issues.Add("Capacidade da bolsa não ficou legível na UI.");
        }

        GameObject badgeHost = new GameObject("V042BadgeHost", typeof(RectTransform));
        badgeHost.transform.SetParent(canvas, false);
        HeroClassRules.Refresh(hero);
        HeroClassBadgeUI.Build(badgeHost.transform, hero, Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"),
            new Vector2(0.4f, 0.4f), new Vector2(0.6f, 0.6f), ResultSlot.RarityColor(hero.starGrade));
        Transform badge = badgeHost.transform.Find("ClassEmblem");
        Text code = badge == null ? null : badge.Find("ClassCode")?.GetComponent<Text>();
        if (badge == null || code == null || code.text != "N") issues.Add("Carta não construiu o emblema superior da classe Novato.");
        UnityEngine.Object.Destroy(badgeHost);

        if (issues.Count == 0) Debug.Log("[v0.42 PlayMode] PASSOU: emblema de classe e carga 3x pela preparação.");
        else foreach (string issue in issues) Debug.LogError("[v0.42 PlayMode] " + issue);
        Finish(issues.Count == 0 ? 0 : 1);
    }

    static void Finish(int code)
    {
        SessionState.SetInt(ResultKey, code);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }

    static void Clear()
    {
        SessionState.EraseBool(ActiveKey); SessionState.EraseBool(StartedKey);
        SessionState.EraseInt(ResultKey); SessionState.EraseString(DeadlineKey);
        EditorApplication.update -= Tick;
    }
}
