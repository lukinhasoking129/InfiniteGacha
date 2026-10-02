using System;
using System.Collections.Generic;
using System.Text;

public enum CraftingMode { Automatic, Manual }
public enum CraftingDifficulty { Easy, Normal, Hard, Inferno, UltraInferno }
public enum CraftingMinigameType { RuneMemory, GearPuzzle, ArcaneStacking, RhythmTrial }
public enum CraftingResultGrade { TotalFailure, Flawed, Success, SuperSuccess }

[Serializable]
public sealed class EquipmentCraftingRequest
{
    public EquipmentKind kind;
    public HeroWeapon weapon = HeroWeapon.Sword;
    public HeroArmor armor = HeroArmor.Leather;
    public EquipmentRank targetRank = EquipmentRank.F;
    public RankedMaterialKind primaryMaterialKind = RankedMaterialKind.IronOre;
    public EquipmentRank primaryMaterialRank = EquipmentRank.F;
    public int primaryMaterialQuantity = 2;
    public bool useSecondaryMaterial = true;
    public RankedMaterialKind secondaryMaterialKind = RankedMaterialKind.Leather;
    public EquipmentRank secondaryMaterialRank = EquipmentRank.F;
    public int secondaryMaterialQuantity = 1;
    public CraftingMode mode;
    public CraftingDifficulty difficulty = CraftingDifficulty.Normal;
}

[Serializable]
public sealed class EquipmentCraftingPreview
{
    public int successChance;
    public int requiredFacilityLevel;
    public int currentFacilityLevel;
    public int requiredAnnexes;
    public int connectedAnnexes;
    public int artisanLevel;
    public bool baseModelAvailable;
    public RankedMaterialKind materialKind;
    public EquipmentRank materialRank;
    public int materialQuantity;
    public RankedMaterialKind secondaryMaterialKind;
    public EquipmentRank secondaryMaterialRank;
    public int secondaryMaterialQuantity;
    public bool usesSecondaryMaterial;
    public string alloyName;
    public int alloyChanceModifier;
    public string rankOdds;
    public EquipmentRank rankCeiling;
    public int goldCost;
    public int penaltyTotal;
    public List<string> factors = new List<string>();

    public string Summary()
    {
        var text = new StringBuilder();
        text.Append("CHANCE DE CRIAR • ").Append(successChance).Append("%\n");
        text.Append("ROLETA DE RANK • ").Append(rankOdds).Append("\n");
        text.Append("CUSTO • ").Append(goldCost).Append(" ouro • ")
            .Append(RankedMaterialRules.MaterialLabel(materialKind)).Append(" x")
            .Append(materialQuantity);
        if (usesSecondaryMaterial)
            text.Append(" + ").Append(RankedMaterialRules.MaterialLabel(secondaryMaterialKind))
                .Append(" x").Append(secondaryMaterialQuantity);
        text.Append("\nLIGA • ").Append(alloyName).Append(" (").Append(alloyChanceModifier >= 0 ? "+" : "")
            .Append(alloyChanceModifier).Append("%)\n");
        foreach (string factor in factors) text.Append("• ").Append(factor).Append('\n');
        return text.ToString().TrimEnd();
    }
}

[Serializable]
public sealed class CraftingManualSession
{
    public int seed;
    public EquipmentCraftingRequest request;
    public CraftingMinigameType minigame;
    public int lives;
    public float timeLimit;
    public int targetSteps;
    public int inputSymbols;
    public int[] solution;
    public string artisanName;
}

public sealed class EquipmentCraftingResult
{
    public CraftingResultGrade grade;
    public EquipmentInstance item;
    public string message;
}

