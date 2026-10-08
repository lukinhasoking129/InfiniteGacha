using System;

[Serializable]
public sealed class CombatShopBook
{
    public readonly string id, skillName, category, description;
    public readonly int gemCost;
    public CombatShopBook(string id, string skillName, string category, int gemCost, string description)
    { this.id = id; this.skillName = skillName; this.category = category; this.gemCost = gemCost; this.description = description; }
}

public enum HeroGiftTheme { Gentle, Food, Knowledge, Craft, Style, Freedom, Protection }

[Serializable]
public sealed class CombatShopGift
{
    public readonly string id, name, description;
    public readonly int goldCost;
    public readonly HeroGiftTheme theme;
    public readonly bool uniqueFunctional;
    public bool FavorabilityOnly => goldCost < 10000;

    public CombatShopGift(string id, string name, int goldCost, HeroGiftTheme theme, string description,
        bool uniqueFunctional = false)
    {
        this.id = id; this.name = name; this.goldCost = goldCost; this.theme = theme;
        this.description = description; this.uniqueFunctional = uniqueFunctional;
    }
}

/// Supplemental progression sold by the Combat Shop. Despite its name, the
/// catalog deliberately contains fieldcraft and civilian disciplines too.
public static class CombatShopRules
{
    static readonly CombatShopBook[] books =
    {
        new CombatShopBook("riding_1", "Hipismo Iniciante", "Mobilidade", 500,
            "Ensina aproximação, montaria e controle básico de cavalos; habilita o herói a usar montarias compatíveis."),
        new CombatShopBook("first_aid_1", "Primeiros Socorros de Campo", "Sobrevivência", 420,
            "Reconhece hemorragias, imobiliza membros e estabiliza aliados até o retorno ao Nexus."),
        new CombatShopBook("cartography_1", "Cartografia Prática", "Exploração", 320,
            "Registra rotas, pontos de referência e riscos para tornar reconhecimento e retorno mais seguros."),
        new CombatShopBook("swimming_1", "Natação de Travessia", "Mobilidade", 280,
            "Conserva energia ao atravessar água e reduz o risco de separação em mapas inundados."),
        new CombatShopBook("camp_cooking_1", "Culinária de Acampamento", "Sustento", 300,
            "Transforma carne e ingredientes simples em refeições que preservam moral e recuperação durante expedições."),
        new CombatShopBook("signals_1", "Linguagem de Sinais", "Coordenação", 240,
            "Permite transmitir ordens simples sem voz quando visibilidade, furtividade ou distância impedem comunicação."),
        new CombatShopBook("ropes_1", "Domínio de Cordas", "Exploração", 260,
            "Aplica nós, ancoragem e descida controlada em resgate, escalada e transporte de materiais."),
        new CombatShopBook("composure_1", "Compostura", "Mental", 540,
            "Reduz a perda de Sanidade ao sofrer dano e melhora o foco em combate."),
        new CombatShopBook("pain_resistance_1", "Resistência à Dor", "Mental", 590,
            "Reduz a penalidade de ferimentos e melhora a defesa sem impedir sangramento."),
        new CombatShopBook("hunting_1", "Rastreamento de Caça", "Sobrevivência", 440,
            "A cada duas presas abatidas em dungeon de coleta, recupera uma porção adicional de carne."),
        new CombatShopBook("gathering_1", "Extração Criteriosa", "Exploração", 440,
            "A cada três coletas em dungeon, recupera uma carga adicional de material.")
    };

    static readonly CombatShopGift[] gifts =
    {
        new CombatShopGift("wildflowers", "Ramo de Flores do Jardim", 600, HeroGiftTheme.Gentle,
            "Um gesto simples. É cosmético e pode aumentar a favorabilidade de quem aprecia delicadeza."),
        new CombatShopGift("spiced_meal", "Refeição Especial", 1500, HeroGiftTheme.Food,
            "Uma refeição preparada para o herói. É cosmética/social e agrada quem valoriza sustento e companhia."),
        new CombatShopGift("field_journal", "Diário de Campo Encadernado", 2800, HeroGiftTheme.Knowledge,
            "Páginas resistentes para mapas e descobertas. É cosmético e aumenta favorabilidade quando combina com a pessoa."),
        new CombatShopGift("care_kit", "Estojo de Cuidado de Equipamento", 4500, HeroGiftTheme.Craft,
            "Ferramentas pessoais bem acabadas. É cosmético/social; não melhora diretamente o equipamento."),
        new CombatShopGift("tailored_accessory", "Acessório Sob Medida", 7500, HeroGiftTheme.Style,
            "Um adorno escolhido para a aparência do herói. Abaixo de 10 mil: somente cosmético e favorabilidade."),
        new CombatShopGift("travel_token", "Símbolo de Viagem", 9500, HeroGiftTheme.Freedom,
            "Uma lembrança do mundo anterior. Abaixo de 10 mil: somente cosmético e favorabilidade."),
        new CombatShopGift("masterwork_tools", "Ferramentas de Ofício Magistrais", 14000, HeroGiftTheme.Craft,
            "Presente funcional único: se aceito, aperfeiçoa em um nível uma aptidão civil já conhecida.", true),
        new CombatShopGift("guardian_charm", "Amuleto de Proteção Autêntico", 18000, HeroGiftTheme.Protection,
            "Presente funcional único: se aceito, fortalece permanentemente em 1 a força de vontade.", true)
    };

