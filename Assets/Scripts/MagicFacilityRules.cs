using System;
using System.Collections.Generic;
using System.Text;

public enum PotionType { Healing, Mana, Energy, FireResistance, PainResistance, Composure, PoisonCoating }

[Serializable]
public sealed class PotionInstance
{
    public string instanceId;
    public PotionType type;
    public string displayName;
    public EquipmentRank rank;
    public int potency;
    public float durationSeconds;
    public int quantity = 1;
    public string craftedBy;
    public int carryVersion;
    public ConsumableSize size;
    public int fragilityPercent;
}

[Serializable]
public sealed class PotionCraftingRequest
{
    public PotionType type;
    public RankedMaterialKind primaryMaterial = RankedMaterialKind.LowWaterAttributeStone;
    public RankedMaterialKind catalyst = RankedMaterialKind.ArcaneFiber;
    public CraftingMode mode;
    public CraftingDifficulty difficulty = CraftingDifficulty.Normal;
}

[Serializable]
public sealed class PotionCraftingPreview
{
    public int successChance, goldCost, facilityLevel, artisanLevel, penaltyTotal;
    public RankedMaterialKind primaryMaterial, catalyst;
    public EquipmentRank expectedRank;
    public string formulaName;
    public List<string> factors = new List<string>();

    public string Summary()
    {
        var text = new StringBuilder();
        text.Append("FÓRMULA • ").Append(formulaName).Append("\nCHANCE DE SUCESSO • ").Append(successChance).Append("%\n");
        text.Append("QUALIDADE PREVISTA • ").Append(expectedRank).Append("\nCUSTO • ").Append(goldCost).Append(" ouro • ")
            .Append(RankedMaterialRules.MaterialLabel(primaryMaterial)).Append(" x2 + ")
            .Append(RankedMaterialRules.MaterialLabel(catalyst)).Append(" x1\n");
        foreach (string factor in factors) text.Append("• ").Append(factor).Append('\n');
        return text.ToString().TrimEnd();
    }
}

[Serializable]
public sealed class PotionManualSession
{
    public int seed, lives, targetSteps, inputSymbols;
    public float timeLimit;
    public CraftingMinigameType minigame;
    public int[] solution;
    public PotionCraftingRequest request;
    public PotionCraftingPreview preview;
}

public static class MagicFacilityRules
{
    public static NexusBuildingState AlchemyFacility(GameSaveData save)
    {
        NexusBuildingState hall = NexusBaseRules.FindFirst(save, NexusBuildingType.MagicHall);
        return hall ?? NexusBaseRules.FindFirst(save, NexusBuildingType.AlchemyLaboratory);
    }

    public static PotionCraftingPreview Preview(GameSaveData save, PotionCraftingRequest request)
    {
        var result = new PotionCraftingPreview();
        if (request == null) return result;
        NexusBuildingState facility = AlchemyFacility(save);
        result.facilityLevel = facility == null ? 0 : facility.level;
        result.primaryMaterial = request.primaryMaterial;
        result.catalyst = request.catalyst;
        result.formulaName = PotionName(request.type);
        if (request.type == PotionType.PoisonCoating) result.factors.Add(GameText.Get("tower58.poisonFormula"));
        result.artisanLevel = BestAlchemyAptitude(save, facility, out string artisan);
        int materialRank = Math.Max((int)RankedMaterialRules.FixedRank(request.primaryMaterial),
            (int)RankedMaterialRules.FixedRank(request.catalyst));
        result.expectedRank = (EquipmentRank)Math.Max(0, Math.Min((int)EquipmentRank.Z,
            (materialRank * 2 + Math.Max(0, result.facilityLevel - 1)) / 3));
        result.goldCost = 55 + materialRank * 38 + (int)request.difficulty * 15;
        int chance = 42 + result.facilityLevel * 5 + result.artisanLevel * 4;
        if (IsSynergistic(request.type, request.primaryMaterial))
        { chance += 16; result.factors.Add("Material primário compatível: +16%."); }
        else { chance -= 12; result.penaltyTotal += 12; result.factors.Add("Material primário pouco compatível: -12%."); }
        if (request.catalyst == RankedMaterialKind.ArcaneFiber || request.catalyst == RankedMaterialKind.EtherCrystal ||
            request.catalyst == RankedMaterialKind.MonsterCore)
        { chance += 8; result.factors.Add("Catalisador arcano estável: +8%."); }
        else { chance -= 8; result.penaltyTotal += 8; result.factors.Add("Catalisador instável: -8%."); }
        if (result.facilityLevel <= 0) { chance = 0; result.penaltyTotal += 100; result.factors.Add("Requer Laboratório de Alquimia ou Salão Mágico."); }
        else result.factors.Add("Instalação nível " + result.facilityLevel + ": +" + result.facilityLevel * 5 + "%.");
        if (result.artisanLevel <= 0) { chance -= 18; result.penaltyTotal += 18; result.factors.Add("Sem alquimista-chefe: -18%."); }
        else result.factors.Add("Alquimista " + artisan + " nível " + result.artisanLevel + ": +" + result.artisanLevel * 4 + "%.");
        int researchBonus = Math.Min(25, NexusResearchRules.FacilityPerformancePercent(save) / 2);
        if (researchBonus > 0)
        { chance += researchBonus; result.factors.Add("Pesquisa de Performance das Instalações: +" + researchBonus + "%."); }
        result.successChance = Math.Max(0, Math.Min(96, chance));
        return result;
    }