/// <summary>
/// Complete deterministic crafting domain. The UI only chooses a request and,
/// for manual work, reports minigame progress. Every cost and penalty is
/// calculated here and can be previewed before confirmation.
/// </summary>
public static class EquipmentCraftingRules
{
    public static EquipmentCraftingPreview Preview(GameSaveData save, EquipmentCraftingRequest request)
    {
        var preview = new EquipmentCraftingPreview();
        if (request == null) return preview;
        request.primaryMaterialRank = RankedMaterialRules.FixedRank(request.primaryMaterialKind);
        request.secondaryMaterialRank = RankedMaterialRules.FixedRank(request.secondaryMaterialKind);
        int primaryRank = (int)request.primaryMaterialRank;
        int secondaryRank = request.useSecondaryMaterial ? (int)request.secondaryMaterialRank : primaryRank;
        int rank = (primaryRank * 2 + secondaryRank) / 3;
        preview.requiredFacilityLevel = RequiredFacilityLevel((EquipmentRank)rank);
        preview.currentFacilityLevel = CraftFacilityLevel(save, request);
        preview.requiredAnnexes = RequiredAnnexes(request);
        preview.connectedAnnexes = ConnectedAnnexes(save, request);
        preview.artisanLevel = BestArtisanLevel(save, RequiredAptitude(request), out string artisanName);
        preview.baseModelAvailable = HasBaseModel(save, request);
        preview.materialKind = request.primaryMaterialKind;
        preview.materialRank = request.primaryMaterialRank;
        preview.materialQuantity = Math.Max(1, request.primaryMaterialQuantity);
        preview.usesSecondaryMaterial = request.useSecondaryMaterial;
        preview.secondaryMaterialKind = request.secondaryMaterialKind;
        preview.secondaryMaterialRank = request.secondaryMaterialRank;
        preview.secondaryMaterialQuantity = request.useSecondaryMaterial ? Math.Max(1, request.secondaryMaterialQuantity) : 0;
        preview.alloyChanceModifier = AlloyModifier(request, out preview.alloyName);
        preview.goldCost = 50 + rank * 55 + (request.useSecondaryMaterial ? 25 : 0);

        int chance = 72;
        RankedMaterialKind recommended = RequiredMaterial(request);
        if (request.primaryMaterialKind == recommended)
        {
            chance += 10;
            preview.factors.Add("Material principal adequado ao projeto: +10%");
        }
        else
        {
            chance -= 12; preview.penaltyTotal += 12;
            preview.factors.Add("Material principal pouco adequado: -12%");
        }
        chance += preview.alloyChanceModifier;
        if (preview.alloyChanceModifier < 0) preview.penaltyTotal += -preview.alloyChanceModifier;
        preview.factors.Add("Liga " + preview.alloyName + ": " + (preview.alloyChanceModifier >= 0 ? "+" : "") + preview.alloyChanceModifier + "%");
        if (preview.currentFacilityLevel < preview.requiredFacilityLevel)
        {
            int penalty = (preview.requiredFacilityLevel - preview.currentFacilityLevel) * 9;
            chance -= penalty; preview.penaltyTotal += penalty;
            preview.factors.Add("Instalação abaixo do Nível " + preview.requiredFacilityLevel + ": -" + penalty + "%");
        }
        else preview.factors.Add("Instalação adequada (Nível " + preview.currentFacilityLevel + "): +0%");
        if (preview.connectedAnnexes < preview.requiredAnnexes)
        {
            int penalty = (preview.requiredAnnexes - preview.connectedAnnexes) * 12;
            chance -= penalty; preview.penaltyTotal += penalty;
            preview.factors.Add("Anexos ausentes " + preview.connectedAnnexes + "/" + preview.requiredAnnexes + ": -" + penalty + "%");
        }
        else preview.factors.Add("Anexos necessários conectados: +0%");
        if (preview.artisanLevel <= 0)
        {
            chance -= 22; preview.penaltyTotal += 22;
            preview.factors.Add("Nenhum artesão de " + AptitudeName(RequiredAptitude(request)) + ": -22%");
        }
        else
        {
            int bonus = Math.Min(12, preview.artisanLevel * 2);
            chance += bonus;
            preview.factors.Add("Artesão " + artisanName + " Nível " + preview.artisanLevel + ": +" + bonus + "%");
        }
        if (!preview.baseModelAvailable)
        {
            chance -= 16; preview.penaltyTotal += 16;
            preview.factors.Add("Sem modelo-base do equipamento: -16%");
        }
        else preview.factors.Add("Modelo-base disponível: +0%");
        if (FindWorkshop(save) != null)
        {
            chance += 8;
            preview.factors.Add("Oficina de Equipamentos integrada: +8%");
        }
        int researchBonus = Math.Min(25, NexusResearchRules.FacilityPerformancePercent(save) / 2);
        if (researchBonus > 0)
        {
            chance += researchBonus;
            preview.factors.Add("Pesquisa de Performance das Instalações: +" + researchBonus + "%");
        }
        preview.successChance = Math.Max(5, Math.Min(97, chance));
        preview.rankCeiling = ProductionRankRules.EquipmentLimit(save, request);
        preview.rankOdds = RankOdds(preview, rank);
        preview.rankOdds += " • " + GameText.Get("production71.ceiling", GameText.Arg("rank", preview.rankCeiling));
        return preview;
    }

