using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    GameObject researchPanel;
    Text researchSummary, researchWorkers, researchMessage;
    readonly Button[] researchTrackButtons = new Button[3];
    string researchBuildingId;
    NexusResearchTrack selectedResearchTrack;

    void BuildResearchUI(Transform parent)
    {
        RectTransform panel = Rect("NexusResearch", parent, 0.08f, 0.08f, 0.92f, 0.91f);
        researchPanel = panel.gameObject;
        panel.gameObject.AddComponent<Image>().color = new Color(0.010f, 0.022f, 0.052f, 0.995f);
        Outline outline = panel.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.38f, 0.76f, 1f, 0.95f); outline.effectDistance = new Vector2(3f, -3f);
        Text heading = Label(panel, "Title", "PESQUISA DO NEXUS", 0.04f, 0.88f, 0.70f, 0.975f, 22);
        heading.fontStyle = FontStyle.Bold;
        Button(panel, "Close", "VOLTAR À BASE", 0.75f, 0.90f, 0.96f, 0.97f, CloseResearch);
        for (int i = 0; i < researchTrackButtons.Length; i++)
        {
            int captured = i;
            float x0 = 0.04f + i * 0.31f;
            researchTrackButtons[i] = Button(panel, "Track" + i, NexusResearchRules.TrackName((NexusResearchTrack)i).ToUpperInvariant(),
                x0, 0.69f, x0 + 0.285f, 0.85f, () => SelectResearchTrack((NexusResearchTrack)captured));
        }
        researchSummary = Label(panel, "Summary", "", 0.05f, 0.35f, 0.64f, 0.66f, 15, TextAnchor.UpperLeft);
        researchSummary.resizeTextForBestFit = true; researchSummary.resizeTextMinSize = 11; researchSummary.resizeTextMaxSize = 15;
        researchWorkers = Label(panel, "Workers", "", 0.67f, 0.35f, 0.95f, 0.66f, 13, TextAnchor.UpperLeft);
        researchWorkers.resizeTextForBestFit = true; researchWorkers.resizeTextMinSize = 9;
        Button(panel, "BuyPoint", "CONVERTER 10 GEMAS E ALOCAR", 0.18f, 0.22f, 0.62f, 0.32f, BuyResearchPoint);
        Button(panel, "StudyMagic", "ESTUDO ARCANO INDIVIDUAL", 0.65f, 0.22f, 0.95f, 0.32f, StudySelectedHero);
        Button(panel, "Alchemy", "ABRIR ALQUIMIA", 0.65f, 0.11f, 0.95f, 0.20f, OpenAlchemyFromResearch);
        researchMessage = Label(panel, "Message", "Escolha uma linha. Cada compra consome exatamente 10 gemas.",
            0.05f, 0.05f, 0.62f, 0.19f, 13, TextAnchor.MiddleCenter);
        researchPanel.SetActive(false);
    }

    void OpenResearch(NexusBuildingState building)
    {
        if (!RequireTutorialAction("Facilities")) return;
        if (!NexusResearchRules.IsResearchFacility(building)) { OnBaseFeedback("Selecione uma instalação de pesquisa."); return; }
        researchBuildingId = building.instanceId;
        selectedResearchTrack = (NexusResearchTrack)Mathf.Clamp(GameSaveService.Current.selectedResearchTrack, 0, 2);
        if (!NexusResearchRules.IsUnlocked(GameSaveService.Current, selectedResearchTrack)) selectedResearchTrack = NexusResearchTrack.HeroReaction;
        CloseBasePopups();
        researchPanel.SetActive(true);
        researchPanel.transform.SetAsLastSibling();
        RefreshResearch();
    }

    void CloseResearch()
    {
        HideResearchUI();
        NexusBuildingState building = NexusBaseRules.Find(GameSaveService.Current, researchBuildingId);
        if (building != null) RefreshBaseContext(building);
    }

    void HideResearchUI()
    {
        if (researchPanel != null) researchPanel.SetActive(false);
    }

    void SelectResearchTrack(NexusResearchTrack track)
    {
        selectedResearchTrack = track;
        GameSaveService.Current.selectedResearchTrack = (int)track;
        RefreshResearch();
    }

    void RefreshResearch()
    {
        if (researchPanel == null || !researchPanel.activeSelf) return;
        GameSaveData save = GameSaveService.Current;
        NexusBuildingState building = NexusBaseRules.Find(save, researchBuildingId);
        if (building == null) { HideResearchUI(); return; }
        for (int i = 0; i < researchTrackButtons.Length; i++)
        {
            NexusResearchTrack track = (NexusResearchTrack)i;
            int level = NexusResearchRules.Level(save, track);
            FeatureAvailabilityUI.Apply(researchTrackButtons[i],NexusResearchRules.TrackName(track).ToUpperInvariant()+"\nNÍVEL "+level,
                FeatureAvailabilityRules.For(save,(GatedFeature)((int)GatedFeature.ResearchReaction+i)));
        }
        int current = NexusResearchRules.Level(save, selectedResearchTrack);
        int required = NexusResearchRules.PointsRequired(current);
        researchSummary.text = NexusResearchRules.TrackName(selectedResearchTrack).ToUpperInvariant() +
            "\nNÍVEL " + current + "/" + NexusResearchRules.MaxLevel +
            (required > 0 ? " • " + NexusResearchRules.Points(save, selectedResearchTrack) + "/" + required + " PONTOS" : " • CONCLUÍDA") +
            "\n\n" + NexusResearchRules.TrackBenefit(save, selectedResearchTrack) +
            (selectedResearchTrack == NexusResearchTrack.HeroReaction && current > 0 ?
                "\n\nALCANCE ATUAL • " + NexusResearchRules.ReactionBeneficiarySummary(save) : "") +
            "\n\nCUSTO FIXO • 10 gemas = 1 ponto-base. A eficiência produz progresso adicional acumulado.";
        List<HeroInstance> workers = NexusResearchRules.Researchers(save, building);
        var names = new List<string>();
        foreach (HeroInstance hero in workers) names.Add(hero.displayName + " • INT " + hero.intelligence +
            (hero.researchDiscontent > 0 ? " • descontentamento " + hero.researchDiscontent : ""));
        researchWorkers.text = "PESQUISADORES " + workers.Count + "/" + (1 + NexusStaffingRules.AssistantCapacity(building)) +
            "\nEFICIÊNCIA " + NexusResearchRules.EfficiencyPercent(save, building) + "%\n\n" +
            (names.Count == 0 ? "Nenhum pesquisador elegível. Use EQUIPE DE TRABALHO e escolha magos, estudiosos ou ofícios intelectuais." : string.Join("\n", names.ToArray()));
        FeatureAvailabilityUI.Apply(researchPanel.transform.Find("StudyMagic").GetComponent<Button>(),"ESTUDO ARCANO INDIVIDUAL",FeatureAvailabilityRules.For(save,GatedFeature.Study,building));
        FeatureAvailabilityUI.Apply(researchPanel.transform.Find("Alchemy").GetComponent<Button>(),"ABRIR ALQUIMIA",FeatureAvailabilityRules.For(save,GatedFeature.Alchemy));
    }

    void BuyResearchPoint()
    {
        NexusBuildingState building = NexusBaseRules.Find(GameSaveService.Current, researchBuildingId);
        bool changed = NexusResearchRules.TryBuyAndAllocatePoint(GameSaveService.Current, building, selectedResearchTrack, out string message);
        researchMessage.text = message;
        if (changed) SaveResearchProgress();
        RefreshResearch();
    }

    void StudySelectedHero()
    {
        NexusBuildingState building = NexusBaseRules.Find(GameSaveService.Current, researchBuildingId);
        HeroInstance hero = selectedBaseHero != null && selectedBaseHero.isAlive ? selectedBaseHero : NexusHero();
        if (building == null || building.type != NexusBuildingType.Library && building.type != NexusBuildingType.MagicHall)
        { researchMessage.text = "Estudo individual requer a Biblioteca ou o Salão Mágico."; return; }
        bool changed = MagicResearchRules.TryLibraryStudy(GameSaveService.Current, building, hero, out string message);
        researchMessage.text = message;
        if (changed) SaveResearchProgress();
        RefreshResearch();
    }

    void SaveResearchProgress()
    {
        GameSaveService.Save();
        // Research changes resources/progress, not the roster. A roster notification
        // rebuilds the Nexus and reselects the building, which dismisses this overlay.
        // Other pages refresh on entry; keep these existing controls alive in place.
        ui.currency?.RefreshFromSave();
        UpdateTabs();
        RefreshNexusResourceLine();
    }

    void OpenAlchemyFromResearch()
    {
        if (MagicFacilityRules.AlchemyFacility(GameSaveService.Current) == null)
        { researchMessage.text = "Construa Alquimia ou forme o Salão Mágico."; return; }
        HideResearchUI();
        OpenPotionCrafting();
    }
}
