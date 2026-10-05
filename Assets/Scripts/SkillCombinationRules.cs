using System;
using System.Collections.Generic;

[Serializable]
public sealed class SkillCombinationRecipe
{
    public readonly string id, firstTag, secondTag, resultName, category, description;
    public SkillCombinationRecipe(string id, string firstTag, string secondTag, string resultName,
        string category, string description)
    { this.id = id; this.firstTag = firstTag; this.secondTag = secondTag; this.resultName = resultName;
      this.category = category; this.description = description; }
}

/// <summary>
/// Compatible skills fuse into one replacement skill. Sources are consumed,
/// signatures preserve ancestry and a bounded fusion depth prevents a result
/// from recursively absorbing the same concepts forever.
/// </summary>
public static class SkillCombinationRules
{
    const int MaximumFusionDepth = 3;

    static readonly SkillCombinationDocument document = ContentCatalogLoader.Load<SkillCombinationDocument>(
        "Content/v1/skill-combinations", 1);
    static readonly SkillCombinationRecipe[] recipes = Array.ConvertAll(document.recipes,
        value => new SkillCombinationRecipe(value.id, value.firstTag, value.secondTag,
            value.resultName, value.category, value.description));
    static readonly string[][] Synergies = Array.ConvertAll(document.synergies,
        value => new[] { value.first, value.second });
    static readonly string[][] Oppositions = Array.ConvertAll(document.oppositions,
        value => new[] { value.first, value.second });
    static readonly SkillTagTerms[] tagTerms = ContentCatalogLoader.Load<SkillTagDocument>(
        "Content/v1/skill-tags", 1).entries;

    public static IReadOnlyList<SkillCombinationRecipe> All => recipes;

    public static bool TryCombineAll(HeroInstance hero, out string message, Predicate<HeroSkillInstance> eligible = null,
        Func<HeroSkillInstance, HashSet<string>> trainingTags = null)
    {
        message = "";
        if (hero == null || hero.abilities == null || hero.abilities.Count < 2) return false;
        if (hero.compositionVersion > 0) return ComposedSkillRules.TryCombine(hero,out message,eligible,trainingTags);
        foreach (SkillCombinationRecipe recipe in recipes)
        {
            HeroSkillInstance first = FindTagged(hero, recipe.firstTag, eligible: eligible, trainingTags: trainingTags);
            HeroSkillInstance second = FindTagged(hero, recipe.secondTag, first, eligible, trainingTags);
            if (first == null || second == null || !CanFuse(first, second, trainingTags)) continue;
            // A recipe whose output is already one of its sources is a no-op,
            // not an assimilation. Removing and recreating it hid unrelated
            // skills behind the same visible name.
            if (SameName(recipe.resultName, first.displayName) || SameName(recipe.resultName, second.displayName)) continue;
            string signature = CombinedSignature(first, second);
            if (HasSignature(hero, signature)) continue;
            if (eligible != null && !eligible(new HeroSkillInstance { displayName = recipe.resultName,
                assimilatedAbilityNames = new List<string> { first.displayName, second.displayName } })) continue;
            HeroSkillInstance result = HeroSkillRules.FuseAbilities(hero, first, second, recipe.resultName,
                recipe.category, first.displayName + " + " + second.displayName,
                "Desenvolvida ao integrar duas disciplinas compatíveis; as habilidades de origem foram assimiladas.",
                recipe.description, Math.Max(first.fusionDepth, second.fusionDepth) + 1, signature);
            if (result == null) continue;
            message = first.displayName + " e " + second.displayName + " foram assimiladas em " + result.displayName + ".";
            GameEventBus.Publish(new SkillCombined(hero.instanceId,result.skillId));
            return true;
        }
        return TryProceduralFusion(hero, out message, eligible, trainingTags);
    }