    public static bool CanBegin(GameSaveData save, EquipmentCraftingRequest request, out EquipmentCraftingPreview preview,
        out string message)
    {
        preview = Preview(save, request);
        if (save == null || request == null) { message = "Projeto de fabricação inválido."; return false; }
        if (request.primaryMaterialKind == RankedMaterialKind.AdventStone || request.useSecondaryMaterial && request.secondaryMaterialKind == RankedMaterialKind.AdventStone)
        { message = DungeonText.Source("adventFuture"); return false; }
        if (request.kind == EquipmentKind.Weapon && request.weapon == HeroWeapon.None ||
            request.kind == EquipmentKind.Armor && request.armor == HeroArmor.None)
        { message = "Escolha um tipo de equipamento válido."; return false; }
        if (save.activeMission != null) { message = "Conclua a expedição antes de usar a oficina."; return false; }
        NexusBuildingState integrated = FindWorkshop(save);
        NexusBuildingType requiredFacility = RequiredAptitude(request) == HeroAptitudeType.Carpentry ?
            NexusBuildingType.Carpentry : NexusBuildingType.Smithy;
        if (integrated == null && NexusBaseRules.FindFirst(save, requiredFacility) == null)
        {
            message = requiredFacility == NexusBuildingType.Carpentry ?
                "Arcos, bestas, cajados e projetos com madeira exigem uma Carpintaria construída." :
                "A fabricação só é liberada depois de construir a Forja anexa ao Arsenal.";
            return false;
        }
        if (save.gold < preview.goldCost) { message = "Ouro insuficiente: são necessários " + preview.goldCost + "."; return false; }
        int count = RankedMaterialRules.Count(save, preview.materialKind, preview.materialRank);
        if (count < preview.materialQuantity)
        {
            message = "Material insuficiente: " + RankedMaterialRules.MaterialLabel(preview.materialKind) +
                " x" + preview.materialQuantity + "; disponível: " + count + ".";
            return false;
        }
        if (preview.usesSecondaryMaterial)
        {
            int secondary = RankedMaterialRules.Count(save, preview.secondaryMaterialKind, preview.secondaryMaterialRank);
            if (preview.secondaryMaterialKind == preview.materialKind && preview.secondaryMaterialRank == preview.materialRank)
                secondary -= preview.materialQuantity;
            if (secondary < preview.secondaryMaterialQuantity)
            {
                message = "Material secundário insuficiente: " + RankedMaterialRules.MaterialLabel(preview.secondaryMaterialKind) +
                    " x" + preview.secondaryMaterialQuantity + "; disponível após o material principal: " + Math.Max(0, secondary) + ".";
                return false;
            }
        }
        message = preview.Summary();
        return true;
    }

    public static bool TryAutomatic(GameSaveData save, EquipmentCraftingRequest request, out EquipmentCraftingResult result)
    {
        result = null;
        if (request != null) { request = Clone(request); request.mode = CraftingMode.Automatic; }
        if (!CanBegin(save, request, out EquipmentCraftingPreview preview, out string message))
        { result = new EquipmentCraftingResult { grade = CraftingResultGrade.TotalFailure, message = message }; return false; }
        Consume(save, preview);
        int seed = NextSeed(save, request);
        var random = new DeterministicRandom(seed);
        int roll = random.Range(0, 100);
        CraftingResultGrade grade = roll < Math.Max(2, preview.successChance / 10) ? CraftingResultGrade.SuperSuccess :
            roll < preview.successChance ? CraftingResultGrade.Success :
            roll < Math.Min(100, preview.successChance + 28) ? CraftingResultGrade.Flawed : CraftingResultGrade.TotalFailure;
        EquipmentRank producedRank = RollAutomaticRank(random, preview);
        result = Resolve(save, request, grade, producedRank, seed, BestArtisanName(save, RequiredAptitude(request)));
        return true;
    }

