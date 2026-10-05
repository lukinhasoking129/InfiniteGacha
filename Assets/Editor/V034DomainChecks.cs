using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// Regression checks for compact secondary weapons, skill lineage, scalable
/// floors, enemy command and supplemental skill books.
public static class V034DomainChecks
{
    [MenuItem("Infinite Gacha/Validar regras v0.34.0")]
    public static void RunMenu() { Debug.Log("[v0.34] PASSOU: " + RunAll() + " verificações."); }

    public static void RunBatch()
    {
        try { Debug.Log("[v0.34] PASSOU: " + RunAll() + " verificações."); EditorApplication.Exit(0); }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }

    static int RunAll()
    {
        int checks = 0;
        GameSaveData save = Save(934017);
        HeroInstance hero = Hero("v034-hero", "Tessa Vale");
        save.heroes.Add(hero);
        save.nexusBuildings.Add(Building("shop", NexusBuildingType.CombatShop, 3, 4));

        EquipmentInstance longSpear = EquipmentGachaRules.CreateCraftedItem(save, EquipmentKind.Weapon, HeroWeapon.Spear,
            HeroArmor.None, EquipmentRank.D, EquipmentRankModifier.Standard, 101, "Teste", "Sucesso",
            RankedMaterialKind.IronOre, RankedMaterialKind.Wood);
        EquipmentInstance shortSpear = EquipmentGachaRules.CreateCraftedItem(save, EquipmentKind.Weapon, HeroWeapon.ShortSpear,
            HeroArmor.None, EquipmentRank.D, EquipmentRankModifier.Standard, 102, "Teste", "Sucesso",
            RankedMaterialKind.IronOre, RankedMaterialKind.Wood);
        Check(!EquipmentGachaRules.Equip(save, hero.instanceId, longSpear.instanceId, EquipmentSlot.StoredSecondary, out string message) &&
            message == GameText.Get("equipment79.notStorable", GameText.Arg("weapon", CampaignRules.WeaponName(longSpear.weapon))) &&
            EquipmentGachaRules.Equip(save, hero.instanceId, shortSpear.instanceId,
                EquipmentSlot.StoredSecondary, out message),
            "A arma guardada aceitou arma longa ou rejeitou a lança curta.", ref checks);

        HeroInstance fusion = Hero("fusion-guard-fix", "Orin");
        fusion.abilities.Clear(); fusion.skills.Clear(); fusion.skillGenerationVersion = HeroSkillRules.CurrentVersion;
        HeroSkillRules.AddDevelopedAbility(fusion, "Proficiência com espada básica", "Proficiência de arma", "Espada", "Teste");
        HeroSkillRules.AddDevelopedAbility(fusion, "Esgrima de duelo básica", "Técnica combinada", "Duelo", "Teste");
        HeroSkillRules.AddDevelopedAbility(fusion, "Proficiência com armas de impacto básica", "Proficiência de arma", "Impacto", "Teste");
        Check(!HeroSkillRules.TryCombineCompatibleSkills(fusion, out message) && fusion.abilities.Count == 3 &&
            HeroSkillRules.HasAbility(fusion, "Esgrima de duelo básica") &&
            HeroSkillRules.HasAbility(fusion, "Proficiência com armas de impacto básica"),
            "Esgrima/impacto ainda foram assimilados como se existisse escudo.", ref checks);

        HeroInstance migrated = Hero("fusion-migration", "Rell");
        migrated.abilities = new List<HeroSkillInstance>
        {
            new HeroSkillInstance { displayName = "Bastião de impacto básico", level = 2, category = "Proficiência combinada",
                fusionDepth = 1, assimilatedAbilityNames = new List<string> { "Esgrima de duelo básica", "Proficiência com armas de impacto básica" } }
        };
        migrated.skills.Clear(); migrated.skillGenerationVersion = HeroSkillRules.CurrentVersion - 1;
        HeroSkillRules.Ensure(migrated);
        Check(HeroSkillRules.HasAbility(migrated, "Esgrima de duelo básica") &&
            HeroSkillRules.HasAbility(migrated, "Proficiência com armas de impacto básica") &&
            !HeroSkillRules.HasAbility(migrated, "Bastião de impacto básico"),
            "A migração não recuperou as duas técnicas da fusão inválida.", ref checks);

        save.gems = 800;
        CombatShopBook riding = new List<CombatShopBook>(CombatShopRules.All).Find(book => book.skillName == "Hipismo Iniciante");
        Check(CombatShopRules.Buy(save, hero, riding, out message) && save.gems == 300 &&
            HeroSkillRules.HasAbility(hero, "Hipismo Iniciante") &&
            hero.abilities.Find(skill => skill.displayName == "Hipismo Iniciante").description.Contains("montaria"),
            "A Loja de Combate não vendeu o livro de Hipismo com a descrição correta.", ref checks);

        GameSaveData equipmentSave = Save(11881); equipmentSave.gold = 1000000;
        Check(EquipmentGachaRules.Pull(equipmentSave, 4000, out List<EquipmentInstance> results, out message),
            "Invocação de teste de equipamentos falhou.", ref checks);
        int low = results.FindAll(item => item.rank == EquipmentRank.F).Count;
        int exceptional = results.FindAll(item => item.rank >= EquipmentRank.A).Count;
        Check(low > 3000 && exceptional < 12, "As novas chances do gacha de itens ainda distribuem ranks altos demais.", ref checks);

        bool foundInterior = false, foundCity = false;
        for (int floor = 1; floor <= TowerRules.MaxFloor; floor++)
        {
            TowerFloorRecord record = TowerRules.Record(save, floor, true);
            foundInterior |= record.mapScale == MissionMapScale.Interior;
            foundCity |= record.mapScale == MissionMapScale.City;
            MissionRun first = MissionSimulation.Create(new List<HeroInstance> { hero }, record.seed, floor, save);
            MissionRun replay = MissionSimulation.Create(new List<HeroInstance> { hero }, record.seed, floor, save);
            Check(first.mapScale == replay.mapScale && first.mapHalfWidth == replay.mapHalfWidth && first.mapHalfDepth == replay.mapHalfDepth,
                "O replay alterou a escala do andar " + floor + ".", ref checks);
        }
        Check(foundInterior && foundCity, "A campanha de teste não gerou tanto interiores quanto cidades inteiras.", ref checks);

        save.worldEnemyArchetype = WorldEnemyArchetype.Goblins;
        TowerFloorRecord highRecord = TowerRules.Record(save, 80, true);
        highRecord.enemyArchetype = WorldEnemyArchetype.Goblins;
        MissionRun high = MissionSimulation.Create(new List<HeroInstance> { hero }, highRecord.seed, 80, save);
        Check(high.enemies.Exists(enemy => enemy.enemyCommander && enemy.level >= 80) && !string.IsNullOrWhiteSpace(high.enemyLeaderId),
            "O andar alto não criou líder inimigo com nível interno.", ref checks);
        Check(high.enemies.Exists(enemy => enemy.enemyVariant != EnemyVariant.Standard),
            "A facção goblin de andar alto não recebeu criatura avançada.", ref checks);

        CombatUnit target = high.enemies[0];
        target.hp = Math.Max(1, target.maxHp / 3); target.lastVitalPoint = VitalPoint.LeftArm;
        bool injured = false;
        for (int attempt = 0; attempt < 80 && !injured; attempt++)
        { target.injuryHitCount = attempt; MissionSimulation.TryApplyCombatInjury(high, target, Math.Max(8, target.maxHp / 5)); injured = target.combatInjury != CombatInjury.None; }
        Check(injured && target.combatInjury != CombatInjury.None, "Pontos vitais não produziram lesão em uma unidade inimiga.", ref checks);
        return checks;
    }

    static GameSaveData Save(int seed)
    {
        var save = new GameSaveData { worldSeed = seed, tutorialCompleted = true, tutorialStage = (int)TutorialStage.Completed };
        WorldGenerationRules.UpgradeSave(save);
        return save;
    }

    static NexusBuildingState Building(string id, NexusBuildingType type, int x, int z) =>
        new NexusBuildingState { instanceId = id, type = type, gridX = x, gridZ = z, level = 1 };

    static HeroInstance Hero(string id, string name)
    {
        var hero = new HeroInstance { instanceId = id, displayName = name, profession = "Batedor", role = HeroRole.Ranger,
            starGrade = 3, level = 12, maxHealth = 130, currentHealth = 130, strength = 24, intelligence = 18,
            resistance = 22, agility = 27, focus = 18, willpower = 20, morale = 72, courage = 65, teamwork = 62, isAlive = true };
        HeroIdentityRules.UpgradeHero(hero);
        return hero;
    }

    static void Check(bool condition, string message, ref int checks)
    { if (!condition) throw new InvalidOperationException(message); checks++; }
}
