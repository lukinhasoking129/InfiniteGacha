using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class V046ContentValidation
{
    const string Root = "Assets/Resources/Content/v1/";

    public static int ValidateAll()
    {
        var errors = new List<string>();
        BuildingCatalogDocument buildings = Read<BuildingCatalogDocument>("buildings.json", errors);
        SkillCombinationDocument skills = Read<SkillCombinationDocument>("skill-combinations.json", errors);
        SkillTagDocument tags = Read<SkillTagDocument>("skill-tags.json", errors);
        MaterialCatalogDocument materials = Read<MaterialCatalogDocument>("materials.json", errors);
        EquipmentTaxonomyDocument equipment = Read<EquipmentTaxonomyDocument>("equipment-taxonomy.json", errors);
        HeroClassCatalogDocument classes = Read<HeroClassCatalogDocument>("hero-classes.json", errors);
        MissionContentDocument missions = Read<MissionContentDocument>("mission-content.json", errors);
        if (buildings != null) ValidateBuildings(buildings, errors);
        if (skills != null && tags != null) ValidateSkills(skills, tags, errors);
        if (materials != null) ValidateMaterials(materials, errors);
        if (equipment != null) ValidateEquipment(equipment, errors);
        if (classes != null) ValidateClasses(classes, errors);
        if (missions != null) ValidateMissions(missions, errors);
        foreach (string error in errors) Debug.LogError("[Content v1] " + error);
        if (errors.Count != 0) throw new InvalidOperationException(errors.Count + " erro(s) nos catálogos; build cancelado.");
        Debug.Log("[Content v1] PASSOU: " + buildings.entries.Length + " construções, " +
            skills.recipes.Length + " receitas, " + tags.entries.Length + " tags, " +
            materials.entries.Length + " materiais, " + equipment.weapons.Length + " armas, " +
            equipment.armors.Length + " armaduras, " + missions.biomes.Length + " biomas, " +
            missions.objectives.Length + " objetivos, " + missions.arcs.Length + " arcos.");
        return buildings.entries.Length + skills.recipes.Length + tags.entries.Length +
            materials.entries.Length + equipment.weapons.Length + equipment.armors.Length +
            missions.biomes.Length + missions.objectives.Length + missions.arcs.Length + missions.specialFloors.Length;
    }

    static T Read<T>(string filename, List<string> errors) where T : class
    {
        TextAsset asset = AssetDatabase.LoadAssetAtPath<TextAsset>(Root + filename);
        if (asset == null) { errors.Add("Arquivo ausente: " + filename); return null; }
        try { return JsonUtility.FromJson<T>(asset.text); }
        catch (Exception exception) { errors.Add(filename + ": " + exception.Message); return null; }
    }

    static void ValidateBuildings(BuildingCatalogDocument document, List<string> errors)
    {
        if (document.schemaVersion != 1 || document.entries == null || document.entries.Length == 0)
        { errors.Add("buildings.json: esquema/entradas inválidos."); return; }
        var ids = new HashSet<string>(StringComparer.Ordinal);
        var legacy = new HashSet<int>();
        foreach (BuildingCatalogRecord item in document.entries)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.id)) { errors.Add("Construção sem ID."); continue; }
            if (!ids.Add(item.id)) errors.Add("ID de construção duplicado: " + item.id);
            if (item.legacyType != (int)NexusBuildingType.Custom && !legacy.Add(item.legacyType))
                errors.Add("ID legado de construção duplicado: " + item.legacyType);
            if (item.legacyType < 0 || item.legacyType > (int)NexusBuildingType.Custom)
                errors.Add(item.id + ": legacyType fora da enum estável.");
            if (item.legacyType != (int)NexusBuildingType.Custom &&
                item.id != ((NexusBuildingType)item.legacyType).ToString())
                errors.Add(item.id + ": ID legado não corresponde ao enum persistido.");
            if (item.maxLevel < 1 || item.maxLevel > 10 || item.requiredCoreLevel < 1 ||
                item.requiredCoreLevel > 10 || item.maxCount < 1 || item.footprintWidth < 1 ||
                item.footprintDepth < 1 || item.footprintWidth > 4 || item.footprintDepth > 4)
                errors.Add(item.id + ": nível, quantidade ou pegada fora da faixa.");
            if (item.buildCost < 0 || item.buildGemCost < 0 || item.upgradeBaseCost < 0 ||
                item.upgradeGemBaseCost < 0 || item.goldPerHour < 0 || item.materialsPerHour < 0 ||
                item.localGoldCapacity < 0 || item.localMaterialsCapacity < 0 ||
                item.globalGoldCapacityPerLevel < 0 || item.globalMaterialsCapacityPerLevel < 0 ||
                item.heroCapacityPerLevel < 0)
                errors.Add(item.id + ": valor econômico negativo.");
            if (item.goldPerHour > 0 && item.localGoldCapacity == 0 ||
                item.materialsPerHour > 0 && item.localMaterialsCapacity == 0)
                errors.Add(item.id + ": produção sem capacidade local.");
            if (string.IsNullOrWhiteSpace(item.nameKey) || string.IsNullOrWhiteSpace(item.descriptionKey) ||
                string.IsNullOrWhiteSpace(item.name) || string.IsNullOrWhiteSpace(item.description))
                errors.Add(item.id + ": nome/descrição ou chave de localização ausente.");
        }
        for (int value = 0; value < (int)NexusBuildingType.Custom; value++)
            if (!legacy.Contains(value)) errors.Add("Construção legada ausente: " + value);
    }

    static void ValidateSkills(SkillCombinationDocument document, SkillTagDocument tags, List<string> errors)
    {
        if (document.schemaVersion != 1 || tags.schemaVersion != 1 || document.recipes == null ||
            document.synergies == null || document.oppositions == null || tags.entries == null)
        { errors.Add("Receitas/tags: esquema ou arrays inválidos."); return; }
        var tagIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (SkillTagTerms tag in tags.entries)
        {
            if (tag == null || string.IsNullOrWhiteSpace(tag.tag)) { errors.Add("Tag sem ID."); continue; }
            if (!tagIds.Add(tag.tag)) errors.Add("Tag duplicada: " + tag.tag);
            if (tag.terms == null || tag.terms.Length == 0) errors.Add(tag.tag + ": nenhum termo.");
        }
        var recipeIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (SkillCombinationRecord recipe in document.recipes)
        {
            if (recipe == null || string.IsNullOrWhiteSpace(recipe.id)) { errors.Add("Receita sem ID."); continue; }
            if (!recipeIds.Add(recipe.id)) errors.Add("Receita duplicada: " + recipe.id);
            if (!tagIds.Contains(recipe.firstTag) || !tagIds.Contains(recipe.secondTag))
                errors.Add(recipe.id + ": referência a tag órfã.");
            if (recipe.firstTag == recipe.secondTag || string.IsNullOrWhiteSpace(recipe.resultName) ||
                string.IsNullOrWhiteSpace(recipe.resultNameKey) || string.IsNullOrWhiteSpace(recipe.descriptionKey) ||
                string.IsNullOrWhiteSpace(recipe.description)) errors.Add(recipe.id + ": combinação/loc incompleta.");
        }
        ValidatePairs(document.synergies, tagIds, "sinergia", errors);
        ValidatePairs(document.oppositions, tagIds, "oposição", errors);
    }

    static void ValidatePairs(SkillTagPair[] pairs, HashSet<string> tags, string kind, List<string> errors)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (SkillTagPair pair in pairs)
        {
            if (pair == null || !tags.Contains(pair.first) || !tags.Contains(pair.second) || pair.first == pair.second)
            { errors.Add(kind + ": referência órfã ou reflexiva."); continue; }
            string key = string.CompareOrdinal(pair.first, pair.second) < 0 ?
                pair.first + "|" + pair.second : pair.second + "|" + pair.first;
            if (!seen.Add(key)) errors.Add(kind + " duplicada: " + key);
        }
    }

    static void ValidateMaterials(MaterialCatalogDocument document, List<string> errors)
    {
        if (document.schemaVersion != 1 || document.entries == null ||
            document.entries.Length != Enum.GetValues(typeof(RankedMaterialKind)).Length || document.rewardOrder == null)
        { errors.Add("materials.json: esquema, quantidade ou ordem de recompensa inválidos."); return; }
        var ids = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < document.entries.Length; i++)
        {
            MaterialCatalogRecord item = document.entries[i];
            if (item == null || item.legacyKind != i || item.id != ((RankedMaterialKind)i).ToString() ||
                !ids.Add(item.id)) errors.Add("Material ausente/duplicado na posição " + i);
            else if (string.IsNullOrWhiteSpace(item.nameKey) || string.IsNullOrWhiteSpace(item.name) ||
                item.rank < (int)EquipmentRank.F || item.rank > (int)EquipmentRank.Z ||
                item.modifier < -1 || item.modifier > 2)
                errors.Add(item.id + ": nome, chave ou rank fora da faixa.");
        }
        var rewards = new HashSet<int>();
        foreach (int kind in document.rewardOrder)
            if (kind < 0 || kind >= document.entries.Length || !rewards.Add(kind))
                errors.Add("Ordem de recompensa contém material órfão/duplicado: " + kind);
    }

    static void ValidateEquipment(EquipmentTaxonomyDocument document, List<string> errors)
    {
        if (document.schemaVersion != 1 || document.weapons == null || document.armors == null ||
            document.weapons.Length != Enum.GetValues(typeof(HeroWeapon)).Length ||
            document.armors.Length != Enum.GetValues(typeof(HeroArmor)).Length)
        { errors.Add("equipment-taxonomy.json: esquema ou quantidade de itens incompatível."); return; }
        for (int i = 0; i < document.weapons.Length; i++)
        {
            WeaponCatalogRecord item = document.weapons[i];
            if (item == null || item.legacyWeapon != i || item.id != ((HeroWeapon)i).ToString() ||
                string.IsNullOrWhiteSpace(item.nameKey) || string.IsNullOrWhiteSpace(item.name) ||
                item.family < 0 || item.family >= Enum.GetValues(typeof(WeaponFamily)).Length ||
                item.handedness < 0 || item.handedness >= Enum.GetValues(typeof(WeaponHandedness)).Length ||
                item.visualRepresentative < 0 || item.visualRepresentative >= document.weapons.Length)
                errors.Add("Arma " + i + ": ID, família, mãos ou referência visual inválida.");
        }
        for (int i = 0; i < document.armors.Length; i++)
        {
            ArmorCatalogRecord item = document.armors[i];
            if (item == null || item.legacyArmor != i || item.id != ((HeroArmor)i).ToString() ||
                string.IsNullOrWhiteSpace(item.nameKey) || string.IsNullOrWhiteSpace(item.name) ||
                item.family < 0 || item.family >= Enum.GetValues(typeof(ArmorFamily)).Length ||
                item.defense < 0 || item.speedPenalty < 0f || item.speedPenalty > 3f)
                errors.Add("Armadura " + i + ": ID ou atributos inválidos.");
        }
    }

    static void ValidateClasses(HeroClassCatalogDocument document, List<string> errors)
    {
        if (document.schemaVersion != 1 || document.roles == null || document.magic == null ||
            document.families == null || document.roles.Length != Enum.GetValues(typeof(HeroRole)).Length ||
            document.magic.Length != Enum.GetValues(typeof(MagicAffinity)).Length ||
            document.families.Length != Enum.GetValues(typeof(WeaponFamily)).Length)
        { errors.Add("hero-classes.json: esquema ou tamanho de tabelas incompatível."); return; }
        if (!ValidLabel(document.novice) || !ValidLabel(document.apprentice) ||
            !ValidLabel(document.swordDefender) || !ValidLabel(document.daggerScout) ||
            !ValidLabel(document.polearmSpecial) || !ValidLabel(document.impactDefender) ||
            !ValidLabel(document.staffWithoutMagic) || !ValidLabel(document.intelligenceController) ||
            !ValidLabel(document.intelligenceOther) || !ValidLabel(document.resistanceDefender) ||
            !ValidLabel(document.resistanceOther) || !ValidLabel(document.agilityScout) ||
            !ValidLabel(document.agilityOther) || !ValidLabel(document.strengthStriker) ||
            !ValidLabel(document.strengthOther)) errors.Add("hero-classes.json: rótulo obrigatório incompleto.");
        foreach (LocalizedContentLabel label in document.roles) if (!ValidLabel(label)) errors.Add("Classe de função incompleta.");
        foreach (LocalizedContentLabel label in document.magic) if (!ValidLabel(label)) errors.Add("Classe de magia incompleta.");
        foreach (LocalizedContentLabel label in document.families)
            if (label == null || string.IsNullOrWhiteSpace(label.key)) errors.Add("Família de classe sem chave.");
    }

    static bool ValidLabel(LocalizedContentLabel label) => label != null &&
        !string.IsNullOrWhiteSpace(label.key) && !string.IsNullOrWhiteSpace(label.text);

    static void ValidateMissions(MissionContentDocument document, List<string> errors)
    {
        if (document.schemaVersion != 1 || document.biomes == null || document.objectives == null ||
            document.arcs == null || document.specialFloors == null ||
            document.biomes.Length != Enum.GetValues(typeof(BattlefieldType)).Length ||
            document.objectives.Length != Enum.GetValues(typeof(MissionObjectiveType)).Length ||
            document.arcs.Length != 10 || document.optionalObjectives == null ||
            document.optionalObjectives.Length == 0 || document.traps == null || document.traps.Length == 0)
        { errors.Add("mission-content.json: esquema ou tabelas obrigatórias inválidas."); return; }
        for (int i = 0; i < document.biomes.Length; i++)
        {
            BiomeContentRecord biome = document.biomes[i];
            if (biome == null || biome.legacyType != i || biome.id != ((BattlefieldType)i).ToString() ||
                string.IsNullOrWhiteSpace(biome.nameKey) || string.IsNullOrWhiteSpace(biome.name) ||
                string.IsNullOrWhiteSpace(biome.effectKey) || string.IsNullOrWhiteSpace(biome.effect) ||
                biome.visibilityPercent < 1 || biome.visibilityPercent > 100 ||
                biome.rangedAttackPercent < 0 || biome.rangedAttackPercent > 500 ||
                biome.magicAttackPercent < 0 || biome.magicAttackPercent > 500 ||
                biome.speedMultiplier <= 0f || biome.rangedRangeMultiplier <= 0f || biome.defenseBonus < 0)
            { errors.Add("Bioma " + i + ": ID, texto ou números inválidos."); continue; }
            if (AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/" + biome.textureResourcePath + ".png") == null)
                errors.Add(biome.id + ": textura referenciada não existe.");
        }
        for (int i = 0; i < document.objectives.Length; i++)
        {
            MissionObjectiveContentRecord objective = document.objectives[i];
            if (objective == null || objective.legacyType != i || objective.id != ((MissionObjectiveType)i).ToString() ||
                string.IsNullOrWhiteSpace(objective.nameKey) || string.IsNullOrWhiteSpace(objective.name) ||
                string.IsNullOrWhiteSpace(objective.briefingKey) || string.IsNullOrWhiteSpace(objective.briefing) ||
                string.IsNullOrWhiteSpace(objective.failureKey) || string.IsNullOrWhiteSpace(objective.failure))
                errors.Add("Objetivo " + i + ": ID ou texto incompleto.");
        }
        var arcIds = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < document.arcs.Length; i++)
        {
            NarrativeArcContentRecord arc = document.arcs[i];
            if (arc == null || arc.band != i || string.IsNullOrWhiteSpace(arc.id) || !arcIds.Add(arc.id) ||
                string.IsNullOrWhiteSpace(arc.titleKey) || string.IsNullOrWhiteSpace(arc.titlePrefix) ||
                string.IsNullOrWhiteSpace(arc.summaryKey) || string.IsNullOrWhiteSpace(arc.summary) ||
                !Enum.IsDefined(typeof(WorldEnemyArchetype), arc.enemyArchetype))
                errors.Add("Arco " + i + ": ID, facção ou texto inválido.");
        }
        var floors = new HashSet<int>();
        foreach (SpecialFloorContentRecord floor in document.specialFloors)
        {
            if (floor == null || floor.floor < 1 || floor.floor > TowerRules.MaxFloor ||
                !floors.Add(floor.floor) || !arcIds.Contains(floor.arcId) ||
                !Enum.IsDefined(typeof(MissionObjectiveType), floor.objectiveType) ||
                !Enum.IsDefined(typeof(BattlefieldType), floor.battlefield) ||
                !Enum.IsDefined(typeof(MissionWeather), floor.weather) ||
                !Enum.IsDefined(typeof(MissionTimeOfDay), floor.timeOfDay) ||
                !Enum.IsDefined(typeof(MissionMapScale), floor.mapScale) ||
                !Enum.IsDefined(typeof(WorldEnemyArchetype), floor.enemyArchetype) ||
                floor.phases < 1 || floor.phases > 4 || string.IsNullOrWhiteSpace(floor.titleKey) ||
                string.IsNullOrWhiteSpace(floor.title) || string.IsNullOrWhiteSpace(floor.summaryKey) ||
                string.IsNullOrWhiteSpace(floor.summary) || string.IsNullOrWhiteSpace(floor.clueKey) ||
                string.IsNullOrWhiteSpace(floor.clue)) errors.Add("Andar especial inválido/órfão/duplicado.");
        }
    }

    public static void RunBatch()
    {
        try { ValidateAll(); EditorApplication.Exit(0); }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }
}