    public static bool TryBeginManual(GameSaveData save, EquipmentCraftingRequest request,
        out CraftingManualSession session, out string message)
    {
        session = null;
        if (request != null) { request = Clone(request); request.mode = CraftingMode.Manual; }
        if (!CanBegin(save, request, out EquipmentCraftingPreview preview, out message)) return false;
        Consume(save, preview);
        int seed = NextSeed(save, request);
        var random = new DeterministicRandom(seed);
        int difficulty = Math.Max(0, Math.Min(4, (int)request.difficulty));
        int penaltySteps = preview.penaltyTotal / 18;
        int target = 4 + difficulty * 2 + penaltySteps;
        int symbols = difficulty <= 1 ? 4 : difficulty <= 3 ? 5 : 6;
        var solution = new int[target];
        for (int i = 0; i < target; i++) solution[i] = random.Range(0, symbols);
        // Pick a random first challenge, then rotate through the full set.
        int chosen = save.lastCraftingMinigame < 0 ? random.Range(0, 4) : (save.lastCraftingMinigame + 1) % 4;
        save.lastCraftingMinigame = chosen;
        session = new CraftingManualSession
        {
            seed = seed,
            request = Clone(request),
            minigame = (CraftingMinigameType)chosen,
            lives = Math.Max(1, 4 - difficulty - preview.penaltyTotal / 35),
            timeLimit = Math.Max(12f, 48f - difficulty * 7f - preview.penaltyTotal * 0.16f),
            targetSteps = target,
            inputSymbols = symbols,
            solution = solution,
            artisanName = BestArtisanName(save, RequiredAptitude(request))
        };
        message = MinigameName(session.minigame) + " • " + session.timeLimit.ToString("0") + "s • " + session.lives +
            " vida(s) • meta " + session.targetSteps + ".";
        return true;
    }

    public static EquipmentCraftingResult CompleteManual(GameSaveData save, CraftingManualSession session,
        int correctSteps, bool completed, bool perfect, float performance = 1f)
    {
        if (save == null || session == null || session.request == null)
            return new EquipmentCraftingResult { grade = CraftingResultGrade.TotalFailure, message = "Sessão manual inválida." };
        float progress = session.targetSteps <= 0 ? 0f : correctSteps / (float)session.targetSteps;
        CraftingResultGrade grade = completed && perfect ? CraftingResultGrade.SuperSuccess :
            completed ? CraftingResultGrade.Success : progress >= 0.60f ? CraftingResultGrade.Flawed : CraftingResultGrade.TotalFailure;
        EquipmentRank producedRank = ManualRank(session, progress, completed, perfect, performance);
        return Resolve(save, session.request, grade, producedRank, session.seed, session.artisanName);
    }

    public static string MinigameName(CraftingMinigameType type)
    {
        switch (type)
        {
            case CraftingMinigameType.RuneMemory: return "Memória Rúnica";
            case CraftingMinigameType.GearPuzzle: return "Quebra-cabeça de Engrenagens";
            case CraftingMinigameType.RhythmTrial: return "Ritmo de Infusão";
            default: return "Empilhamento Arcano";
        }
    }

