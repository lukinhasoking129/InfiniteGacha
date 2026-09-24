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
        if (buildings != null) ValidateBuildings(buildings, errors);
        if (skills != null && tags != null) ValidateSkills(skills, tags, errors);
        foreach (string error in errors) Debug.LogError("[Content v1] " + error);
        if (errors.Count != 0) throw new InvalidOperationException(errors.Count + " erro(s) nos catálogos; build cancelado.");
        Debug.Log("[Content v1] PASSOU: " + buildings.entries.Length + " construções, " +
            skills.recipes.Length + " receitas, " + tags.entries.Length + " tags.");
        return buildings.entries.Length + skills.recipes.Length + tags.entries.Length;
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
    static readonly string[] Files = { "buildings.json", "skill-combinations.json", "skill-tags.json" };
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