    public static System.Collections.Generic.IReadOnlyList<CombatShopBook> All => books;
    public static System.Collections.Generic.IReadOnlyList<CombatShopGift> Gifts => gifts;

    public static bool Buy(GameSaveData save, HeroInstance hero, CombatShopBook book, out string message)
    {
        if (save == null || hero == null || book == null) { message = "Compra inválida."; return false; }
        CombatShopBook listed = Array.Find(books, item => item.id == book.id);
        if (listed == null || listed.skillName != book.skillName || listed.gemCost != book.gemCost)
        { message = "Livro não consta no catálogo da loja."; return false; }
        if (save.activeMission != null) { message = "Conclua a missão antes de estudar um livro."; return false; }
        if (!hero.isAlive) { message = "Selecione um herói vivo."; return false; }
        HeroSkillRules.Ensure(hero);
        if (HeroSkillRules.HasLearnedAbility(hero, book.skillName))
        { message = hero.displayName + " já domina " + book.skillName + "."; return false; }
        if (!HeroSkillRules.CanLearn(hero))
        { message = "Limite de habilidades atingido para " + hero.Stars + "."; return false; }
        if (save.gems < book.gemCost)
        { message = "Gemas insuficientes: são necessárias " + book.gemCost + "."; return false; }
        save.gems -= book.gemCost;
        GameEventBus.Publish(new GemSpent(book.gemCost, "shop"));
        HeroSkillRules.AddDevelopedAbility(hero, book.skillName, book.category, "Livro da Loja de Combate", book.description);
        HeroSkillInstance learned = hero.abilities.Find(skill => skill != null &&
            string.Equals(skill.displayName, book.skillName, StringComparison.CurrentCultureIgnoreCase));
        if (learned != null) { learned.description = book.description; learned.developmentTendency = "Pode evoluir pelo uso prático em missões."; }
        message = hero.displayName + " estudou " + book.skillName + ". Gemas -" + book.gemCost + ".";
        return true;
    }

    /// <summary>
    /// Buys and immediately offers a present. Gold is spent on purchase before
    /// the personal decision, so rejection is meaningful and cannot be rerolled
    /// for free by repeatedly pressing the same button.
    /// </summary>
    public static bool BuyGift(GameSaveData save, HeroInstance hero, CombatShopGift gift, out string message)
        => BuyGift(save, hero, gift, out message, out _);