    static bool TryProceduralFusion(HeroInstance hero, out string message, Predicate<HeroSkillInstance> eligible,
        Func<HeroSkillInstance, HashSet<string>> trainingTags)
    {
        message = "";
        var candidates = eligible == null ? new List<HeroSkillInstance>(hero.abilities) : hero.abilities.FindAll(eligible);
        candidates.Sort((a, b) => string.Compare(a == null ? "" : a.skillId, b == null ? "" : b.skillId, StringComparison.Ordinal));
        for (int i = 0; i < candidates.Count; i++) for (int j = i + 1; j < candidates.Count; j++)
        {
            HeroSkillInstance first = candidates[i], second = candidates[j];
            if (!CanFuse(first, second, trainingTags) || IsCoveredByNamedRecipe(first, second, trainingTags) ||
                !Compatible(SelectedTags(first, trainingTags), SelectedTags(second, trainingTags))) continue;
            string signature = CombinedSignature(first, second);
            if (HasSignature(hero, signature)) continue;
            int hash = StableHash(signature);
            string[] forms = { "Convergência", "Arte", "Postura", "Ressonância", "Disciplina", "Instinto", "Técnica" };
            string name = forms[Positive(hash) % forms.Length] + " de " + CompactConcept(first.displayName) + " e " + CompactConcept(second.displayName);
            if (eligible != null && !eligible(new HeroSkillInstance { displayName = name,
                assimilatedAbilityNames = new List<string> { first.displayName, second.displayName } })) continue;
            string description = BuildDescription(first, second);
            HeroSkillInstance result = HeroSkillRules.FuseAbilities(hero, first, second, name, "Combinação procedimental",
                first.displayName + " + " + second.displayName,
                "Formada por sinergia prática; os fundamentos anteriores agora existem apenas dentro desta disciplina.",
                description, Math.Max(first.fusionDepth, second.fusionDepth) + 1, signature);
            if (result == null) continue;
            result.skillId = "fusion_" + unchecked((uint)StableHash(signature)).ToString("x8");
            GameEventBus.Publish(new SkillCombined(hero.instanceId,result.skillId));
            message = first.displayName + " e " + second.displayName + " foram assimiladas em " + result.displayName + ".";
            return true;
        }
        return false;
    }

    static bool IsCoveredByNamedRecipe(HeroSkillInstance first, HeroSkillInstance second,
        Func<HeroSkillInstance, HashSet<string>> trainingTags = null)
    {
        HashSet<string> firstTags = SelectedTags(first, trainingTags), secondTags = SelectedTags(second, trainingTags);
        foreach (SkillCombinationRecipe recipe in recipes)
        {
            bool firstIsResult = SameName(first.displayName, recipe.resultName);
            bool secondIsResult = SameName(second.displayName, recipe.resultName);
            if (firstIsResult && (secondTags.Contains(recipe.firstTag) || secondTags.Contains(recipe.secondTag))) return true;
            if (secondIsResult && (firstTags.Contains(recipe.firstTag) || firstTags.Contains(recipe.secondTag))) return true;
        }
        return false;
    }

    static bool CanFuse(HeroSkillInstance first, HeroSkillInstance second,
        Func<HeroSkillInstance, HashSet<string>> trainingTags = null)
    {
        return first != null && second != null && first != second &&
            first.fusionDepth < MaximumFusionDepth && second.fusionDepth < MaximumFusionDepth &&
            !Opposed(SelectedTags(first, trainingTags), SelectedTags(second, trainingTags));
    }

    internal static bool Compatible(HashSet<string> first, HashSet<string> second)
    {
        if (Opposed(first, second)) return false;
        foreach (string tag in first) if (second.Contains(tag)) return true;
        foreach (string[] pair in Synergies)
            if (first.Contains(pair[0]) && second.Contains(pair[1]) || first.Contains(pair[1]) && second.Contains(pair[0])) return true;
        return false;
    }

    internal static bool Opposed(HashSet<string> first, HashSet<string> second)
    {
        foreach (string[] pair in Oppositions)
            if (first.Contains(pair[0]) && second.Contains(pair[1]) || first.Contains(pair[1]) && second.Contains(pair[0])) return true;
        return false;
    }

    static string BuildDescription(HeroSkillInstance first, HeroSkillInstance second)
    {
        HashSet<string> tags = Tags(first); tags.UnionWith(Tags(second));
        if (tags.Contains("hunting") && tags.Contains("gathering"))
            return "Segue sinais de fauna até recursos próximos e aproveita carne, couro e partes úteis sem confundir caça com coleta mineral.";
        if (tags.Contains("ranged") && tags.Contains("mobility"))
            return "Mantém uma linha de tiro enquanto reposiciona o corpo, favorecendo distância segura e disparos durante movimento.";
        if (tags.Contains("arcane") && tags.Contains("tactics"))
            return "Calcula área, alcance e tempo da magia conforme a formação, reduzindo desperdício de mana e fogo amigo.";
        if (tags.Contains("pain") && tags.Contains("will"))
            return "Sustenta ações conscientes sob dor severa, mas não impede sangramento, quebra de equipamento ou morte.";
        return "Integra o timing de " + first.displayName.ToLowerInvariant() + " com os princípios de " +
            second.displayName.ToLowerInvariant() + ", produzindo um único padrão de ação dependente de ambos.";
    }

