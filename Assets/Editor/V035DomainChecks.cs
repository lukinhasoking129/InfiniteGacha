using System;
using System.Linq;
using UnityEditor;

/// Regression checks for the menu-only Combat Shop and v0.35 layout migration.
public static class V035DomainChecks
{
    [MenuItem("Infinite Gacha/Validar regras v0.35.0")]
    public static void RunMenu() { UnityEngine.Debug.Log("[v0.35] PASSOU: " + RunAll() + " verificações."); }

    public static void RunBatch()
    {
        try { UnityEngine.Debug.Log("[v0.35] PASSOU: " + RunAll() + " verificações."); EditorApplication.Exit(0); }
        catch (Exception exception) { UnityEngine.Debug.LogException(exception); EditorApplication.Exit(1); }
    }

    static int RunAll()
    {
        int checks = 0;
        Check(NexusBuildingCatalog.IsRetired(NexusBuildingType.CombatShop) &&
            !NexusBuildingCatalog.All.Any(definition => definition.type == NexusBuildingType.CombatShop),
            "A Loja de Combate ainda aparece como construção.", ref checks);

        var migrated = new GameSaveData { worldSeed = 3501, nexusLayoutVersion = 11, nexusMaterials = 0, gems = 0 };
        migrated.nexusBuildings.Add(new NexusBuildingState
        {
            instanceId = "old-shop", type = NexusBuildingType.CombatShop, level = 2,
            gridX = 3, gridZ = 3, storedGold = 17, storedMaterials = 9
        });
        NexusBaseRules.EnsureLayout(migrated);
        Check(NexusBaseRules.FindFirst(migrated, NexusBuildingType.CombatShop) == null &&
            migrated.nexusMaterials >= 28 && migrated.gems >= 8 && migrated.gold >= 17,
            "A loja construída anteriormente não foi removida com reembolso seguro.", ref checks);

        var save = new GameSaveData { worldSeed = 3502, tutorialCompleted = true, gems = 700 };
        WorldGenerationRules.UpgradeSave(save);
        var hero = new HeroInstance
        {
            instanceId = "shop-menu-hero", displayName = "Iria", profession = "Cartógrafa",
            role = HeroRole.Support, starGrade = 2, level = 4, maxHealth = 80, currentHealth = 80,
            strength = 12, intelligence = 18, resistance = 14, agility = 15, focus = 19,
            willpower = 17, isAlive = true
        };
        HeroIdentityRules.UpgradeHero(hero);
        save.heroes.Add(hero);
        CombatShopBook riding = CombatShopRules.All.First(book => book.skillName == "Hipismo Iniciante");
        Check(CombatShopRules.Buy(save, hero, riding, out string message) && save.gems == 200 &&
            HeroSkillRules.HasAbility(hero, "Hipismo Iniciante"),
            "A loja global ainda exige uma construção para vender o livro.", ref checks);
        Check(message.Contains("estudou"), "A confirmação da compra global está incompleta.", ref checks);
        return checks;
    }

    static void Check(bool condition, string message, ref int checks)
    {
        if (!condition) throw new InvalidOperationException(message);
        checks++;
    }
}