    static EquipmentCraftingResult Resolve(GameSaveData save, EquipmentCraftingRequest request,
        CraftingResultGrade grade, EquipmentRank rank, int seed, string artisan)
    {
        if (grade == CraftingResultGrade.TotalFailure)
            return new EquipmentCraftingResult { grade = grade, message = "Falha total: os materiais foram perdidos e nenhum equipamento foi criado." };
        EquipmentRank ceiling = ProductionRankRules.EquipmentLimit(save, request);
        rank = ProductionRankRules.Clamp(rank, ceiling);
        EquipmentRankModifier modifier = EquipmentRankModifier.Standard;
        string quality;
        if (grade == CraftingResultGrade.Flawed)
        {
            modifier = EquipmentRankModifier.Minus;
            quality = "Defeituoso";
        }
        else if (grade == CraftingResultGrade.SuperSuccess)
        {
            if (rank < EquipmentRank.Z) modifier = EquipmentRankModifier.PlusPlus;
            quality = "Obra-prima";
        }
        else
        {
            if (request.mode == CraftingMode.Manual)
            {
                if (request.difficulty == CraftingDifficulty.Hard) modifier = EquipmentRankModifier.Plus;
                else if (request.difficulty == CraftingDifficulty.Inferno) modifier = EquipmentRankModifier.PlusPlus;
                else if (request.difficulty == CraftingDifficulty.UltraInferno) modifier = EquipmentRankModifier.PlusPlus;
            }
            quality = "Bem construído";
        }
        if (rank == ceiling && modifier > EquipmentRankModifier.Standard) modifier = EquipmentRankModifier.Standard;
        EquipmentInstance item = EquipmentGachaRules.CreateCraftedItem(save, request.kind, request.weapon, request.armor,
            rank, modifier, seed, artisan, quality, request.primaryMaterialKind,
            request.useSecondaryMaterial ? request.secondaryMaterialKind : request.primaryMaterialKind);
        if (item != null) GameEventBus.Publish(new ItemCrafted(item.instanceId, grade));
        string label = grade == CraftingResultGrade.SuperSuccess ? "SUPER SUCESSO" :
            grade == CraftingResultGrade.Success ? "SUCESSO" : "RESULTADO IMPERFEITO";
        return new EquipmentCraftingResult { grade = grade, item = item,
            message = label + ": " + item.displayName + " " + EquipmentGachaRules.RankTag(item) + " foi criado." };
    }

    static void Consume(GameSaveData save, EquipmentCraftingPreview preview)
    {
        save.gold -= preview.goldCost;
        RankedMaterialRules.TryConsume(save, preview.materialKind, preview.materialRank, preview.materialQuantity, out _);
        if (preview.usesSecondaryMaterial)
            RankedMaterialRules.TryConsume(save, preview.secondaryMaterialKind, preview.secondaryMaterialRank, preview.secondaryMaterialQuantity, out _);
    }

    static int NextSeed(GameSaveData save, EquipmentCraftingRequest request)
    {
        save.craftingSequence = Math.Max(0, save.craftingSequence) + 1;
        return unchecked(save.worldSeed ^ save.craftingSequence * 104729 ^ (int)request.primaryMaterialRank * 7919 ^
            (int)request.primaryMaterialKind * 48611 ^ (int)request.secondaryMaterialKind * 65537 ^
            (int)request.weapon * 3571 ^ (int)request.armor * 1877);
    }

    static EquipmentCraftingRequest Clone(EquipmentCraftingRequest source) => new EquipmentCraftingRequest
    {
        kind = source.kind, weapon = source.weapon, armor = source.armor, targetRank = source.targetRank,
        mode = source.mode, difficulty = source.difficulty,
        primaryMaterialKind = source.primaryMaterialKind, primaryMaterialRank = source.primaryMaterialRank,
        primaryMaterialQuantity = source.primaryMaterialQuantity, useSecondaryMaterial = source.useSecondaryMaterial,
        secondaryMaterialKind = source.secondaryMaterialKind, secondaryMaterialRank = source.secondaryMaterialRank,
        secondaryMaterialQuantity = source.secondaryMaterialQuantity
    };

    static int RequiredFacilityLevel(EquipmentRank rank)
    {
        int[] levels = { 1, 2, 3, 4, 6, 8, 9, 10 };
        return levels[Math.Max(0, Math.Min(levels.Length - 1, (int)rank))];
    }

    static int RequiredAnnexes(EquipmentCraftingRequest request)
    {
        int count = 1; // the trade-specific annex
        EquipmentRank rank = request.useSecondaryMaterial && request.secondaryMaterialRank > request.primaryMaterialRank ?
            request.secondaryMaterialRank : request.primaryMaterialRank;
        if (rank >= EquipmentRank.C) count++;
        if (rank >= EquipmentRank.A) count++;
        return Math.Min(3, count);
    }