    // Structured presentation outcome; legacy callers keep identical rules/results.
    public static bool BuyGift(GameSaveData save, HeroInstance hero, CombatShopGift gift, out string message, out bool accepted)
    {
        accepted = false;
        if (save == null || hero == null || gift == null) { message = "Presente inválido."; return false; }
        if (save.activeMission != null) { message = "Presentes são entregues somente na Sala de Espera."; return false; }
        if (!hero.isAlive) { message = "Selecione um herói vivo."; return false; }
        HeroIdentityRules.UpgradeHero(hero);
        if (gift.uniqueFunctional && hero.receivedGiftIds.Contains(gift.id))
        { message = hero.displayName + " já recebeu esse presente único."; return false; }
        if (save.gold < gift.goldCost)
        { message = "Ouro insuficiente: são necessários " + gift.goldCost + "."; return false; }

        save.gold -= gift.goldCost;
        save.giftSequence = Math.Max(0, save.giftSequence) + 1;
        int affinity = GiftAffinity(hero, gift.theme);
        int chance = Math.Max(8, Math.Min(95, 44 + hero.masterApproval / 5 + hero.summoningAcceptance / 12 +
            hero.starGrade * 2 + affinity));
        int roll = PositiveHash(unchecked(save.giftSequence * 1103515245 ^ hero.visualSeed ^ StableHash(gift.id))) % 100;
        if (roll >= chance)
        {
            hero.lastMasterDecision = "Recusou o presente: " + gift.name;
            hero.masterDecisionHistory.Add(hero.lastMasterDecision);
            while (hero.masterDecisionHistory.Count > 12) hero.masterDecisionHistory.RemoveAt(0);
            message = hero.displayName + " recusou " + gift.name + ". O gosto pessoal não combinou com o presente. Ouro -" +
                gift.goldCost + ".";
            return true;
        }

        accepted = true;
        int approval = Math.Max(2, Math.Min(16, 6 + affinity / 4));
        hero.masterApproval = Math.Min(100, hero.masterApproval + approval);
        hero.trust = Math.Min(100, hero.trust + Math.Max(1, approval / 3));
        if (gift.FavorabilityOnly)
        {
            // Deliberately no attributes, experience, skill or combat bonuses.
            hero.lastMasterDecision = "Aceitou o presente cosmético: " + gift.name;
        }
        else
        {
            ApplyFunctionalGift(hero, gift);
            hero.receivedGiftIds.Add(gift.id);
            hero.lastMasterDecision = "Aceitou o presente especial: " + gift.name;
        }
        hero.masterDecisionHistory.Add(hero.lastMasterDecision);
        while (hero.masterDecisionHistory.Count > 12) hero.masterDecisionHistory.RemoveAt(0);
        message = hero.displayName + " aceitou " + gift.name + " • favorabilidade +" + approval +
            (gift.FavorabilityOnly ? " • efeito apenas cosmético/social" : " • efeito especial aplicado") +
            " • ouro -" + gift.goldCost + ".";
        return true;
    }

    static void ApplyFunctionalGift(HeroInstance hero, CombatShopGift gift)
    {
        if (gift.id == "guardian_charm") { hero.willpower = Math.Max(1, hero.willpower + 1); return; }
        if (gift.id != "masterwork_tools" || hero.aptitudes == null || hero.aptitudes.Count == 0) return;
        HeroAptitudeInstance best = hero.aptitudes[0];
        for (int i = 1; i < hero.aptitudes.Count; i++)
            if (hero.aptitudes[i] != null && (best == null || hero.aptitudes[i].level > best.level)) best = hero.aptitudes[i];
        if (best != null) best.level = Math.Min(10, Math.Max(1, best.level) + 1);
    }

    static int GiftAffinity(HeroInstance hero, HeroGiftTheme theme)
    {
        int value = 0;
        if (theme == HeroGiftTheme.Gentle && (hero.temperament == HeroTemperament.Compassionate || hero.drive == HeroDrive.Loyalty)) value += 24;
        if (theme == HeroGiftTheme.Food && (hero.temperament == HeroTemperament.Brave || Contains(hero.profession, "Coz"))) value += 22;
        if (theme == HeroGiftTheme.Knowledge && (hero.temperament == HeroTemperament.Curious || hero.drive == HeroDrive.Discovery || hero.role == HeroRole.Arcanist)) value += 25;
        if (theme == HeroGiftTheme.Craft && (Contains(hero.profession, "Ferre") || Contains(hero.profession, "Carp") || Contains(hero.profession, "Arme"))) value += 28;
        if (theme == HeroGiftTheme.Style && hero.drive == HeroDrive.Ambition) value += 20;
        if (theme == HeroGiftTheme.Freedom && (hero.drive == HeroDrive.Freedom || hero.temperament == HeroTemperament.Rebellious)) value += 26;
        if (theme == HeroGiftTheme.Protection && (hero.drive == HeroDrive.Survival || hero.temperament == HeroTemperament.Cautious)) value += 24;
        if (hero.temperament == HeroTemperament.Ruthless && theme == HeroGiftTheme.Gentle) value -= 30;
        if (hero.drive == HeroDrive.Freedom && theme == HeroGiftTheme.Protection) value -= 18;
        return value;
    }

    static bool Contains(string value, string part) => !string.IsNullOrWhiteSpace(value) &&
        value.IndexOf(part, StringComparison.CurrentCultureIgnoreCase) >= 0;
    static int StableHash(string text)
    {
        unchecked { int hash = 17; if (text != null) foreach (char c in text) hash = hash * 31 + c; return hash; }
    }
    static int PositiveHash(int value) => value == int.MinValue ? int.MaxValue : Math.Abs(value);
}
