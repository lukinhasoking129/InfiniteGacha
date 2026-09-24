using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    GameObject combatShopPanel;
    Text combatShopHero, combatShopMessage;
    RectTransform combatShopRows;
    ScrollRect combatShopScroll;
    int combatShopHeroIndex;

    void BuildCombatShopUI(Transform canvas)
    {
        RectTransform panel = Panel("CombatShop", canvas);
        combatShopPanel = panel.gameObject;
        Label(panel, "Title", "LOJA DE COMBATE  •  PROGRESSÃO SUPLEMENTAR", 0.04f, 0.88f, 0.96f, 0.97f, 22);
        Button(panel, "PreviousHero", "◀", 0.04f, 0.79f, 0.11f, 0.87f, () => CycleCombatShopHero(-1));
        combatShopHero = Label(panel, "Hero", "", 0.12f, 0.79f, 0.74f, 0.87f, 16);
        combatShopHero.alignment = TextAnchor.MiddleCenter;
        Button(panel, "NextHero", "▶", 0.75f, 0.79f, 0.83f, 0.87f, () => CycleCombatShopHero(1));
        Button(panel, "Close", "VOLTAR À BASE", 0.845f, 0.79f, 0.97f, 0.87f, CloseCombatShop);
        combatShopScroll = RowsScroll(panel, "Books", 0.04f, 0.14f, 0.96f, 0.77f, out combatShopRows);
        combatShopScroll.vertical = true;
        combatShopMessage = Label(panel, "Message", "", 0.04f, 0.03f, 0.96f, 0.12f, 14);
        combatShopMessage.alignment = TextAnchor.MiddleCenter;
        combatShopPanel.SetActive(false);
    }

    void OpenCombatShop()
    {
        combatShopHeroIndex = Mathf.Clamp(combatShopHeroIndex, 0, Mathf.Max(0, GameSaveService.Current.heroes.Count - 1));
        Show(NexusPage.CombatShop);
    }

    void HideCombatShop() { if (combatShopPanel != null) combatShopPanel.SetActive(false); }
    void CloseCombatShop() { Show(NexusPage.Nexus); }

    void CycleCombatShopHero(int direction)
    {
        int count = GameSaveService.Current.heroes == null ? 0 : GameSaveService.Current.heroes.Count;
        if (count == 0) return;
        combatShopHeroIndex = (combatShopHeroIndex + direction + count) % count;
        RefreshCombatShop();
    }

    HeroInstance CombatShopHero()
    {
        var heroes = GameSaveService.Current.heroes;
        if (heroes == null || heroes.Count == 0) return null;
        combatShopHeroIndex = Mathf.Clamp(combatShopHeroIndex, 0, heroes.Count - 1);
        return heroes[combatShopHeroIndex];
    }

    void RefreshCombatShop()
    {
        if (combatShopRows == null) return;
        ClearRows(combatShopRows);
        HeroInstance hero = CombatShopHero();
        combatShopHero.text = hero == null ? "Nenhum herói disponível" : hero.displayName + "  " + hero.Stars +
            "  •  " + hero.abilities.Count + "/" + HeroSkillRules.SkillCapacity(hero) + " habilidades  •  GEMAS " +
            GameSaveService.Current.gems + "  •  OURO " + GameSaveService.Current.gold;
        int index = 0;
        foreach (CombatShopBook book in CombatShopRules.All)
        {
            RectTransform row = Row(combatShopRows, "Book_" + book.id);
            LayoutElement rowLayout = row.GetComponent<LayoutElement>();
            rowLayout.minHeight = rowLayout.preferredHeight = 92f;
            row.GetComponent<Image>().color = index % 2 == 0 ? new Color(0.05f, 0.09f, 0.15f, 0.96f) : new Color(0.07f, 0.11f, 0.18f, 0.96f);
            Text name = Label(row, "Name", book.skillName + "  •  " + book.gemCost + " GEMAS", 0.025f, 0.55f, 0.73f, 0.94f, 15);
            name.fontStyle = FontStyle.Bold; name.color = new Color(0.86f, 0.72f, 1f);
            Text description = Label(row, "Description", book.description, 0.025f, 0.08f, 0.74f, 0.56f, 12);
            description.resizeTextForBestFit = true; description.resizeTextMinSize = 9; description.resizeTextMaxSize = 12;
            CombatShopBook captured = book;
            Button(row, "Buy", hero != null && HeroSkillRules.HasLearnedAbility(hero, book.skillName) ? "APRENDIDO" : "COMPRAR",
                0.77f, 0.19f, 0.975f, 0.81f, () => BuyCombatShopBook(captured));
            index++;
        }
        foreach (CombatShopGift gift in CombatShopRules.Gifts)
        {
            RectTransform row = Row(combatShopRows, "Gift_" + gift.id);
            LayoutElement rowLayout = row.GetComponent<LayoutElement>();
            rowLayout.minHeight = rowLayout.preferredHeight = 92f;
            row.GetComponent<Image>().color = index % 2 == 0 ? new Color(0.14f, 0.075f, 0.11f, 0.97f) : new Color(0.11f, 0.065f, 0.12f, 0.97f);
            Text name = Label(row, "Name", "PRESENTE • " + gift.name + "  •  " + gift.goldCost + " OURO",
                0.025f, 0.55f, 0.73f, 0.94f, 15);
            name.fontStyle = FontStyle.Bold; name.color = gift.FavorabilityOnly ? new Color(1f, 0.72f, 0.82f) : new Color(1f, 0.82f, 0.42f);
            Text description = Label(row, "Description", gift.description + " O herói pode recusar.",
                0.025f, 0.08f, 0.74f, 0.56f, 12);
            description.resizeTextForBestFit = true; description.resizeTextMinSize = 9; description.resizeTextMaxSize = 12;
            CombatShopGift captured = gift;
            bool received = hero != null && gift.uniqueFunctional && hero.receivedGiftIds != null && hero.receivedGiftIds.Contains(gift.id);
            Button(row, "Offer", received ? "JÁ RECEBIDO" : "COMPRAR E OFERECER", 0.77f, 0.19f, 0.975f, 0.81f,
                () => BuyCombatShopGift(captured));
            index++;
        }
        RebuildRows(combatShopRows, combatShopScroll);
    }

    void BuyCombatShopBook(CombatShopBook book)
    {
        if (CombatShopRules.Buy(GameSaveService.Current, CombatShopHero(), book, out string message))
        { GameSaveService.Save(); ui.inventory.NotifyProgressChanged(); }
        combatShopMessage.text = message;
        RefreshCombatShop();
    }

    void BuyCombatShopGift(CombatShopGift gift)
    {
        if (CombatShopRules.BuyGift(GameSaveService.Current, CombatShopHero(), gift, out string message))
        { GameSaveService.Save(); ui.inventory.NotifyProgressChanged(); }
        combatShopMessage.text = message;
        RefreshCombatShop();
    }
}