    static int AlloyModifier(EquipmentCraftingRequest request, out string name)
    {
        if (!request.useSecondaryMaterial)
        { name = "material puro"; return 0; }
        RankedMaterialKind a = request.primaryMaterialKind, b = request.secondaryMaterialKind;
        if (a == b) { name = "composição homogênea"; return 3; }
        bool Pair(RankedMaterialKind x, RankedMaterialKind y) => a == x && b == y || a == y && b == x;
        if (Pair(RankedMaterialKind.IronOre, RankedMaterialKind.EtherCrystal)) { name = "aço etérico"; return 14; }
        if (Pair(RankedMaterialKind.Leather, RankedMaterialKind.ArcaneFiber)) { name = "couro rúnico"; return 12; }
        if (Pair(RankedMaterialKind.ArcaneFiber, RankedMaterialKind.EtherCrystal)) { name = "trama arcana"; return 15; }
        if (Pair(RankedMaterialKind.IronOre, RankedMaterialKind.MonsterCore)) { name = "metal quimérico"; return 9; }
        if (Pair(RankedMaterialKind.Leather, RankedMaterialKind.MonsterCore)) { name = "couro monstruoso"; return 8; }
        if (Pair(RankedMaterialKind.IronOre, RankedMaterialKind.Leather)) { name = "estrutura composta"; return 5; }
        if (Pair(RankedMaterialKind.Wood, RankedMaterialKind.Leather)) { name = "laminado de caça"; return 8; }
        if (Pair(RankedMaterialKind.LifeTreeWood, RankedMaterialKind.EtherCrystal)) { name = "cerne etéreo vivo"; return 18; }
        if (Pair(RankedMaterialKind.StarMetal, RankedMaterialKind.DragonScale)) { name = "liga dracônica estelar"; return 20; }
        if (RankedMaterialRules.IsAttributeStone(a) || RankedMaterialRules.IsAttributeStone(b))
        { name = "infusão de atributo"; return 11; }
        if (a == RankedMaterialKind.MonsterCore || b == RankedMaterialKind.MonsterCore)
        { name = "liga instável"; return -7; }
        name = "mistura incompatível";
        return -10;
    }

    static EquipmentRank RollAutomaticRank(DeterministicRandom random, EquipmentCraftingPreview preview)
    {
        int averageRank = ((int)preview.materialRank * 2 + (preview.usesSecondaryMaterial ? (int)preview.secondaryMaterialRank : (int)preview.materialRank)) / 3;
        int score = random.Range(0, 1000) + preview.successChance * 5 + averageRank * 25 + preview.alloyChanceModifier * 4;
        if (score >= 1700) return EquipmentRank.Z;
        if (score >= 1550) return EquipmentRank.S;
        if (score >= 1400) return EquipmentRank.A;
        if (score >= 1240) return EquipmentRank.B;
        if (score >= 1070) return EquipmentRank.C;
        if (score >= 890) return EquipmentRank.D;
        if (score >= 690) return EquipmentRank.E;
        return EquipmentRank.F;
    }

    static EquipmentRank ManualRank(CraftingManualSession session, float progress, bool completed, bool perfect, float performance)
    {
        int difficulty = Math.Max(0, Math.Min(4, (int)session.request.difficulty));
        int score = difficulty + (completed ? 1 : 0) + (progress >= 0.99f ? 1 : 0) +
            (performance >= 0.75f ? 1 : 0) + (perfect ? 2 : 0);
        return (EquipmentRank)Math.Max((int)EquipmentRank.F, Math.Min((int)EquipmentRank.Z, score));
    }

    static string RankOdds(EquipmentCraftingPreview preview, int materialRank)
    {
        int center = Math.Max(0, Math.Min((int)EquipmentRank.Z, materialRank + preview.successChance / 28 - 1 + preview.alloyChanceModifier / 10));
        EquipmentRank commonLow = ProductionRankRules.Clamp((EquipmentRank)Math.Max(0, center - 2), preview.rankCeiling);
        EquipmentRank commonHigh = ProductionRankRules.Clamp((EquipmentRank)Math.Min((int)EquipmentRank.Z, center + 1), preview.rankCeiling);
        return commonLow + "–" + commonHigh + " mais provável dentro do teto da instalação";
    }

