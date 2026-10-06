using System;
using System.Collections.Generic;

/// Read-only union of actual inventories and uncollected memorial escrow.
/// Rows are references for consultation, never extra inventory objects.
public static class ItemInventoryProjection
{
    sealed class Location { public HeroInstance hero;public string slot; }
    public static List<ItemCollectionRow> Equipment(GameSaveData save)
    {
        var rows=new List<ItemCollectionRow>();if(save==null)return rows;
        var owners=new Dictionary<string,Location>(StringComparer.Ordinal);
        var doses=new Dictionary<string,int>(StringComparer.Ordinal);
        var carriers=new Dictionary<string,List<ItemCollectionCarrier>>(StringComparer.Ordinal);
        if(save.heroes!=null)foreach(var hero in save.heroes)
        {
            if(hero==null)continue;
            Add(owners,string.IsNullOrEmpty(hero.equippedMainHandId)?hero.equippedWeaponId:hero.equippedMainHandId,hero,"MainHand");
            Add(owners,hero.equippedOffHandId,hero,"OffHand");Add(owners,hero.storedSecondaryWeaponId,hero,"StoredSecondary");
            Add(owners,hero.equippedArmorId,hero,"Armor");Add(owners,hero.equippedCargoId,hero,"cargo");
            if(hero.carriedConsumableIds!=null)foreach(string id in hero.carriedConsumableIds)
            {
                if(string.IsNullOrEmpty(id))continue;doses.TryGetValue(id,out int count);doses[id]=count+1;Add(owners,id,hero,"consumable");
                if(!carriers.TryGetValue(id,out var list)){list=new List<ItemCollectionCarrier>();carriers.Add(id,list);}
                int index=list.FindIndex(c=>c.heroId==hero.instanceId);
                if(index<0)list.Add(new ItemCollectionCarrier{heroId=hero.instanceId,name=hero.displayName,team=HeroRosterProjection.TeamIndex(save,hero.instanceId),quantity=1});
                else {var carrier=list[index];carrier.quantity++;list[index]=carrier;}
            }
        }
        var seen=new HashSet<string>(StringComparer.Ordinal);
        if(save.equipmentInventory!=null)foreach(var item in save.equipmentInventory)
            if(item!=null&&seen.Add("equipment:"+item.instanceId))rows.Add(EquipmentRow(save,item,owners));
        if(save.cargoItems!=null)foreach(var cargo in save.cargoItems)
            if(cargo!=null&&seen.Add("cargo:"+cargo.instanceId))
            {
                var row=Basic("cargo:"+cargo.instanceId,cargo.displayName,(int)cargo.rank,cargo.rank.ToString(),ItemCollectionKind.Cargo,cargo);
                row.durability=cargo.durability;Locate(save,row,owners,cargo.instanceId);rows.Add(row);
            }
        if(save.potions!=null)foreach(var potion in save.potions)
            if(potion!=null&&potion.quantity>0&&seen.Add("potion:"+potion.instanceId))
            {
                var row=Basic("potion:"+potion.instanceId,potion.displayName,(int)potion.rank,potion.rank.ToString(),ItemCollectionKind.Consumable,potion);
                row.quantity=potion.quantity;doses.TryGetValue(potion.instanceId,out int reserved);row.availableQuantity=Math.Max(0,potion.quantity-reserved);
                Locate(save,row,owners,potion.instanceId);row.effectId=potion.type.ToString();
                if(carriers.TryGetValue(potion.instanceId,out var list))
                {
                    row.carriers=list.ToArray();var names=new List<string>();foreach(var carrier in list)names.Add(carrier.name);
                    row.ownerName=string.Join(", ",names);if(list.Count>1)row.team=-1;
                }
                rows.Add(row);
            }
        if(save.heroMemorials!=null)foreach(var record in save.heroMemorials)
        {
            if(record==null||record.equipmentState==MemorialEquipmentState.Collected||record.equipmentState==MemorialEquipmentState.Lost)continue;
            if(record.equipment!=null)foreach(var item in record.equipment)
                if(item!=null&&seen.Add("equipment:"+item.instanceId))
                {var row=EquipmentRow(save,item,owners);Retain(row,record);rows.Add(row);}
            if(record.cargo!=null)foreach(var cargo in record.cargo)
                if(cargo!=null&&seen.Add("cargo:"+cargo.instanceId))
                {var row=Basic("cargo:"+cargo.instanceId,cargo.displayName,(int)cargo.rank,cargo.rank.ToString(),ItemCollectionKind.Cargo,cargo);Retain(row,record);rows.Add(row);}
            if(record.consumables!=null)foreach(var p in record.consumables)
                if(p!=null&&p.quantity>0&&seen.Add("potion:"+p.instanceId))
                {var row=Basic("potion:"+p.instanceId,p.displayName,(int)p.rank,p.rank.ToString(),ItemCollectionKind.Consumable,p);row.quantity=p.quantity;Retain(row,record);rows.Add(row);}
        }
        foreach(var row in rows){row.missionLocked=save.activeMission!=null&&!row.retained;Index(row);}return rows;
    }
    public static List<ItemCollectionRow> Materials(GameSaveData save)
    {
        var rows=new List<ItemCollectionRow>();foreach(var stock in MaterialInventoryProjection.All(save))
        {
            var row=Basic("material:"+stock.id,stock.name,stock.rank,stock.rankLabel,ItemCollectionKind.Material,stock);
            row.quantity=row.availableQuantity=stock.quantity;row.type=(int)stock.type;row.uses=(int)stock.uses;
            row.description=GameText.Get(stock.recipeKey);Index(row);rows.Add(row);
        }
        return rows;
    }
    static ItemCollectionRow EquipmentRow(GameSaveData save,EquipmentInstance item,Dictionary<string,Location> owners)
    {
        var row=Basic("equipment:"+item.instanceId,item.displayName,(int)item.rank,item.RankLabel,
            item.kind==EquipmentKind.Weapon?ItemCollectionKind.Weapon:ItemCollectionKind.Armor,item);
        row.modifier=(int)item.rankModifier;row.enhancement=item.enhancementLevel;row.durability=item.durability;
        row.family=(int)EquipmentTaxonomyRules.Family(item.weapon);row.armorFamily=(int)EquipmentTaxonomyRules.Family(item.armor);
        row.strength=item.strengthBonus;row.intelligence=item.intelligenceBonus;row.resistance=item.resistanceBonus;row.agility=item.agilityBonus;
        row.effectId=item.specialEffectId??"";row.bonded=!string.IsNullOrEmpty(item.personalHeroId);row.broken=item.conditionVersion>0&&item.durability<=0;
        Locate(save,row,owners,item.instanceId);
        if(row.bonded&&!row.equipped)
        {var hero=save.heroes?.Find(h=>h!=null&&h.instanceId==item.personalHeroId);row.ownerId=item.personalHeroId;row.ownerName=hero?.displayName;row.team=HeroRosterProjection.TeamIndex(save,row.ownerId);row.retained=hero!=null&&!hero.isAlive;}
        return row;
    }
    static ItemCollectionRow Basic(string id,string name,int rank,string label,ItemCollectionKind kind,object source)=>
        new ItemCollectionRow{id=id,name=GameText.LocalizeLiteral(name),rank=rank,rankLabel=label,kind=kind,source=source};
    static void Add(Dictionary<string,Location> map,string id,HeroInstance hero,string slot)
    {if(!string.IsNullOrEmpty(id)&&!map.ContainsKey(id))map.Add(id,new Location{hero=hero,slot=slot});}
    static void Locate(GameSaveData save,ItemCollectionRow row,Dictionary<string,Location> owners,string id)
    {
        if(!owners.TryGetValue(id,out var location))return;
        row.ownerId=location.hero.instanceId;row.ownerName=location.hero.displayName;row.slotLabel=location.slot;
        row.team=HeroRosterProjection.TeamIndex(save,row.ownerId);row.equipped=location.hero.isAlive;
        row.retained=!location.hero.isAlive;row.missionLocked=save.activeMission!=null;
    }
    static void Retain(ItemCollectionRow row,HeroMemorialRecord record)
    {row.retained=true;row.equipped=false;row.availableQuantity=0;row.ownerId=record.heroId;row.ownerName=record.name;row.slotLabel="memorial";}
    static void Index(ItemCollectionRow row)
    {row.SortKey=ItemCollectionQuery.Fold(row.name);row.SearchKey=ItemCollectionQuery.Fold(row.name+" "+row.ownerName);}
}
