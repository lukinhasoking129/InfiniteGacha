using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V092DomainChecks
{
    static int checks;
    static string OutputFolder="Docs/0.92.0";
    public static void RunPolishBatch(){OutputFolder="Docs/0.92.1";RunBatch();}
    static void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException(why);}
    public static GameSaveData Fixture(int count=50)
    {
        var save=V091DomainChecks.Fixture(20);save.equipmentInventory.Clear();save.rankedMaterials.Clear();save.cargoItems.Clear();save.potions.Clear();
        save.activeMission=null;save.gold=10000;save.nexusMaterials=1000;save.tutorialCompleted=true;save.heroMemorials=new List<HeroMemorialRecord>();
        var weapons=(HeroWeapon[])Enum.GetValues(typeof(HeroWeapon));var armors=(HeroArmor[])Enum.GetValues(typeof(HeroArmor));
        for(int i=0;i<count;i++)save.equipmentInventory.Add(new EquipmentInstance{instanceId="items92_"+i,
            displayName=i==0?"Lâmina Áurea":i==1?"Adaga da Brisa":"Equipamento "+i.ToString("D3"),kind=i%4==0?EquipmentKind.Armor:EquipmentKind.Weapon,
            weapon=weapons[1+i%(weapons.Length-1)],armor=armors[1+i%(armors.Length-1)],rankVersion=1,rank=(EquipmentRank)(i%8),rankModifier=(EquipmentRankModifier)(i%3-1),
            conditionVersion=1,durability=80+i%20,maxDurability=100,sharpness=90,strengthBonus=i%4,enhancementLevel=i%5});
        if(count>1){save.heroes[0].equippedMainHandId=save.equipmentInventory[1].instanceId;save.equipmentInventory[1].weapon=HeroWeapon.Dagger;}
        foreach(RankedMaterialKind kind in Enum.GetValues(typeof(RankedMaterialKind)))
            save.rankedMaterials.Add(new RankedMaterialInstance{instanceId="material92_"+kind,kind=kind,rank=RankedMaterialRules.FixedRank(kind),quantity=8,origin="Recorded fixture"});
        save.potions.Add(new PotionInstance{instanceId="potion92",displayName="Poção de Cura",type=PotionType.Healing,rank=EquipmentRank.D,quantity=5});
        save.cargoItems.Add(new CargoItemInstance{instanceId="cargo92",displayName="Bolsa de cintura",rank=EquipmentRank.F,smallConsumableCapacity=3,mediumConsumableCapacity=1,generalItemCapacity=2,durability=100});
        save.heroes[0].carriedConsumableIds=new List<string>{"potion92"};
        save.heroMemorials.Add(new HeroMemorialRecord{id="memorial92",heroId="dead92",name="Falecido",equipmentState=MemorialEquipmentState.AwaitingCollection,
            equipment=new List<EquipmentInstance>{new EquipmentInstance{instanceId="retained92",displayName="Lâmina retida",rank=EquipmentRank.D,weapon=HeroWeapon.ShortSword}}});
        return save;
    }
    public static void RunBatch()
    {
        try
        {
            checks=0;var save=Fixture();string before=JsonUtility.ToJson(save);var all=ItemInventoryProjection.Equipment(save);
            var p=new ItemCollectionPreferences();var q=new ItemCollectionQuery();q.Fill(all,p);
            Check(q.Results.Count==53,"Lost equipment/cargo/potion/escrow");
            Check(q.Results.Select(r=>r.id).Distinct().Count()==q.Results.Count,"Duplicate instances");
            Check(all.Single(r=>r.id=="equipment:retained92").retained&&!all.Single(r=>r.id=="equipment:retained92").Available,"Escrow available");
            Check(all.Single(r=>r.id=="equipment:items92_1").ownerId==save.heroes[0].instanceId&&all.Single(r=>r.id=="equipment:items92_1").slotLabel=="MainHand","Incorrect owner/slot");
            Check(all.Single(r=>r.kind==ItemCollectionKind.Consumable).availableQuantity==4,"Reserved potion counted as free");
            p.filter.search=" lamina aurea ";q.Fill(all,p);Check(q.Results.Count==1&&q.Results[0].id=="equipment:items92_0","Accent/case search");p.filter.Clear();
            foreach(WeaponFamily family in Enum.GetValues(typeof(WeaponFamily)))
            {if(family==WeaponFamily.None)continue;p.filter.family=(int)family;q.Fill(all,p);Check(q.Results.All(r=>r.kind==ItemCollectionKind.Weapon&&r.family==(int)family),"Weapon family "+family);}
            p.filter.Clear();foreach(ArmorFamily family in Enum.GetValues(typeof(ArmorFamily)))
            {if(family==ArmorFamily.None)continue;p.filter.armorFamily=(int)family;q.Fill(all,p);Check(q.Results.All(r=>r.kind==ItemCollectionKind.Armor&&r.armorFamily==(int)family),"Armor family "+family);}
            p.filter.Clear();p.filter.scope=ItemCollectionScope.Available;q.Fill(all,p);Check(q.Results.All(r=>!r.retained&&!r.equipped||r.kind==ItemCollectionKind.Consumable),"Invalid available filter");
            p.filter.Clear();p.grouping=ItemCollectionGrouping.None;p.order=ItemCollectionOrder.Rank;q.Fill(all,p);
            for(int i=1;i<q.Results.Count;i++)Check(q.Results[i-1].rank*4+q.Results[i-1].modifier<=q.Results[i].rank*4+q.Results[i].modifier,"Rank not official order");
            var stock=ItemInventoryProjection.Materials(save);Check(stock.Count>=23,"Incomplete material stocks");
            Check(stock.All(r=>r.quantity>0)&&stock.Single(r=>r.id=="material:Wood").rank==(int)EquipmentRank.F,"Wrong fixed material rank");
            Check(stock.Single(r=>r.id=="material:construction").rank==-1,"Invented construction rank");
            Check(stock.Single(r=>r.id=="material:AdventStone").uses==(int)MaterialUse.Future,"Future material consumed");
            foreach(MaterialStockType type in Enum.GetValues(typeof(MaterialStockType)))
            {p.filter.Clear();p.filter.type=(int)type;q.Fill(stock,p);Check(q.Results.All(r=>r.type==(int)type),"Material type "+type);}
            Check(JsonUtility.ToJson(save)==before,"Read-only projection/query mutated save/RNG");
            var shared=JsonUtility.FromJson<GameSaveData>(before);
            shared.heroes[5].carriedConsumableIds=new List<string>{"potion92","potion92"};
            var sharedPotion=ItemInventoryProjection.Equipment(shared).Single(r=>r.kind==ItemCollectionKind.Consumable);
            Check(sharedPotion.quantity==5&&sharedPotion.availableQuantity==2&&sharedPotion.carriers.Length==2,"Shared stack lost carriers or doses");
            p.filter.Clear();p.filter.owner=shared.heroes[5].instanceId;
            Check(ItemCollectionQuery.Matches(sharedPotion,p.filter),"Potion owner filter omitted second carrier");
            p.filter.Clear();p.filter.team=1;
            Check(ItemCollectionQuery.Matches(sharedPotion,p.filter),"Potion team filter omitted second carrier");
            Check(ItemInventoryProjection.Equipment(save).Single(r=>r.kind==ItemCollectionKind.Consumable).availableQuantity==4,"Detached shared-stack fixture mutated original");
            Check(EquipmentChangePreview.TryCreate(save,save.heroes[0].instanceId,save.equipmentInventory[3].instanceId,EquipmentSlot.MainHand,out var preview,out _),"Comparison blocked");
            Check(preview!=null&&JsonUtility.ToJson(save)==before,"Comparison mutated live save");
            p.filter.Clear();p.filter.rank=3;Check(p.SaveView("Minha lista"),"Named view save");p.filter.Clear();p.LoadView(p.views[0]);Check(p.filter.rank==3,"Named view aliasing");
            var prefs=new ItemInventoryPreferences{equipment=p};prefs.Normalize();var restored=JsonUtility.FromJson<ItemInventoryPreferences>(JsonUtility.ToJson(prefs));restored.Normalize();
            Check(restored.equipment.filter.rank==3&&restored.stock.filter.rank==-1,"Per-tab preferences lost");
            var old=JsonUtility.FromJson<GameSaveData>(before);old.itemInventoryPreferences=restored;var migrated=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(old));
            Check(migrated.saveVersion==46&&migrated.gold==save.gold&&migrated.randomState==save.randomState&&migrated.heroes.Count==save.heroes.Count&&migrated.equipmentInventory.Count==save.equipmentInventory.Count,"Additive migration lost progress");
            Check(GameText.ReadDocument("pt-BR").entries.Where(e=>e.key.StartsWith("items92.")).All(e=>GameText.HasKey(e.key,"en")),"Missing localization");
            Benchmarks();Directory.CreateDirectory(OutputFolder);File.WriteAllText(OutputFolder+"/inventory-domain-result.txt","PASS "+checks+"\nNative projection/query/preview/save checks; not visual approval.");
            UnityEngine.Debug.Log("V092_DOMAIN_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){UnityEngine.Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static void Benchmarks()
    {
        var csv=new List<string>{"instances,iterations,query_ms,allocation_bytes,scope"};
        bool available=V092AllocationCounter.Available;
        foreach(int n in new[]{10,50,200,500})
        {
            var save=Fixture(n);string before=JsonUtility.ToJson(save);var rows=ItemInventoryProjection.Equipment(save);
            var q=new ItemCollectionQuery();var p=new ItemCollectionPreferences();q.Fill(rows,p);
            long start=GC.GetAllocatedBytesForCurrentThread();var timer=Stopwatch.StartNew();for(int i=0;i<100;i++)q.Fill(rows,p);timer.Stop();
            csv.Add(n+",100,"+timer.Elapsed.TotalMilliseconds.ToString("F4",CultureInfo.InvariantCulture)+","+V092AllocationCounter.Delta(start)+",query_only_not_UI"+(available?"":"_allocation_counter_unavailable"));
            Check(JsonUtility.ToJson(save)==before,"Benchmark mutated isolated fixture");
        }
        Directory.CreateDirectory(OutputFolder);File.WriteAllLines(OutputFolder+"/query-benchmark.csv",csv);
    }
}