    static int ConnectedAnnexes(GameSaveData save, EquipmentCraftingRequest request)
    {
        NexusBuildingState workshop = FindWorkshop(save);
        if (workshop != null) return 3;
        if (save?.nexusBuildings == null) return 0;
        int count = 0;
        if (NexusBaseRules.FindFirst(save, RequiredAptitude(request) == HeroAptitudeType.Carpentry ? NexusBuildingType.Carpentry : NexusBuildingType.Smithy) != null) count++;
        if (NexusBaseRules.FindFirst(save, NexusBuildingType.ReinforcementFacility) != null) count++;
        if (NexusBaseRules.FindFirst(save, RequiredAptitude(request) == HeroAptitudeType.Carpentry ? NexusBuildingType.Smithy : NexusBuildingType.Carpentry) != null) count++;
        return count;
    }

    static bool HasTouching(GameSaveData save, NexusBuildingState arsenal, NexusBuildingType type)
    {
        foreach (NexusBuildingState building in save.nexusBuildings)
            if (building != null && building.type == type && Math.Abs(building.gridX - arsenal.gridX) +
                Math.Abs(building.gridZ - arsenal.gridZ) == 1) return true;
        return false;
    }

    static int CraftFacilityLevel(GameSaveData save, EquipmentCraftingRequest request)
    {
        NexusBuildingState workshop = FindWorkshop(save);
        if (workshop != null) return workshop.level;
        NexusBuildingType required = request != null && RequiredAptitude(request) == HeroAptitudeType.Carpentry ?
            NexusBuildingType.Carpentry : NexusBuildingType.Smithy;
        NexusBuildingState facility = NexusBaseRules.FindFirst(save, required);
        return facility == null ? 0 : facility.level;
    }

    static NexusBuildingState FindWorkshop(GameSaveData save) => NexusBaseRules.FindFirst(save, NexusBuildingType.EquipmentWorkshop);

    static HeroAptitudeType RequiredAptitude(EquipmentCraftingRequest request)
    {
        if (request.kind == EquipmentKind.Weapon &&
            (request.weapon == HeroWeapon.Bow || request.weapon == HeroWeapon.Crossbow || request.weapon == HeroWeapon.Staff))
            return HeroAptitudeType.Carpentry;
        return HeroAptitudeType.Smithing;
    }

    static RankedMaterialKind RequiredMaterial(EquipmentCraftingRequest request)
    {
        if (request.kind == EquipmentKind.Armor && request.armor == HeroArmor.Leather) return RankedMaterialKind.Leather;
        if (request.kind == EquipmentKind.Armor && request.armor == HeroArmor.Cloth) return RankedMaterialKind.ArcaneFiber;
        if (request.kind == EquipmentKind.Weapon && request.weapon == HeroWeapon.Staff) return RankedMaterialKind.EtherCrystal;
        if (request.kind == EquipmentKind.Weapon &&
            (request.weapon == HeroWeapon.Bow || request.weapon == HeroWeapon.Crossbow)) return RankedMaterialKind.Wood;
        return RankedMaterialKind.IronOre;
    }

    static bool HasBaseModel(GameSaveData save, EquipmentCraftingRequest request)
    {
        if (save?.equipmentInventory == null) return false;
        return save.equipmentInventory.Exists(item => item != null && item.kind == request.kind &&
            (request.kind == EquipmentKind.Weapon ? item.weapon == request.weapon : item.armor == request.armor));
    }

    static int BestArtisanLevel(GameSaveData save, HeroAptitudeType aptitude, out string name)
    {
        var request = new EquipmentCraftingRequest { weapon = aptitude == HeroAptitudeType.Carpentry ? HeroWeapon.Bow : HeroWeapon.Sword };
        return ProductionRankRules.WorkerSkill(save, ProductionRankRules.EquipmentFacility(save, request), aptitude, out name);
    }

    static string BestArtisanName(GameSaveData save, HeroAptitudeType aptitude)
    {
        BestArtisanLevel(save, aptitude, out string name);
        return name;
    }

    static string AptitudeName(HeroAptitudeType type) => type == HeroAptitudeType.Carpentry ? "Carpintaria" : "Ferraria";
}