public sealed class V046ContentBuildGate : IPreprocessBuildWithReport
{
    public int callbackOrder => -1000;
    public void OnPreprocessBuild(BuildReport report) { V046ContentValidation.ValidateAll(); }
}

public sealed class V046ContentBrowser : EditorWindow
{
    static readonly string[] Files = { "buildings.json", "skill-combinations.json", "skill-tags.json",
        "materials.json", "equipment-taxonomy.json", "hero-classes.json", "mission-content.json" };
    int selected;
    Vector2 scroll;
    string draft;

    [MenuItem("Infinite Gacha/Catálogos de conteúdo")]
    static void Open() { GetWindow<V046ContentBrowser>("Conteúdo v1"); }

    void OnEnable() { Load(); }

    void OnGUI()
    {
        int next = GUILayout.Toolbar(selected, Files);
        if (next != selected) { selected = next; Load(); }
        GUILayout.Label("JSON versionado • chaves de localização preparadas para P17/P18", EditorStyles.helpBox);
        scroll = EditorGUILayout.BeginScrollView(scroll);
        draft = EditorGUILayout.TextArea(draft ?? "", GUILayout.ExpandHeight(true));
        EditorGUILayout.EndScrollView();
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Validar"))
        {
            try { V046ContentValidation.ValidateAll(); }
            catch (Exception exception) { Debug.LogException(exception); }
        }
        if (GUILayout.Button("Salvar e validar"))
        {
            string path = "Assets/Resources/Content/v1/" + Files[selected];
            string previous = File.ReadAllText(path);
            try
            {
                File.WriteAllText(path, draft);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                V046ContentValidation.ValidateAll();
            }
            catch (Exception exception)
            {
                File.WriteAllText(path, previous);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                Debug.LogException(exception);
            }
        }
        GUILayout.EndHorizontal();
    }

    void Load()
    {
        string path = "Assets/Resources/Content/v1/" + Files[Mathf.Clamp(selected, 0, Files.Length - 1)];
        draft = File.Exists(path) ? File.ReadAllText(path) : "";
    }
}
