using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V068DomainChecks
{
    static int checks;
    static void Check(bool pass, string message) { checks++; if (!pass) throw new InvalidOperationException(message); }
    public static HeroInstance Hero(string id, HeroSquadDuty duty, HeroRace race = HeroRace.Human) => new HeroInstance
    {
        instanceId = id, displayName = id, squadDuty = duty, role = HeroRole.Duelist,
        race = race, starGrade = 1, level = 1, isAlive = true, visualSeed = id.Length * 129,
        origin = "origem " + id, heroClassName = "Novato", heroClassVersion = 1
    };
    public static GameSaveData RosterFixture()
    {
        var save = V054DomainChecks.NewFixture(681);
        save.Upgrade(); // Runtime initializes the five team presets before opening Heróis.
        save.heroes.Clear(); save.partyHeroIds.Clear(); save.activePartyIndex = 0;
        foreach (var preset in save.partyPresets) preset.heroIds.Clear();
        save.partyPresets[0].name = "Aurora"; save.partyPresets[1].name = "Horizonte";
        var a = Hero("Aline", HeroSquadDuty.Vanguard, HeroRace.Sylvan);
        var b = Hero("Bruno", HeroSquadDuty.Support);
        var c = Hero("Celia", HeroSquadDuty.Ranged, HeroRace.Fae);
        var d = Hero("Dario", HeroSquadDuty.Defender, HeroRace.Dwarf);
        var e = Hero("Eva", HeroSquadDuty.Controller, HeroRace.Demonkin);
        var f = Hero("Fabio", HeroSquadDuty.Scout, HeroRace.Beastkin);
        var g = Hero("Gabi", HeroSquadDuty.Striker, HeroRace.Draconid);
        var h = Hero("Hugo", HeroSquadDuty.Support, HeroRace.Revenant);
        save.heroes.AddRange(new[] { a, c, e, b, d, f, g, h });
        save.partyPresets[0].heroIds.AddRange(new[] { a.instanceId, b.instanceId });
        save.partyPresets[1].heroIds.AddRange(new[] { c.instanceId, d.instanceId });
        save.partyHeroIds = save.partyPresets[0].heroIds;
        return save;
    }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation flag required");
            var save = RosterFixture(); var rows = new List<HeroInstance>(); string before = JsonUtility.ToJson(save);
            Check(HeroRosterProjection.Duties.Length == Enum.GetValues(typeof(HeroSquadDuty)).Length, "Duty list incomplete");
            Check(HeroRosterProjection.Races.Length == Enum.GetValues(typeof(HeroRace)).Length, "Race list incomplete");
            for (int mode = 0; mode < 3; mode++)
            {
                HeroRosterProjection.Fill(rows, save.heroes, save, -1, -1, mode, "");
                Check(rows.Count == 8, "Lost heroes");
                Check(rows.Take(2).All(h => HeroRosterProjection.TeamIndex(save,h.instanceId)==0), "First team mixed");
                Check(rows.Skip(2).Take(2).All(h => HeroRosterProjection.TeamIndex(save,h.instanceId)==1), "Second team mixed");
                Check(rows.Skip(4).All(h => HeroRosterProjection.TeamIndex(save,h.instanceId)==-1), "Free heroes mixed");
                Check(HeroRosterProjection.SectionCount(rows,save,-1)==4, "Free count wrong");
                Check(HeroRosterProjection.StartsSection(rows,save,1,1), "Missing heading at page boundary");
                Check(!HeroRosterProjection.StartsSection(rows,save,1,0), "Duplicate section heading");
                Check(HeroRosterProjection.StartsSection(rows,save,2,0) && HeroRosterProjection.StartsSection(rows,save,4,0), "Group boundaries wrong");
            }
            for (int i = 0; i < HeroRosterProjection.Duties.Length; i++)
            {
                HeroRosterProjection.Fill(rows,save.heroes,save,i,-1,0,"");
                Check(rows.Count>0 && rows.All(h=>h.squadDuty==HeroRosterProjection.Duties[i]), "Duty filter uses class instead of assigned duty");
                Check(HeroRosterProjection.NextFilter(i,HeroRosterProjection.Duties.Length)==(i+1==HeroRosterProjection.Duties.Length?-1:i+1), "Duty cycle skips value");
            }
            for (int i = 0; i < HeroRosterProjection.Races.Length; i++)
            {
                HeroRosterProjection.Fill(rows,save.heroes,save,-1,i,0,"");
                Check(rows.Count==1 && rows[0].race==HeroRosterProjection.Races[i], "Race filter incorrect");
                Check(GameText.HasKey("roster68.race."+HeroRosterProjection.Races[i],"en"), "Missing race translation");
            }
            HeroRosterProjection.Fill(rows,save.heroes,save,(int)HeroSquadDuty.Support,(int)HeroRace.Human,0,"  BRUNO  ");
            Check(rows.Count==1 && rows[0].instanceId=="Bruno", "Combined search/filter broken");
            HeroRosterProjection.Fill(rows,save.heroes,save,-1,-1,0,"Novato"); Check(rows.Count==8, "Class search unavailable");
            HeroRosterProjection.Fill(rows,save.heroes,save,-1,-1,0,"nonexistent"); Check(rows.Count==0, "Empty filter not empty");
            Check(JsonUtility.ToJson(save)==before, "Projection mutated save/order/RNG");
            Check(HeroRosterProjection.TeamIndex(save,"deleted")==-1, "Unknown hero assigned");
            save.activePartyIndex=1; HeroRosterProjection.Fill(rows,save.heroes,save,-1,-1,0,"");
            Check(HeroRosterProjection.TeamIndex(save,rows[0].instanceId)==0, "Active team changed section order");
            Portraits(save);
            foreach (var entry in GameText.ReadDocument("pt-BR").entries.Where(e=>e.key.StartsWith("roster68.")))
                Check(GameText.HasKey(entry.key,"en"), "Missing EN "+entry.key);
            string serialized=JsonUtility.ToJson(save); var restored=JsonUtility.FromJson<GameSaveData>(serialized);
            // Unity inline null shells need not round-trip byte-identically;
            // compare progress, then exercise the authoritative disk/Upgrade path below.
            Check(restored.heroes.Select(h=>h.instanceId).SequenceEqual(save.heroes.Select(h=>h.instanceId)) &&
                restored.partyPresets.SelectMany(p=>p.heroIds).SequenceEqual(save.partyPresets.SelectMany(p=>p.heroIds)) &&
                restored.gold==save.gold && restored.gems==save.gems && restored.randomState==save.randomState &&
                restored.equipmentInventory.Select(e=>e.instanceId).SequenceEqual(save.equipmentInventory.Select(e=>e.instanceId)),
                "Save 46 round-trip lost roster/loadout/progress");
            Check(restored.saveVersion==46 && GameSaveData.LatestVersion==46, "Unnecessary schema change");
            using (GameSaveService.OpenIsolatedValidationStore())
            {
                // Previous release also used schema 46. Exercise the real disk
                // load/Upgrade path, not just a DTO serialization round-trip.
                new GameSaveDiskStore(Path.GetDirectoryName(GameSaveService.SavePath)).Write(restored, false);
                GameSaveService.Reload(); var loaded = GameSaveService.Current;
                Check(loaded.gold==restored.gold && loaded.gems==restored.gems && loaded.randomState==restored.randomState, "Disk migration changed resources/RNG");
                Check(loaded.heroes.Count==restored.heroes.Count && loaded.equipmentInventory.Count==restored.equipmentInventory.Count, "Disk migration lost inventory");
                Check(loaded.partyPresets.SelectMany(p=>p.heroIds).SequenceEqual(restored.partyPresets.SelectMany(p=>p.heroIds)), "Disk migration lost team associations");
                Check(loaded.heroes[0].cardPortraitFileName==restored.heroes[0].cardPortraitFileName, "Migration erased photo before recapture");
            }
            Directory.CreateDirectory("Docs/0.68.0"); File.WriteAllText("Docs/0.68.0/domain-result.txt","PASS "+checks);
            Debug.Log("V068_DOMAIN_PASS "+checks); EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }
    static void Portraits(GameSaveData save)
    {
        var hero = save.heroes[0]; hero.cardPortraitStar=hero.starGrade; hero.cardPortraitFileName="Aline_star1.png";
        Check(!HeroPortraitRevision.IsCurrent(hero,true), "Pre-P23 portrait accepted");
        Check(!HeroPortraitRevision.FileName(hero,true).Equals(hero.cardPortraitFileName), "Old file overwritten");
        hero.cardPortraitFileName=HeroPortraitRevision.FileName(hero,true);
        Check(HeroPortraitRevision.IsCurrent(hero,true), "New revision rejected");
        Check(!HeroPortraitRevision.IsCurrent(hero,false), "Wrong backend accepted");
        string file=HeroPortraitRevision.FileName(hero,true); hero.weapon=HeroWeapon.Bow;
        Check(HeroPortraitRevision.FileName(hero,true)==file, "Gear changed fixed photo cache key");
        int star=hero.starGrade; hero.starGrade++;
        Check(!HeroPortraitRevision.IsCurrent(hero,true)&&HeroPortraitRevision.FileName(hero,true)!=file, "Advancement kept old card");
        hero.starGrade=star;
        save.equipmentInventory.Add(new EquipmentInstance{instanceId="old-photo-sword",kind=EquipmentKind.Weapon,weapon=HeroWeapon.Sword});
        hero.cardPortraitMainHandId="old-photo-sword"; hero.equippedMainHandId="new-live-bow";
        string before=JsonUtility.ToJson(save); var capture=HeroPortraitRevision.CaptureAppearance(hero,save);
        Check(capture!=hero && capture.weapon==HeroWeapon.Sword && hero.weapon==HeroWeapon.Bow, "Recapture lost fixed loadout / mutated live hero");
        Check(capture.equippedMainHandId==hero.cardPortraitMainHandId, "Snapshot weapon ID not restored");
        Check(JsonUtility.ToJson(save)==before, "Recapture projection touched campaign");
        hero.cardPortraitMainHandId="missing-photo-item"; capture=HeroPortraitRevision.CaptureAppearance(hero,save);
        Check(capture.weapon==HeroWeapon.None && hero.weapon==HeroWeapon.Bow, "Unavailable old item substituted current gear");
        hero.starGrade++; Check(ReferenceEquals(HeroPortraitRevision.CaptureAppearance(hero,save),hero), "New star did not photograph current gear");
    }
}