    public static string CompatibilityPreview(HeroInstance hero)
    {
        if (hero == null || hero.abilities == null) return "Nenhuma combinação disponível.";
        foreach (SkillCombinationRecipe recipe in recipes)
        {
            HeroSkillInstance first = FindTagged(hero, recipe.firstTag);
            HeroSkillInstance second = FindTagged(hero, recipe.secondTag, first);
            if (first != null && second != null && CanFuse(first, second))
                return first.displayName + " + " + second.displayName + " → " + recipe.resultName + " (origens assimiladas)";
        }
        for (int i = 0; i < hero.abilities.Count; i++) for (int j = i + 1; j < hero.abilities.Count; j++)
            if (CanFuse(hero.abilities[i], hero.abilities[j]) && Compatible(Tags(hero.abilities[i]), Tags(hero.abilities[j])))
                return hero.abilities[i].displayName + " + " + hero.abilities[j].displayName + " → combinação compatível";
        return "Nenhuma combinação sinérgica disponível; habilidades opostas não podem ser fundidas.";
    }

    static HeroSkillInstance FindTagged(HeroInstance hero, string tag, HeroSkillInstance except = null,
        Predicate<HeroSkillInstance> eligible = null, Func<HeroSkillInstance, HashSet<string>> trainingTags = null)
    {
        foreach (HeroSkillInstance skill in hero.abilities)
            if (skill != null && skill != except && (eligible == null || eligible(skill)) && SelectedTags(skill, trainingTags).Contains(tag)) return skill;
        return null;
    }

    public static HashSet<string> Tags(HeroSkillInstance skill)
    {
        var tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (skill == null) return tags;
        if (skill.composition != null && skill.composition.version > 0) { tags.UnionWith(skill.composition.tags); return tags; }
        string value = ((skill.displayName ?? "") + " " + (skill.category ?? "") + " " +
            (skill.lineage ?? "") + " " + (skill.description ?? "")).ToLowerInvariant();
        foreach (SkillTagTerms entry in tagTerms)
            AddIf(tags, value, entry.tag, entry.terms);
        return tags;
    }

    static HashSet<string> SelectedTags(HeroSkillInstance skill, Func<HeroSkillInstance, HashSet<string>> selector) =>
        selector == null ? Tags(skill) : selector(skill);

    static void AddIf(HashSet<string> tags, string value, string tag, params string[] terms)
    { foreach (string term in terms) if (value.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0) { tags.Add(tag); return; } }

    static string CombinedSignature(HeroSkillInstance first, HeroSkillInstance second)
    {
        var leaves = new SortedSet<string>(StringComparer.Ordinal);
        AddSignatureLeaves(leaves, first); AddSignatureLeaves(leaves, second);
        return string.Join("|", leaves);
    }

    static void AddSignatureLeaves(SortedSet<string> leaves, HeroSkillInstance skill)
    {
        string value = string.IsNullOrWhiteSpace(skill.fusionSignature) ?
            (string.IsNullOrWhiteSpace(skill.skillId) ? skill.displayName : skill.skillId) : skill.fusionSignature;
        foreach (string part in value.Split('|')) if (!string.IsNullOrWhiteSpace(part)) leaves.Add(part.Trim());
    }

    static bool HasSignature(HeroInstance hero, string signature) => hero.abilities.Exists(skill => skill != null &&
        string.Equals(skill.fusionSignature, signature, StringComparison.Ordinal));

    static string CompactConcept(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "experiência";
        string compact = value.Replace("Proficiência com ", "").Replace("Proficiência em ", "")
            .Replace(" básica", "").Replace(" básico", "").Replace("Fundamentos de ", "").Trim();
        return compact.Length <= 28 ? compact : compact.Substring(0, 28).TrimEnd() + "…";
    }

    static int StableHash(string value)
    { unchecked { int hash = 23; if (value != null) foreach (char character in value) hash = hash * 31 + character; return hash; } }
    static int Positive(int value) => value == int.MinValue ? int.MaxValue : Math.Abs(value);
    static bool SameName(string first, string second) => string.Equals(first, second, StringComparison.CurrentCultureIgnoreCase);
}
