using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class HeroDetailsView
{
    string skillSearch = "", skillCategory = "";
    int skillPage;
    RectTransform skillRows;
    Text skillCount;
    RectTransform Block(Transform parent, string id, string title)
    {
        var block = ui.Stack(id, parent, false, 16); ui.Plate(block, new Color(.034f, .047f, .070f));
        var fit = RosterUiElements.Size(block); fit.minHeight = -1; fit.preferredHeight = -1;
        if (!string.IsNullOrEmpty(title)) Line(block, "Heading", title, true).color = ui.Accent;
        return block;
    }
    Text Line(Transform parent, string id, string text, bool heading = false)
    { var label = ui.Text(id, parent, text, heading ? ui.FontSize + 3 : ui.FontSize, heading); RosterUiElements.Size(label.transform).preferredHeight = -1; return label; }
    void Value(Transform parent, string id, object value) => Line(parent, id, T(id == "level" ? "levelLabel" : id) + "  ·  " + (value ?? T("notRecorded")));
    void Populate(HeroDetailsSection section, RectTransform content)
    {
        switch (section)
        {
            case HeroDetailsSection.Overview: Overview(content); break;
            case HeroDetailsSection.Attributes: Attributes(content); break;
            case HeroDetailsSection.Equipment: Equipment(content); break;
            case HeroDetailsSection.Skills: Skills(content); break;
            case HeroDetailsSection.Profile: Profile(content); break;
            case HeroDetailsSection.Condition: Condition(content); break;
            case HeroDetailsSection.Records: Records(content); break;
        }
    }
    void Overview(Transform parent)
    {
        PopulateOverview(parent);
    }
    void OverviewDemand(Transform parent)
    {
        var h = projection.Hero;
        if (h.deploymentRefusalActive)
        {
            var warning = Block(parent, "DemandOverview", T("pendingDemand"));
            Line(warning, "Demand", projection.Demand(GameSaveService.Current)).color = new Color(1, .76f, .5f);
            ui.Button("GoToCondition", warning, T("section.Condition"), () => SelectSection(HeroDetailsSection.Condition));
        }
    }
    void AttributeTiles(Transform parent)
    {
        var row = ui.Stack("AttributeValues", parent, true); RosterUiElements.Size(row, -1);
        for (int i = 0; i < 4; i++)
        {
            var tile = ui.Stack("Attribute" + i, row, false, 5); RosterUiElements.Size(tile, -1, 0, 1);
            var label = Line(tile, "Name", T("shortStat." + i)); label.alignment = TextAnchor.MiddleCenter;
            var number = Line(tile, "StatValue", projection.Attributes[i].ToString(), true); number.alignment = TextAnchor.MiddleCenter;
        }
    }
    void Attributes(Transform parent)
    {
        Line(parent, "AttributeContext", T("attributeContext"));
        for (int i = 0; i < 4; i++)
        {
            var block = Block(parent, "AttributeRecord" + i, T("stat." + i));
            Line(block, "Value", T("effective", GameText.Arg("value", projection.Attributes[i])), true);
            if (projection.Attributes[i] != projection.Unpenalized[i]) Line(block, "Reference", T("unpenalized", GameText.Arg("value", projection.Unpenalized[i])));
            Line(block, "Explanation", T("statHelp." + i));
        }
        var progress = Block(parent, "Progression", T("development"));
        Value(progress, "level", projection.Hero.level); Value(progress, "experience", projection.Hero.experience + " / " + CampaignRules.ExperienceRequired(projection.Hero));
        Value(progress, "levelCap", NexusRules.LevelCap(projection.Hero));
        Value(progress, "potential", projection.Potential); Value(progress, "growth", projection.Growth);
    }
    void Equipment(Transform parent)
    {
        var save = GameSaveService.Current; var h = projection.Hero;
        Line(parent, "EquipmentPermission", projection.ReadOnly ? T("readOnly") :
            GameText.Get(save.activeMission != null ? "items70.missionLocked" : EquipmentChangePreview.CanEdit(save, source.instanceId) ? "items70.compareHint" : "items70.teamRequired"));
        foreach (var slot in new[] { EquipmentSlot.MainHand, EquipmentSlot.OffHand, EquipmentSlot.StoredSecondary, EquipmentSlot.Armor })
        {
            var item = EquipmentGachaRules.Find(save, TeamPreparationProjection.EquipmentId(h, slot));
            var block = Block(parent, "Slot" + slot, TeamPreparationView.T("slot." + slot));
            var row = ui.Stack("SlotIdentity", block, true); RosterUiElements.Size(row, 105);
            var icon = RosterUiElements.Rect("EquipmentIcon", row); RosterUiElements.Size(icon, -1, 92);
            if (item != null)
            {
                var graphic = icon.gameObject.AddComponent<ItemIconGraphic>(); graphic.raycastTarget = false;
                graphic.Configure(new ItemCollectionRow { kind = item.kind == EquipmentKind.Weapon ? ItemCollectionKind.Weapon : ItemCollectionKind.Armor,
                    family = (int)EquipmentTaxonomyRules.Family(item.weapon), armorFamily = (int)EquipmentTaxonomyRules.Family(item.armor), source = item }, EquipmentAppearanceView.RankColor(item.rank));
            }
            var name = Line(row, "ItemName", item == null ? T("emptySlot") : item.displayName + "\n" + item.RankLabel, true); RosterUiElements.Size(name.transform, -1, 0, 1);
            if (item != null)
            {
                var copy = JsonUtility.FromJson<EquipmentInstance>(JsonUtility.ToJson(item));
                Line(block, "Condition", GameText.LocalizeLiteral(EquipmentGachaRules.PhysicalConditionText(copy)));
                if (!string.IsNullOrEmpty(item.personalHeroId)) Line(block, "PersonalBond", T("personalBond"));
                ui.Button("DetailsEquipment" + slot, block, T("details"), () => OpenEquipmentRecord(item));
            }
            var selectedSlot = slot;
            var change = ui.Button(slot == EquipmentSlot.MainHand ? "SheetWeapon" : slot == EquipmentSlot.Armor ? "SheetArmor" : "Sheet" + slot,
                block, T("compareChange"), () => { if (!projection.ReadOnly) FindObjectOfType<GachaUI>()?.NavigationUI?.OpenHeroEquipmentDetails(source, selectedSlot); });
            change.interactable = !projection.ReadOnly && EquipmentChangePreview.CanEdit(save, source.instanceId);
        }
        var cargo = Block(parent, "CargoLoadout", T("cargo"));
        Line(cargo, "Cargo", GameText.LocalizeLiteral(CargoItemRules.CargoDescription(save, h)));
        // Loadout helper normalizes the detached hero only.
        Line(cargo, "Consumables", GameText.LocalizeLiteral(CargoItemRules.DescribeLoadout(save, h)));
        if (!projection.ReadOnly) ui.Button("DetailsPrepareCargo", cargo, T("prepare"), () => OpenExistingPage(NexusPage.Preparation));
        if (!string.IsNullOrEmpty(h.ownedMountType))
        { Value(cargo, "mount", h.ownedMountType); Value(cargo, "ridingExperience", Math.Max(0, h.ridingExperience)); }
    }
    void Skills(Transform parent)
    {
        var tools = ui.Stack("SkillTools", parent, true); ui.RowSize(tools);
        var search = ui.Input("DetailsSkillSearch", tools, T("searchSkills"), value => { skillSearch = value; skillPage = 0; FillSkills(); }); search.SetTextWithoutNotify(skillSearch);
        ui.Button("DetailsSkillCategories", tools, T("categories"), OpenSkillCategories, 180);
        skillCount = Line(parent, "SkillCount", "");
        skillRows = ui.Stack("SkillRows", parent);
        var paging = ui.Stack("SkillPaging", parent, true); ui.RowSize(paging);
        ui.Button("PreviousSkills", paging, T("previous"), () => { skillPage = Math.Max(0, skillPage - 1); FillSkills(); });
        ui.Button("NextSkills", paging, T("next"), () => { skillPage++; FillSkills(); });
        FillSkills();
    }
    void FillSkills()
    {
        if (skillRows == null || projection == null) return;
        Clear(skillRows); var rows = projection.Skills(skillSearch, skillCategory); skillPage = Mathf.Clamp(skillPage, 0, Mathf.Max(0, (rows.Count - 1) / 24));
        skillCount.text = T("skillResults", GameText.Arg("count", rows.Count), GameText.Arg("page", skillPage + 1)) +
            (string.IsNullOrEmpty(skillCategory) ? "" : "  ·  " + GameText.LocalizeLiteral(skillCategory));
        if (rows.Count == 0) Line(skillRows, "NoSkills", T("noSkills"));
        for (int i = skillPage * 24; i < Math.Min(rows.Count, skillPage * 24 + 24); i++)
        {
            var skill = rows[i]; var block = Block(skillRows, "Skill" + i, skill.displayName + "  ·  " + T("level", GameText.Arg("value", skill.level)));
            Line(block, "Kind", GameText.LocalizeLiteral(skill.category) + "  ·  " + T(skill.activeCombat ? "active" : "passive"));
            string description = SkillDescription(skill);
            int sentence = description.IndexOf(". ", StringComparison.Ordinal), newline = description.IndexOf('\n');
            int end = sentence < 0 ? newline : newline < 0 ? sentence + 1 : Math.Min(sentence + 1, newline);
            Line(block, "Effect", preferences.compactSkills && end > 0 ? description.Substring(0, end) : description);
            ui.Button("InspectSkill" + i, block, T("skillDetails"), () => OpenSkill(skill));
        }
        if (pages.TryGetValue(HeroDetailsSection.Skills, out var page)) Reflow(page.content);
    }
    static string SkillDescription(HeroSkillInstance skill) => skill.composition != null && skill.composition.version > 0 ?
        ComposedSkillRules.Describe(skill, false) : string.IsNullOrWhiteSpace(skill.description) ? T("notRecorded") : GameText.LocalizeLiteral(skill.description);
    void Profile(Transform parent)
    {
        var h = projection.Hero; var profile = Block(parent, "Profile", T("section.Profile"));
        Value(profile, "origin", h.origin); Value(profile, "profession", h.profession);
        Value(profile, "vocation", GameText.LocalizeLiteral(owner.DetailsRole(h.role)));
        Value(profile, "temperament", GameText.LocalizeLiteral(owner.DetailsTemperament(h.temperament)));
        Value(profile, "growth", projection.Growth); Value(profile, "potential", projection.Potential);
        if (preferences.showSecondary)
        {
            Value(profile, "drive", GameText.LocalizeLiteral(HeroIdentityRules.DriveName(h.drive)));
            Value(profile, "tactic", GameText.LocalizeLiteral(HeroIdentityRules.TacticName(h.tactic)));
            Value(profile, "courage", h.courage); Value(profile, "teamwork", h.teamwork);
            Value(profile, "discipline", HeroIdentityRules.DisciplineScore(h));
            Value(profile, "leadership", HeroIdentityRules.LeadershipScore(h));
            Value(profile, "talents", GameText.LocalizeLiteral(HeroIdentityRules.TalentLabel(h)));
            if (!string.IsNullOrEmpty(h.appearance)) Value(profile, "appearance", GameText.LocalizeLiteral(ModularHeroAppearance.Describe(h,true)));
            if (h.magicAffinity != MagicAffinity.None)
            {
                Value(profile, "magicAffinity", GameText.LocalizeLiteral(HeroSkillRules.MagicName(h.magicAffinity)));
                if (h.secondaryMagicAffinity != MagicAffinity.None) Value(profile, "secondaryMagicAffinity", GameText.LocalizeLiteral(HeroSkillRules.MagicName(h.secondaryMagicAffinity)));
            }
            if (!string.IsNullOrEmpty(h.relationshipCircleId)) Value(profile, "circle", h.relationshipCircleName);
            if (NexusResearchRules.HeroSelfAwarenessUnlocked(GameSaveService.Current, h))
                Line(profile, "SelfAwareness", GameText.LocalizeLiteral(NexusResearchRules.HeroRecommendation(GameSaveService.Current, h)));
        }
        foreach (var pair in new[] { new[] { "background", h.background }, new[] { "goal", h.personalGoal }, new[] { "habit", h.quirk }, new[] { "fear", h.fear }, new[] { "motivation", h.motivation } })
            if (!string.IsNullOrWhiteSpace(pair[1])) Value(profile, pair[0], ComposedIdentityRules.Prose(h, pair[0]));
        var aptitudes = Block(parent, "CivilAptitudes", T("aptitudes")); bool known = false;
        if (h.aptitudes != null) foreach (var aptitude in h.aptitudes)
            if (aptitude != null && aptitude.isRevealed) { Line(aptitudes, "Aptitude" + aptitude.type, GameText.LocalizeLiteral(aptitude.displayName) + "  ·  " + T("level", GameText.Arg("value", aptitude.level))); known = true; }
        if (!known) Line(aptitudes, "Empty", T("noneKnown"));
        var traits = Block(parent, "Traits", T("traits")); known = false;
        if (h.traits != null) foreach (var trait in h.traits)
            if (trait != null && trait.isRevealed) { Line(traits, "Trait", trait.displayName + "\n" + GameText.LocalizeLiteral(trait.description)); known = true; }
        if (!known) Line(traits, "Empty", T("noneKnown"));
        if (!preferences.showSecondary) return;
        var weapons = Block(parent, "WeaponAffinities", T("weaponPractice")); known = false;
        if (h.weaponAffinities != null) foreach (var affinity in h.weaponAffinities)
            if (affinity != null && affinity.isRevealed) { Line(weapons, "Affinity", CampaignRules.WeaponName(affinity.weapon) + "  ·  " + T("affinityValue", GameText.Arg("value", affinity.affinity))); known = true; }
        if (!known) Line(weapons, "Empty", T("noneKnown"));
        if (h.weaponPractice != null) foreach (var practice in h.weaponPractice)
            if (practice != null && h.weaponAffinities?.Exists(a => a != null && a.isRevealed && a.weapon == practice.weapon) == true)
                Line(weapons, "Practice", CampaignRules.WeaponName(practice.weapon) + "  ·  " + T("practiceValue", GameText.Arg("value", practice.practice)));
    }
    void Condition(Transform parent)
    {
        var h = projection.Hero; var condition = Block(parent, "PhysicalCondition", T("physical"));
        Value(condition, "health", h.currentHealth + " / " + h.maxHealth); Value(condition, "fatigue", h.fatigue);
        if (h.injuryDays > 0) Value(condition, "injury", GameText.LocalizeLiteral(NexusRules.InjuryName(h.injuryType)) + "  ·  " + T("days", GameText.Arg("value", h.injuryDays)));
        var mental = Block(parent, "MentalCondition", T("mental"));
        Value(mental, "mentalState", MentalStateLabel(h.mentalState));
        Value(mental, "stress", h.stress); Value(mental, "trauma", h.trauma); Value(mental, "morale", h.morale); Value(mental, "trust", h.trust);
        if (h.mentalPenaltyPercent > 0) Value(mental, "mentalPenalty", "−" + h.mentalPenaltyPercent + "%");
        if (!string.IsNullOrEmpty(h.mourningMessage)) Line(mental, "Mourning", GameText.LocalizeLiteral(h.mourningMessage));
        if (h.killingAversionVersion > 0)
            Line(mental, "Ethics", GameText.Get("mental.ethics", GameText.Arg("targets", GameText.Get("mental.targets." +
                ((h.killingAversion & KillingAversion.All) != 0 ? "all" : h.killingAversion == KillingAversion.None ? "none" :
                (h.killingAversion & (KillingAversion.Humans | KillingAversion.Animals)) == (KillingAversion.Humans | KillingAversion.Animals) ? "humansAnimals" :
                (h.killingAversion & KillingAversion.Humans) != 0 ? "humans" : "animals"))), GameText.Arg("tolerance", h.crisisTolerance)));
        if (h.mentalScars != null) foreach (var scar in h.mentalScars) Line(mental, "Scar", GameText.LocalizeLiteral(scar));
        var autonomy = Block(parent, "Autonomy", T("autonomy"));
        Value(autonomy, "leaderTrust", h.leaderTrust + " / 100"); Value(autonomy, "masterApproval", h.masterApproval + " / 100");
        Value(autonomy, "summonAcceptance", h.summoningAcceptance + " / 100");
        if (!string.IsNullOrEmpty(h.lastMasterDecision)) Value(autonomy, "lastDecision", GameText.LocalizeLiteral(h.lastMasterDecision));
        if (h.deploymentRefusalActive) Line(autonomy, "Demand", projection.Demand(GameSaveService.Current));
        if (h.wantsToLeaveParty) Value(autonomy, "leaveRequest", h.leaveRequestReason);
        var relations = Block(parent, "Relations", T("relations")); bool any = false;
        if (h.bonds != null) foreach (var bond in h.bonds)
        {
            if (bond == null) continue; any = true;
            var other = GameSaveService.Current.heroes?.Find(value => value != null && value.instanceId == bond.targetHeroId);
            Line(relations, "Relation", T("bond", GameText.Arg("name", other?.displayName ?? T("unknownPerson")), GameText.Arg("affinity", bond.affinity), GameText.Arg("rivalry", bond.rivalry), GameText.Arg("missions", bond.sharedMissions)));
        }
        if (!any) Line(relations, "Empty", T("noRelations"));
        if (!projection.ReadOnly) ui.Button("DetailsManageCondition", parent, T("prepare"), () => OpenExistingPage(NexusPage.Preparation));
    }
    void Records(Transform parent)
    {
        var h = projection.Hero;
        Line(parent, "RecordsScope", T("recordsScope"));
        if (!h.isAlive) { var memorial = Block(parent, "Memorial", T("memorial")); Line(memorial, "Epitaph", h.deathEpitaph); Line(memorial, "Cause", h.deathReason); }
        var missions = Block(parent, "MissionHistory", T("missions")); Value(missions, "completed", h.missionsCompleted); Value(missions, "defeated", h.enemiesDefeated);
        if (h.missionHistory == null || h.missionHistory.Count == 0) Line(missions, "Empty", T("notRecorded"));
        else foreach (var record in h.missionHistory)
            if (record != null) Line(missions, "Mission", T("missionRecord", GameText.Arg("floor", record.floor), GameText.Arg("type", GameText.LocalizeLiteral(record.missionType)), GameText.Arg("outcome", GameText.LocalizeLiteral(record.outcome))) + (string.IsNullOrEmpty(record.note) ? "" : "\n" + GameText.LocalizeLiteral(record.note)));
        var feats = Block(parent, "HeroFeatsPanel", GameText.Get("feats.heading"));
        Line(feats, "Summary", GameText.Get("feats.summary", GameText.Arg("count", FeatRules.ActiveTitleCount(GameSaveService.Current, h))));
        foreach (var definition in FeatRules.All)
        {
            var progress = FeatRules.Progress(GameSaveService.Current, h, definition);
            var entry = Block(feats, "Feat_" + definition.id, GameText.LocalizeLiteral(definition.name));
            Value(entry, "progress", Math.Min(progress?.count ?? 0, definition.target) + " / " + definition.target);
            Line(entry, "Status", GameText.Get(progress?.unlocked == true ? "feats.active" : "feats.locked"));
            string category = definition.category == "Draconid" ? GameText.Get("feats.category.draconid") : Enum.TryParse(definition.category, out WorldEnemyArchetype archetype) ? WorldGenerationRules.EnemyFamilyName(archetype) : definition.category;
            Line(entry, "Effect", GameText.Get("feats.effect." + (definition.condition == "mounted" ? "mountedSpeed" : definition.effect), GameText.Arg("value", FeatRules.PermanentValue(definition)), GameText.Arg("category", category)));
        }
        if (preferences.showSecondary && h.healedInjuryHistory != null && h.healedInjuryHistory.Count > 0)
        { var history = Block(parent, "HealedInjuryHistory", T("injuryHistory")); foreach (var record in h.healedInjuryHistory) Line(history, "InjuryRecord", GameText.LocalizeLiteral(record)); }
        if (preferences.showSecondary && h.masterDecisionHistory != null && h.masterDecisionHistory.Count > 0)
        { var history = Block(parent, "MasterDecisionHistory", T("decisions")); foreach (var record in h.masterDecisionHistory) Line(history, "DecisionRecord", GameText.LocalizeLiteral(record)); }
    }
}