    public static bool CanBegin(GameSaveData save, PotionCraftingRequest request, out PotionCraftingPreview preview, out string message)
    {
        preview = Preview(save, request);
        if (save == null || request == null) { message = "Fórmula inválida."; return false; }
        if (request.primaryMaterial == RankedMaterialKind.AdventStone || request.catalyst == RankedMaterialKind.AdventStone)
        { message = DungeonText.Source("adventFuture"); return false; }
        if (save.activeMission != null) { message = "Retorne da missão antes de operar o laboratório."; return false; }
        if (preview.facilityLevel <= 0) { message = "Construa o Laboratório de Alquimia ou o Salão Mágico."; return false; }
        if (save.gold < preview.goldCost) { message = "Faltam " + (preview.goldCost - save.gold) + " ouro."; return false; }
        if (RankedMaterialRules.Count(save, request.primaryMaterial, EquipmentRank.F) < 2)
        { message = "A fórmula exige " + RankedMaterialRules.MaterialLabel(request.primaryMaterial) + " x2."; return false; }
        if (RankedMaterialRules.Count(save, request.catalyst, EquipmentRank.F) < 1)
        { message = "A fórmula exige " + RankedMaterialRules.MaterialLabel(request.catalyst) + " x1."; return false; }
        message = "Fórmula pronta para confirmação.";
        return true;
    }

    public static bool TryAutomatic(GameSaveData save, PotionCraftingRequest request, out string message)
    {
        if (!CanBegin(save, request, out PotionCraftingPreview preview, out message)) return false;
        int seed = ConsumeAndSeed(save, request, preview);
        var random = new DeterministicRandom(seed);
        int roll = random.Range(0, 100);
        if (roll >= preview.successChance)
        { message = roll < Math.Min(100, preview.successChance + 28) ? "Resultado instável: os reagentes foram consumidos sem formar uma dose segura." : "Falha total na síntese alquímica."; return true; }
        bool super = roll < Math.Max(2, preview.successChance / 10);
        PotionInstance potion = CreatePotion(save, request, preview, super, seed);
        GameEventBus.Publish(new ItemCrafted(potion.instanceId,
            super ? CraftingResultGrade.SuperSuccess : CraftingResultGrade.Success));
        message = (super ? "SUPER SUCESSO • " : "SUCESSO • ") + potion.displayName + " " + potion.rank + " criado.";
        return true;
    }

    public static bool TryBeginManual(GameSaveData save, PotionCraftingRequest request, out PotionManualSession session, out string message)
    {
        session = null;
        if (!CanBegin(save, request, out PotionCraftingPreview preview, out message)) return false;
        int seed = ConsumeAndSeed(save, request, preview);
        var random = new DeterministicRandom(seed);
        int difficulty = Math.Max(0, Math.Min(4, (int)request.difficulty));
        int target = 4 + difficulty * 2 + preview.penaltyTotal / 18;
        int symbols = difficulty <= 1 ? 4 : difficulty <= 3 ? 5 : 6;
        int[] solution = new int[target];
        for (int i = 0; i < solution.Length; i++) solution[i] = random.Range(0, symbols);
        int chosen = save.lastCraftingMinigame < 0 ? random.Range(0, 4) : (save.lastCraftingMinigame + 1) % 4;
        save.lastCraftingMinigame = chosen;
        session = new PotionManualSession
        {
            seed = seed, request = Clone(request), preview = preview, minigame = (CraftingMinigameType)chosen,
            lives = Math.Max(1, 4 - difficulty - preview.penaltyTotal / 36),
            timeLimit = Math.Max(12f, 46f - difficulty * 6f - preview.penaltyTotal * 0.12f),
            targetSteps = target, inputSymbols = symbols, solution = solution
        };
        message = EquipmentCraftingRules.MinigameName(session.minigame) + " • " + session.timeLimit.ToString("0") + "s.";
        return true;
    }

