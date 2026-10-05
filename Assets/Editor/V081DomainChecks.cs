using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V081DomainChecks
{
    static int checks;
    static void Check(bool value, string why) { checks++; if (!value) throw new InvalidOperationException(why); }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
            checks = 0; V046ContentValidation.ValidateAll(); Collection(); Production(); Rewards(); Migration(); Texts();
            Directory.CreateDirectory("Docs/0.81.0");
            File.WriteAllText("Docs/0.81.0/domain-result.txt", "PASS " + checks + "\nUncapped gold, retained materials, rewards, migration and localization.\n");
            Debug.Log("V081_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static void Collection()
    {
        foreach (int balance in new[] {0, 499, 500, 1210, 3500, 500000, 2000000000})
        foreach (NexusBuildingType type in new[] {NexusBuildingType.Storage, NexusBuildingType.Forge, NexusBuildingType.EquipmentWorkshop})
        {
            var s = new GameSaveData { gold = balance, randomState = 8181 }; s.nexusBuildings.Clear();
            var b = new NexusBuildingState {instanceId = "deposit", type = type, level = 2, storedGold = 4500.75f, storedMaterials = 19};
            s.nexusBuildings.Add(b); s.nexusMaterials = NexusEconomyRules.MaterialsCapacity(s);
            Check(NexusEconomyRules.TryCollect(s, b.instanceId, out string message), "Gold blocked by full materials");
            Check(s.gold == balance + 4500 && b.storedGold == .75f, "Gold lost above former cap / fractional deposit");
            Check(b.storedMaterials == 19 && s.nexusMaterials == NexusEconomyRules.MaterialsCapacity(s), "Material cap changed");
            Check(message.Contains(GameText.Get("economy81.materialWaiting")) && !message.Contains("ouro cheio"), "Misleading waiting notice");
            Check(s.randomState == 8181, "Collection consumes campaign RNG");
            Check(!NexusEconomyRules.TryCollect(s, b.instanceId, out message) && message == GameText.Get("economy81.materialStorageFull"), "Material-only full message");
        }
        var huge = new GameSaveData {gold = int.MaxValue - 10}; huge.nexusBuildings.Clear();
        var deposit = new NexusBuildingState {instanceId = "large", type = NexusBuildingType.Forge, storedGold = 20}; huge.nexusBuildings.Add(deposit);
        string before = JsonUtility.ToJson(huge);
        Check(!NexusEconomyRules.TryCollect(huge, "large", out _) && JsonUtility.ToJson(huge) == before, "Int32 overflow consumed gold");
        huge.gold -= 20; Check(NexusEconomyRules.TryCollect(huge, "large", out _) && huge.gold == int.MaxValue - 10, "Numeric-boundary recovery failed");
        Check(!NexusEconomyRules.CanReceiveGold(huge, -1), "Negative grant accepted");
        var clock = new V076DomainChecks.Clock(); var s2 = V076DomainChecks.Fixture(clock);
        s2.gold = 100000; s2.nexusMaterials = NexusEconomyRules.MaterialsCapacity(s2);
        ReturnRules.Grant(s2, new ReturnReward {gold = 7654}); Check(s2.gold == 107654, "Gold-only reward blocked by material stock");
    }
    static void Production()
    {
        // Isolated future-content probe, not a new shipped gold producer.
        var field=typeof(NexusBuildingCatalog).GetField("definitions",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
        var definitions=(NexusBuildingDefinition[])field.GetValue(null);int index=Array.FindIndex(definitions,d=>d.type==NexusBuildingType.Custom);
        var previous=definitions[index];
        try
        {
            definitions[index]=new NexusBuildingDefinition(new BuildingCatalogRecord {id=previous.id,legacyType=(int)NexusBuildingType.Custom,goldPerHour=10,maxLevel=10});
            long start=new DateTime(2026,10,5,0,0,0,DateTimeKind.Utc).Ticks;
            var s=new GameSaveData {gold=500000};s.nexusBuildings.Clear();
            var b=new NexusBuildingState {instanceId="production",contentId=previous.id,type=NexusBuildingType.Custom,level=2,storedGold=5000,lastProductionUtcTicks=start};s.nexusBuildings.Add(b);
            Check(NexusEconomyRules.Accrue(s,start+TimeSpan.TicksPerHour*3) && b.storedGold==5060,"Gold accrual still uses a local storage cap");
            Check(NexusEconomyRules.TryCollect(s,b.instanceId,out _) && s.gold==505060,"Produced gold lost above old global cap");
        }
        finally {definitions[index]=previous;}
    }
    static void Rewards()
    {
        foreach (int balance in new[] {500, 2000, 500000})
        {
            var c = new V076DomainChecks.Clock(); var s = V076DomainChecks.Fixture(c); s.gold = balance;
            int rng = s.randomState;
            var reward = ReturnRules.Data.login[0];
            Check(ReturnRules.ClaimLogin(s, c) && s.gold == balance + reward.gold, "Login blocked by former gold cap");
            Check(!ReturnRules.ClaimLogin(s,c), "Login paid twice");
            foreach (bool weekly in new[] {false, true})
            foreach (var p in weekly ? s.returnLoop.weekly : s.returnLoop.daily)
            {
                s.nexusMaterials = 0; var task = ReturnRules.Task(p.id, weekly); p.count = task.target; int gold = s.gold;
                Check(ReturnRules.ClaimTask(s,p.id,weekly,c) && s.gold == gold + task.reward.gold, "Task gold capped");
                Check(!ReturnRules.ClaimTask(s,p.id,weekly,c), "Task double payment");
            }
            foreach (var e in ReturnRules.Data.events)
            {
                s.nexusMaterials = 0; s.returnLoop.events.Add(new ReturnProgress {id=e.id,count=e.target}); int gold = s.gold;
                Check(ReturnRules.ClaimEvent(s,e.id) && s.gold == gold+e.reward.gold, "Arc gold capped");
            }
            foreach (var m in ReturnRules.Data.codex)
            {
                s.nexusMaterials = 0;
                for(int i=0;i<m.target;i++) s.collectionJournal.Add(new CollectionEntry {id=m.category+":"+i,category=m.category,name="test"});
                int gold=s.gold; Check(ReturnCodex.Claim(s,m.id) && s.gold==gold+m.reward.gold, "Codex gold capped");
            }
            Check(s.randomState == rng, "Claim RNG changed");
        }
    }
    static void Migration()
    {
        var previous = V079DomainChecks.Fixture(); previous.gold = 1000000;
        previous.nexusBuildings[0].storedGold = 4500.5f;
        using (GameSaveService.OpenIsolatedValidationStore())
        {
            new GameSaveDiskStore(Path.GetDirectoryName(GameSaveService.SavePath)).Write(previous, false);
            GameSaveService.Reload(); var s = GameSaveService.Current;
            Check(s.saveVersion == 46 && GameSaveData.LatestVersion == 46 && s.gold == previous.gold && s.gems == previous.gems, "Schema or balance reset");
            Check(s.nexusBuildings[0].storedGold == previous.nexusBuildings[0].storedGold, "Legacy deposit lost");
            Check(s.randomState == previous.randomState && s.equipmentRandomState == previous.equipmentRandomState, "Migration RNG changed");
            Check(s.heroes.Select(h=>h.instanceId).SequenceEqual(previous.heroes.Select(h=>h.instanceId)), "Hero loss");
            Check(s.equipmentInventory.Select(i=>i.instanceId).SequenceEqual(previous.equipmentInventory.Select(i=>i.instanceId)), "Item loss");
            Check(s.partyPresets.SelectMany(p=>p.heroIds).SequenceEqual(previous.partyPresets.SelectMany(p=>p.heroIds)), "Team loss");
            Check(s.highestTowerFloor == previous.highestTowerFloor &&
                s.missionReplays.Select(r=>JsonUtility.ToJson(r)).SequenceEqual(previous.missionReplays.Select(r=>JsonUtility.ToJson(r))) &&
                s.towerFloorRecords.Select(r=>JsonUtility.ToJson(r)).SequenceEqual(previous.towerFloorRecords.Select(r=>JsonUtility.ToJson(r))), "Tower/replay loss");
        }
    }
    static void Texts()
    {
        foreach (string locale in new[] {"pt-BR","en"})
        {
            GameText.SetLocale(locale,false);
            Check(!GameText.Get("currency.summary",GameText.Arg("gems",5),GameText.Arg("gold",500000)).Contains("/"), "Currency denominator remains");
            foreach(var type in new[]{NexusBuildingType.Storage,NexusBuildingType.Forge,NexusBuildingType.EquipmentWorkshop})
                Check(!NexusBuildingCatalog.Get(type).BenefitAt(10).Contains("ouro") && !NexusBuildingCatalog.Get(type).BenefitAt(10).Contains("gold"), "Obsolete gold upgrade benefit");
            foreach(string key in new[]{"economy81.goldRepresentationLimit","economy81.materialStorageFull","economy81.materialWaiting"})
                Check(GameText.HasKey(key,locale),"Missing localization " + key);
        }
        GameText.SetLocale("pt-BR",false);
    }
}
