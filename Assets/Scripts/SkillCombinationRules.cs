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

    static readonly SkillCombinationRecipe[] recipes =
    {
        new SkillCombinationRecipe("sword_shield", "sword", "shield", "Proficiência em espada e escudo básica", "Proficiência combinada",
            "Permite alternar corte, aparo e cobertura sem abrir a guarda; exige espada e escudo equipados para produzir o efeito completo."),
        new SkillCombinationRecipe("spear_shield", "spear", "shield", "Formação de lança e escudo básica", "Proficiência combinada",
            "Mantém o inimigo na ponta da lança enquanto o escudo fecha a linha de avanço; melhora controle de alcance e defesa frontal."),
        new SkillCombinationRecipe("impact_shield", "impact", "shield", "Bastião de impacto básico", "Proficiência combinada",
            "Usa a guarda como apoio para golpes de maça ou martelo, trocando mobilidade por interrupção e domínio de espaço."),
        new SkillCombinationRecipe("axe_shield", "axe", "shield", "Guarda do lenhador de guerra básica", "Proficiência combinada",
            "Conserva proteção curta entre golpes amplos de machado e reduz a abertura criada por ataques pesados."),
        new SkillCombinationRecipe("ranged_precision", "ranged", "precision", "Tiro de precisão disciplinado básico", "Técnica combinada",
            "Controla respiração, queda e momento do disparo para atingir pontos vulneráveis a longa distância."),
        new SkillCombinationRecipe("ranged_scouting", "ranged", "scouting", "Reconhecimento armado básico", "Técnica combinada",
            "Marca ameaças enquanto se desloca e escolhe linhas de tiro que preservam distância e visibilidade."),
        new SkillCombinationRecipe("hunting_scouting", "hunting", "scouting", "Rastreamento de caça básico", "Técnica de campo",
            "Interpreta pegadas, vento e comportamento animal para encontrar fauna e preparar uma aproximação segura."),
        new SkillCombinationRecipe("hunting_ranged", "hunting", "ranged", "Tiro de caça básico", "Técnica de campo",
            "Converte conhecimento de anatomia da presa em disparos limpos que preservam partes úteis do animal."),
        new SkillCombinationRecipe("gathering_scouting", "gathering", "scouting", "Prospecção de campo básica", "Técnica de coleta",
            "Lê o terreno à distância para localizar veios, plantas e depósitos antes que a equipe se exponha."),
        new SkillCombinationRecipe("dagger_mobility", "dagger", "mobility", "Infiltração com adagas básica", "Técnica combinada",
            "Usa passos curtos e mudanças de ângulo para alcançar brechas onde uma lâmina curta pode agir."),
        new SkillCombinationRecipe("sword_duel", "sword", "duel", "Esgrima de duelo básica", "Técnica combinada",
            "Lê intenção, distância e ritmo de um oponente para transformar fundamentos de espada em resposta de duelo."),
        new SkillCombinationRecipe("staff_arcane", "staff", "arcane", "Canalização por cajado básica", "Técnica combinada",
            "Estabiliza fluxo de mana através do cajado, reduzindo dispersão ao formar e sustentar feitiços."),
        new SkillCombinationRecipe("staff_healing", "staff", "healing", "Canalização restauradora básica", "Técnica combinada",
            "Conduz energia de socorro através do foco para alcançar feridos sem abandonar uma posição segura."),
        new SkillCombinationRecipe("healing_arcane", "healing", "arcane", "Socorro arcano básico", "Técnica combinada",
            "Combina leitura clínica e controle de mana para estabilizar feridos sem transformar medicina em uma técnica ofensiva."),
        new SkillCombinationRecipe("defense_healing", "defense", "healing", "Guarda de retaguarda básica", "Técnica combinada",
            "Cria espaço protegido para triagem e tratamento enquanto acompanha ameaças próximas."),
        new SkillCombinationRecipe("defense_leadership", "defense", "leadership", "Comando de linha defensiva básico", "Técnica combinada",
            "Transforma leitura defensiva em ordens curtas para fechar brechas e preservar a formação."),
        new SkillCombinationRecipe("tactics_leadership", "tactics", "leadership", "Comando tático básico", "Técnica combinada",
            "Une leitura do campo e autoridade para coordenar prioridades sem sobrepor uma ordem direta do Mestre."),
        new SkillCombinationRecipe("arcane_precision", "arcane", "precision", "Controle arcano preciso básico", "Técnica combinada",
            "Molda mana com precisão deliberada, diminuindo desperdício e risco de atingir aliados."),
        new SkillCombinationRecipe("sanity_will", "sanity", "will", "Compostura resoluta básica", "Disciplina mental",
            "Usa vontade treinada para recuperar o julgamento sob terror, retardando perda de sanidade sem ignorar trauma."),
        new SkillCombinationRecipe("pain_will", "pain", "will", "Tenacidade sob dor básica", "Disciplina mental",
            "Mantém ações simples apesar da dor intensa; não estanca hemorragias nem impede consequências permanentes.")
    };

    static readonly string[][] Synergies =
    {
        new[] { "sword", "defense" }, new[] { "spear", "precision" }, new[] { "impact", "vanguard" },
        new[] { "axe", "hunting" }, new[] { "dagger", "duel" }, new[] { "ranged", "mobility" },
        new[] { "arcane", "tactics" }, new[] { "arcane", "healing" }, new[] { "defense", "leadership" },
        new[] { "healing", "pain" }, new[] { "hunting", "gathering" }, new[] { "gathering", "precision" },
        new[] { "sanity", "will" }, new[] { "pain", "will" }, new[] { "fury", "pain" }
    };

    static readonly string[][] Oppositions =
    {
        new[] { "fire", "water" }, new[] { "fury", "sanity" }, new[] { "stealth", "vanguard" },
        new[] { "healing", "fury" }
    };

    public static IReadOnlyList<SkillCombinationRecipe> All => recipes;

    public static bool TryCombineAll(HeroInstance hero, out string message)
    {
        message = "";
        if (hero == null || hero.abilities == null || hero.abilities.Count < 2) return false;
        foreach (SkillCombinationRecipe recipe in recipes)
        {
            HeroSkillInstance first = FindTagged(hero, recipe.firstTag);
            HeroSkillInstance second = FindTagged(hero, recipe.secondTag, first);
            if (first == null || second == null || !CanFuse(first, second)) continue;
            // A recipe whose output is already one of its sources is a no-op,
            // not an assimilation. Removing and recreating it hid unrelated
            // skills behind the same visible name.
            if (SameName(recipe.resultName, first.displayName) || SameName(recipe.resultName, second.displayName)) continue;
            string signature = CombinedSignature(first, second);
            if (HasSignature(hero, signature)) continue;
            HeroSkillInstance result = HeroSkillRules.FuseAbilities(hero, first, second, recipe.resultName,
                recipe.category, first.displayName + " + " + second.displayName,
                "Desenvolvida ao integrar duas disciplinas compatíveis; as habilidades de origem foram assimiladas.",
                recipe.description, Math.Max(first.fusionDepth, second.fusionDepth) + 1, signature);
            if (result == null) continue;
            message = first.displayName + " e " + second.displayName + " foram assimiladas em " + result.displayName + ".";
            return true;
        }
        return TryProceduralFusion(hero, out message);
    }

    static bool TryProceduralFusion(HeroInstance hero, out string message)
    {
        message = "";
        var candidates = new List<HeroSkillInstance>(hero.abilities);
        candidates.Sort((a, b) => string.Compare(a == null ? "" : a.skillId, b == null ? "" : b.skillId, StringComparison.Ordinal));
        for (int i = 0; i < candidates.Count; i++) for (int j = i + 1; j < candidates.Count; j++)
        {
            HeroSkillInstance first = candidates[i], second = candidates[j];
            if (!CanFuse(first, second) || IsCoveredByNamedRecipe(first, second) || !Compatible(Tags(first), Tags(second))) continue;
            string signature = CombinedSignature(first, second);
            if (HasSignature(hero, signature)) continue;
            int hash = StableHash(signature);
            string[] forms = { "Convergência", "Arte", "Postura", "Ressonância", "Disciplina", "Instinto", "Técnica" };
            string name = forms[Positive(hash) % forms.Length] + " de " + CompactConcept(first.displayName) + " e " + CompactConcept(second.displayName);
            string description = BuildDescription(first, second);
            HeroSkillInstance result = HeroSkillRules.FuseAbilities(hero, first, second, name, "Combinação procedimental",
                first.displayName + " + " + second.displayName,
                "Formada por sinergia prática; os fundamentos anteriores agora existem apenas dentro desta disciplina.",
                description, Math.Max(first.fusionDepth, second.fusionDepth) + 1, signature);
            if (result == null) continue;
            result.skillId = "fusion_" + unchecked((uint)StableHash(signature)).ToString("x8");
            message = first.displayName + " e " + second.displayName + " foram assimiladas em " + result.displayName + ".";
            return true;
        }
        return false;
    }

    static bool IsCoveredByNamedRecipe(HeroSkillInstance first, HeroSkillInstance second)
    {
        HashSet<string> firstTags = Tags(first), secondTags = Tags(second);
        foreach (SkillCombinationRecipe recipe in recipes)
        {
            bool firstIsResult = SameName(first.displayName, recipe.resultName);
            bool secondIsResult = SameName(second.displayName, recipe.resultName);
            if (firstIsResult && (secondTags.Contains(recipe.firstTag) || secondTags.Contains(recipe.secondTag))) return true;
            if (secondIsResult && (firstTags.Contains(recipe.firstTag) || firstTags.Contains(recipe.secondTag))) return true;
        }
        return false;
    }

    static bool CanFuse(HeroSkillInstance first, HeroSkillInstance second)
    {
        return first != null && second != null && first != second &&
            first.fusionDepth < MaximumFusionDepth && second.fusionDepth < MaximumFusionDepth &&
            !Opposed(Tags(first), Tags(second));
    }

    static bool Compatible(HashSet<string> first, HashSet<string> second)
    {
        if (Opposed(first, second)) return false;
        foreach (string tag in first) if (second.Contains(tag)) return true;
        foreach (string[] pair in Synergies)
            if (first.Contains(pair[0]) && second.Contains(pair[1]) || first.Contains(pair[1]) && second.Contains(pair[0])) return true;
        return false;
    }

    static bool Opposed(HashSet<string> first, HashSet<string> second)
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

    static HeroSkillInstance FindTagged(HeroInstance hero, string tag, HeroSkillInstance except = null)
    {
        foreach (HeroSkillInstance skill in hero.abilities)
            if (skill != null && skill != except && Tags(skill).Contains(tag)) return skill;
        return null;
    }

    static HashSet<string> Tags(HeroSkillInstance skill)
    {
        var tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (skill == null) return tags;
        string value = ((skill.displayName ?? "") + " " + (skill.category ?? "") + " " +
            (skill.lineage ?? "") + " " + (skill.description ?? "")).ToLowerInvariant();
        AddIf(tags, value, "sword", "espada", "esgrima");
        // "guarda" is a generic fencing/defensive word. Treating it as a
        // shield made Duel Fencing + Impact proficiency falsely fuse into an
        // impact-and-shield skill even when no shield discipline existed.
        AddIf(tags, value, "shield", "escudo", "bastião", "broquel");
        AddIf(tags, value, "spear", "lança"); AddIf(tags, value, "ranged", "arco", "besta", "disparo", "arquearia", "atirador");
        AddIf(tags, value, "staff", "cajado"); AddIf(tags, value, "impact", "impacto", "maça", "martelo");
        AddIf(tags, value, "axe", "machado"); AddIf(tags, value, "dagger", "adaga");
        AddIf(tags, value, "precision", "precis", "mira", "controle"); AddIf(tags, value, "scouting", "reconhecimento", "batedor", "patrulheiro");
        AddIf(tags, value, "mobility", "mobilidade", "passo", "agilidade", "infiltra"); AddIf(tags, value, "duel", "duelo", "duelista", "estocada");
        AddIf(tags, value, "arcane", "arcano", "mágic", "mana"); AddIf(tags, value, "healing", "socorro", "cura", "curandeiro", "restaura", "médic");
        AddIf(tags, value, "defense", "defesa", "guarda", "bastião", "escudo"); AddIf(tags, value, "leadership", "liderança", "comando", "líder");
        AddIf(tags, value, "tactics", "tática", "lógica de combate", "formação"); AddIf(tags, value, "vanguard", "vanguarda", "avanço");
        AddIf(tags, value, "sanity", "sanidade", "compostura", "âncora mental", "sangue frio"); AddIf(tags, value, "pain", "dor", "ferimento", "sobrevivência");
        AddIf(tags, value, "fury", "berserk", "fúria", "desesperado"); AddIf(tags, value, "will", "vontade", "determinação", "implacável");
        AddIf(tags, value, "hunting", "caça", "caçador", "presa", "rastrea"); AddIf(tags, value, "gathering", "coleta", "prospecção", "extração", "mineração");
        AddIf(tags, value, "fire", "fogo", "chama", "ígneo"); AddIf(tags, value, "water", "água", "gelo", "maré");
        AddIf(tags, value, "stealth", "furtiv", "silencioso", "sombra");
        return tags;
    }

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