    public static string CompleteManual(GameSaveData save, PotionManualSession session, int correctSteps, bool completed, bool perfect)
    {
        if (save == null || session == null) return "Sessão alquímica inválida.";
        float progress = session.targetSteps <= 0 ? 0 : correctSteps / (float)session.targetSteps;
        if (!completed && progress < 0.60f) return "Falha total: a mistura se perdeu.";
        if (!completed) return "Resultado instável: a mistura não se tornou uma poção utilizável.";
        PotionInstance potion = CreatePotion(save, session.request, session.preview, perfect, session.seed);
        GameEventBus.Publish(new ItemCrafted(potion.instanceId,
            perfect ? CraftingResultGrade.SuperSuccess : CraftingResultGrade.Success));
        return (perfect ? "SUPER SUCESSO • " : "SUCESSO • ") + potion.displayName + " " + potion.rank + " criado.";
    }

    public static PotionInstance Find(GameSaveData save, string id) => save == null || save.potions == null ? null :
        save.potions.Find(item => item != null && item.instanceId == id && item.quantity > 0);

    public static bool Equip(GameSaveData save, HeroInstance hero, string potionId, out string message)
    {
        PotionInstance potion = Find(save, potionId);
        if (save == null || hero == null || potion == null) { message = "Poção ou herói indisponível."; return false; }
        if (save.activeMission != null) { message = "Consumíveis só podem ser equipados antes da entrada."; return false; }
        CargoItemRules.EnsureHero(hero);
        if (!CargoItemRules.CanAddConsumable(save, hero, potion, out message)) return false;
        hero.carriedConsumableIds.Add(potion.instanceId);
        hero.equippedConsumableId = hero.carriedConsumableIds[0];
        message = hero.displayName + " separou " + potion.displayName + ". " + CargoItemRules.DescribeLoadout(save, hero);
        return true;
    }

    public static string PotionName(PotionType type)
    {
        switch (type)
        {
            case PotionType.PoisonCoating: return GameText.GetSource("tower58.poisonPotion");
            case PotionType.Mana: return "Poção de Mana";
            case PotionType.Energy: return "Tônico de Energia";
            case PotionType.FireResistance: return "Elixir de Resistência ao Fogo";
            case PotionType.PainResistance: return "Elixir de Resistência à Dor";
            case PotionType.Composure: return "Tônico de Compostura";
            default: return "Poção de Cura";
        }
    }

    static bool IsSynergistic(PotionType type, RankedMaterialKind material)
    {
        switch (type)
        {
            case PotionType.PoisonCoating: return material == RankedMaterialKind.MonsterCore || material == RankedMaterialKind.ArcaneFiber;
            case PotionType.Healing: return material == RankedMaterialKind.RawMeat || material == RankedMaterialKind.LowWaterAttributeStone || material == RankedMaterialKind.LifeTreeWood;
            case PotionType.Mana: return material == RankedMaterialKind.EtherCrystal || material == RankedMaterialKind.ArcaneFiber;
            case PotionType.Energy: return material == RankedMaterialKind.MonsterCore || material == RankedMaterialKind.RawMeat;
            case PotionType.FireResistance: return material == RankedMaterialKind.LowFireAttributeStone || material == RankedMaterialKind.DragonScale;
            case PotionType.PainResistance: return material == RankedMaterialKind.LowEarthAttributeStone || material == RankedMaterialKind.TemperedSteel;
            default: return material == RankedMaterialKind.LowWindAttributeStone || material == RankedMaterialKind.MoonSilver;
        }
    }

    static int BestAlchemyAptitude(GameSaveData save, NexusBuildingState facility, out string artisan)
    {
        artisan = "nenhum";
        if (save == null || save.heroes == null || facility == null) return 0;
        var ids = new List<string>();
        if (!string.IsNullOrWhiteSpace(facility.chiefWorkerId)) ids.Add(facility.chiefWorkerId);
        if (facility.assistantWorkerIds != null) ids.AddRange(facility.assistantWorkerIds);
        int best = 0;
        foreach (string id in ids)
        {
            HeroInstance hero = save.heroes.Find(value => value != null && value.instanceId == id && value.isAlive);
            if (hero == null) continue;
            int level = 0;
            if ((hero.profession ?? "").IndexOf("alquim", StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                (hero.profession ?? "").IndexOf("herbal", StringComparison.CurrentCultureIgnoreCase) >= 0) level += 2;
            HeroAptitudeInstance aptitude = hero.aptitudes == null ? null : hero.aptitudes.Find(value => value != null && value.type == HeroAptitudeType.Herbalism);
            level += aptitude == null ? 0 : aptitude.level;
            if (level > best) { best = level; artisan = hero.displayName; }
        }
        return Math.Min(10, best);
    }

    static int ConsumeAndSeed(GameSaveData save, PotionCraftingRequest request, PotionCraftingPreview preview)
    {
        save.gold -= preview.goldCost;
        RankedMaterialRules.TryConsume(save, request.primaryMaterial, EquipmentRank.F, 2, out _);
        RankedMaterialRules.TryConsume(save, request.catalyst, EquipmentRank.F, 1, out _);
        save.potionCraftingSequence = Math.Max(0, save.potionCraftingSequence) + 1;
        return unchecked(save.worldSeed ^ save.potionCraftingSequence * 982451653 ^ (int)request.type * 65537 ^
            (int)request.primaryMaterial * 7919 ^ (int)request.catalyst * 3571);
    }

    static PotionInstance CreatePotion(GameSaveData save, PotionCraftingRequest request, PotionCraftingPreview preview, bool super, int seed)
    {
        if (save.potions == null) save.potions = new List<PotionInstance>();
        EquipmentRank rank = (EquipmentRank)Math.Min((int)EquipmentRank.Z, (int)preview.expectedRank + (super ? 1 : 0));
        int potency = 18 + (int)rank * 8 + preview.facilityLevel * 2 + (super ? 10 : 0);
        string id = "potion_" + request.type.ToString().ToLowerInvariant() + "_" + rank + "_" + unchecked((uint)seed).ToString("X8");
        PotionInstance existing = save.potions.Find(item => item != null && item.type == request.type && item.rank == rank && item.potency == potency);
        if (existing != null) { existing.quantity++; return existing; }
        var potion = new PotionInstance
        {
            instanceId = id, type = request.type, displayName = PotionName(request.type), rank = rank,
            potency = potency, durationSeconds = request.type == PotionType.Healing || request.type == PotionType.Mana ? 0 : 12 + (int)rank * 3,
            quantity = 1, carryVersion = 1,
            size = rank >= EquipmentRank.B ? ConsumableSize.Medium : ConsumableSize.Small,
            fragilityPercent = rank >= EquipmentRank.B ? 10 : 7
        };
        save.potions.Add(potion);
        return potion;
    }

    static PotionCraftingRequest Clone(PotionCraftingRequest source) => new PotionCraftingRequest
    {
        type = source.type, primaryMaterial = source.primaryMaterial, catalyst = source.catalyst,
        mode = source.mode, difficulty = source.difficulty
    };
}

public static class MagicResearchRules
{
    public static bool TryResearch(GameSaveData save, NexusBuildingState building, HeroInstance hero, out string message)
    {
        if (save == null || building == null || hero == null || !hero.isAlive)
        { message = "Selecione um herói vivo e a instalação de pesquisa."; return false; }
        if (save.activeMission != null) { message = "Pesquisa indisponível durante uma missão."; return false; }
        if (save.nexusMaterials < 3 || save.trainingSupplies < 1)
        { message = "A sessão exige 3 materiais e 1 suprimento."; return false; }
        save.nexusMaterials -= 3; save.trainingSupplies--;
        save.magicResearchSequence++;
        var random = new DeterministicRandom(unchecked(save.worldSeed ^ save.magicResearchSequence * 104729 ^ hero.visualSeed));
        bool mage = hero.role == HeroRole.Arcanist || hero.role == HeroRole.Support || hero.magicAffinity != MagicAffinity.None;
        int chance = Math.Min(88, 18 + building.level * 5 + hero.intelligence / 4 + (mage ? 20 : 0));
        if (random.Range(0, 100) >= chance)
        { message = hero.displayName + " documentou a tentativa, mas não estabilizou uma habilidade desta vez (" + chance + "%)."; return true; }
        MagicAffinity affinity = hero.magicAffinity == MagicAffinity.None ? MagicAffinity.Telekinesis : hero.magicAffinity;
        string[] names = MagicNames(affinity);
        string name = names[random.Range(0, names.Length)];
        HeroSkillRules.AddDevelopedAbility(hero, name, "Pesquisa mágica", "Laboratório", "Pesquisa orientada em " + affinity + ".");
        HeroSkillInstance skill = hero.abilities.Find(value => value != null && value.displayName == name);
        if (skill != null)
        {
            skill.activeCombat = true; skill.resourceType = SkillResourceType.Mana;
            skill.manaCost = 14 + Math.Max(0, skill.level - 1) * 2; skill.cooldownSeconds = 8f;
            skill.description = MagicDescription(affinity, name);
        }
        message = hero.displayName + " aprendeu " + name + " na Pesquisa Mágica.";
        return true;
    }

    public static bool TryLibraryStudy(GameSaveData save, NexusBuildingState building, HeroInstance hero, out string message)
    {
        if (save == null || building == null || hero == null || !hero.isAlive)
        { message = "Selecione um herói vivo para estudar."; return false; }
        if (save.nexusMaterials < 2 || save.trainingSupplies < 1)
        { message = "O estudo exige 2 materiais e 1 suprimento."; return false; }
        HeroSkillRules.Ensure(hero);
        HeroSkillInstance magical = hero.abilities.Find(skill => skill != null &&
            (skill.resourceType == SkillResourceType.Mana || (skill.category ?? "").IndexOf("mág", StringComparison.CurrentCultureIgnoreCase) >= 0));
        if (magical == null)
        { message = hero.displayName + " ainda não possui conhecimento mágico para refinar; use primeiro a Pesquisa Mágica."; return false; }
        save.nexusMaterials -= 2; save.trainingSupplies--;
        magical.level = Math.Min(10, magical.level + 1);
        magical.manaCost = Math.Max(6, magical.manaCost - (magical.level % 3 == 0 ? 1 : 0));
        magical.cooldownSeconds = Math.Max(3f, magical.cooldownSeconds - 0.25f);
        magical.description += " Refinada na Biblioteca: controle e eficiência ampliados.";
        message = hero.displayName + " refinou " + magical.displayName + " para nível " + magical.level + ".";
        return true;
    }

    static string[] MagicNames(MagicAffinity affinity)
    {
        switch (affinity)
        {
            case MagicAffinity.Fire: return new[] { "Lança de Brasa", "Manto de Cinzas", "Selo da Salamandra" };
            case MagicAffinity.Water: return new[] { "Agulhas de Maré", "Véu de Água", "Pulso Restaurador" };
            case MagicAffinity.Wind: return new[] { "Corte de Vendaval", "Passo do Zéfiro", "Prisão de Correntes" };
            case MagicAffinity.Earth: return new[] { "Muralha de Rocha", "Punho Sísmico", "Pele Mineral" };
            case MagicAffinity.Space: return new[] { "Dobra Curta", "Âncora Espacial", "Fenda de Retorno" };
            case MagicAffinity.Support:
            case MagicAffinity.Light: return new[] { "Luz Reparadora", "Vínculo de Proteção", "Selo de Clareza" };
            case MagicAffinity.Shadow: return new[] { "Grilhão Sombrio", "Passo no Véu", "Marca Devoradora" };
            default: return new[] { "Impulso Telecinético", "Mão Invisível", "Barreira Vetorial" };
        }
    }

    static string MagicDescription(MagicAffinity affinity, string name) => name +
        " converte afinidade com " + affinity + " em um efeito ativo; potência, alcance e custo dependem de Intelecto, nível da habilidade e controle do usuário.";
}

public static class TacticsResearchRules
{
    public static bool TryResearch(GameSaveData save, NexusBuildingState room, out string message)
    {
        if (save == null || room == null || room.type != NexusBuildingType.TacticsRoom)
        { message = "Selecione a Sala de Táticas."; return false; }
        if (save.activeMission != null) { message = "A doutrina só pode ser estudada fora de missões."; return false; }
        int maximum = Enum.GetValues(typeof(SquadOrder)).Length + Enum.GetValues(typeof(SquadFormation)).Length - 2;
        if (save.tacticsResearchLevel >= maximum) { message = "Todas as formações e ordens disponíveis foram aprendidas."; return false; }
        int cost = 3 + save.tacticsResearchLevel * 2;
        if (save.nexusMaterials < cost || save.trainingSupplies < 1)
        { message = "A próxima doutrina exige " + cost + " materiais e 1 suprimento."; return false; }
        save.nexusMaterials -= cost; save.trainingSupplies--; save.tacticsResearchLevel++;
        message = "Pesquisa tática nível " + save.tacticsResearchLevel + ": " + UnlockedAt(save.tacticsResearchLevel) + " foi liberada.";
        return true;
    }

    public static bool IsOrderUnlocked(GameSaveData save, SquadOrder order)
    {
        if (order == SquadOrder.Advance || order == SquadOrder.Focus || order == SquadOrder.Protect || order == SquadOrder.DefendPosition) return true;
        return save != null && save.tacticsResearchLevel >= 1 + Math.Max(0, (int)order - 3);
    }

    public static bool IsFormationUnlocked(GameSaveData save, SquadFormation formation)
    {
        if (formation == SquadFormation.Line) return true;
        return save != null && save.tacticsResearchLevel >= (int)formation * 2;
    }

    static string UnlockedAt(int level)
    {
        if (level == 1) return "ordem Recuar";
        if (level == 2) return "formação Cunha";
        if (level == 4) return "formação Defensiva";
        if (level == 6) return "formação Dividida";
        int order = Math.Min(Enum.GetValues(typeof(SquadOrder)).Length - 1, 3 + level);
        return MissionSimulation.OrderName((SquadOrder)order);
    }
}

public static class RecoveryExperimentRules
{
    /// <summary>
    /// Resolve choices made by the heroes themselves while resting. Building a
    /// recovery room only makes the option safe enough to consider; the Master
    /// never selects a subject or a type of pain.
    /// </summary>
    public static string ResolveAutonomousChoices(GameSaveData save)
    {
        return ResolveAutonomousChoices(save, null);
    }

    public static string ResolveAutonomousChoices(GameSaveData save, IReadOnlyList<string> restingMembers)
    {
        NexusBuildingState inn = NexusBaseRules.FindFirst(save, NexusBuildingType.Inn);
        if (save == null || inn == null || save.heroes == null) return "";
        foreach (HeroInstance hero in save.heroes)
        {
            if (hero == null || !hero.isAlive || hero.lastSelfConditioningDay >= save.campaignDay) continue;
            if (restingMembers != null && !PreparationTeamRoster.Contains(restingMembers, hero.instanceId)) continue;
            if (!TrainingFacilityRules.CanUseAcceleratedHealing(save,hero)) continue;
            hero.lastSelfConditioningDay = save.campaignDay;
            if (save.trainingSupplies < 2) continue;
            int willingness = hero.courage + hero.willpower + hero.summoningAcceptance / 2 + hero.masterApproval / 3 -
                hero.stress - hero.trauma / 2;
            var choice = new DeterministicRandom(unchecked(save.worldSeed ^ hero.visualSeed ^ save.campaignDay * 65537));
            if (choice.Range(0, 140) >= Math.Max(4, willingness)) continue;
            bool fire = choice.Range(0, 2) == 0;
            return ResolveChoice(save, hero, inn, fire);
        }
        return "";
    }

    static string ResolveChoice(GameSaveData save, HeroInstance hero, NexusBuildingState inn, bool fire)
    {
        save.trainingSupplies -= 2;
        save.magicResearchSequence++;
        var random = new DeterministicRandom(unchecked(save.worldSeed ^ hero.visualSeed ^ save.magicResearchSequence * 65537));
        int chance = Math.Min(72, 20 + inn.level * 5 + hero.willpower / 4);
        string ability = fire ? "Resistência ao Fogo" : "Resistência à Dor";
        hero.stress = Math.Min(100, hero.stress + 8);
        if (random.Range(0, 100) < chance)
        {
            HeroSkillRules.AddDevelopedAbility(hero, ability, "Condicionamento", "Sala de recuperação", fire ?
                "Exposição térmica voluntária e cuidadosamente monitorada." : "Exposição gradual à dor sob supervisão.");
            HeroSkillInstance skill = hero.abilities.Find(value => value != null && value.displayName == ability);
            if (skill != null) skill.description = fire ?
                "Reduz dano e pânico causados por calor e chamas; não impede queimaduras graves." :
                "Mantém coordenação e decisão sob dor intensa, sem anular ferimentos ou hemorragia.";
            hero.trainingSessions++;
            hero.currentHealth = hero.maxHealth;
            return hero.displayName + " escolheu se condicionar na sala de recuperação e desenvolveu " + ability + ".";
        }
        hero.trauma = Math.Min(100, hero.trauma + 3);
        hero.currentHealth = hero.maxHealth;
        return hero.displayName + " escolheu um condicionamento difícil, não obteve resistência e carregará o impacto mental da decisão.";
    }
}
