using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class SummonArchiveUI
{
    public void ShowAlbum()
    {
        SummonJournalRules.Upgrade(GameSaveService.Current);
        RectTransform safe=Open(GameText.Get("summon.archive.album"));
        for(int i=0;i<3;i++)
        {
            int value=i;
            SummonUiElements.Button("Category"+i,safe,new Vector2(.055f+i*.23f,.755f),new Vector2(.275f+i*.23f,.827f),
                GameText.Get("summon.archive.category."+i),()=>{category=value;ShowAlbum();});
        }
        SummonUiElements.Button("Stars",safe,new Vector2(.75f,.755f),new Vector2(.945f,.827f),
            starFilter==0?GameText.Get("summon.archive.all"):category==0?starFilter+"★":((EquipmentRank)(starFilter-1)).ToString(),
            ()=>{starFilter=(starFilter+1)%(category==0?8:9);ShowAlbum();});
        Image inputPlate=SummonUiElements.Plate("Search",safe,new Vector2(.055f,.665f),new Vector2(.945f,.735f),new Color(.05f,.085f,.12f));
        var input=inputPlate.gameObject.AddComponent<InputField>();
        input.textComponent=SummonUiElements.Label("Value",inputPlate.transform,new Vector2(.015f,0),new Vector2(.985f,1),filter,20);
        Text placeholder=SummonUiElements.Label("Placeholder",inputPlate.transform,new Vector2(.015f,0),new Vector2(.985f,1),GameText.Get("summon.archive.search"),20);
        placeholder.color=new Color(.6f,.7f,.8f);input.placeholder=placeholder;input.text=filter;
        input.onEndEdit.AddListener(value=>{filter=value;RefreshAlbumRows();});
        MakeRows(safe,.63f);RefreshAlbumRows();
    }
    void RefreshAlbumRows()
    {
        for(int i=rows.childCount-1;i>=0;i--){rows.GetChild(i).gameObject.SetActive(false);Destroy(rows.GetChild(i).gameObject);}
        string selected=category==0?"hero":category==1?"equipment":"material";
        var entries=new List<CollectionEntry>(GameSaveService.Current.collectionJournal);
        entries.Sort((a,b)=>b.rarity.CompareTo(a.rarity));
        foreach(CollectionEntry entry in entries)
        {
            if(entry.category!=selected||entry.id.StartsWith("banner:",StringComparison.Ordinal)||starFilter>0&&entry.rarity!=(category==0?starFilter:starFilter-1))continue;
            if(category!=0&&entry.rarity<(int)EquipmentRank.C)continue;
            string value=entry.name+"  •  "+(selected=="hero"?entry.rarity+"★":((EquipmentRank)entry.rarity).ToString())+
                "\n"+entry.origin+"  •  "+GameText.LocalizeLiteral(entry.className??"");
            if(!string.IsNullOrWhiteSpace(filter)&&value.IndexOf(filter,StringComparison.OrdinalIgnoreCase)<0)continue;
            Row(entry.id,value,selected=="hero"?ResultSlot.RarityColor(entry.rarity):Color.white);
        }
        if(category==1&&starFilter==0&&string.IsNullOrWhiteSpace(filter))foreach(HeroWeapon weapon in Enum.GetValues(typeof(HeroWeapon)))
        {
            if(weapon==HeroWeapon.None||entries.Exists(e=>e.category=="equipment"&&e.rarity>=(int)EquipmentRank.C&&
                e.id.StartsWith("equipment:0:"+(int)weapon+":",StringComparison.Ordinal)))continue;
            Row("UnknownWeapon-"+weapon,"◆  ? ? ?\n"+GameText.Get("summon.archive.unknown"),new Color(.42f,.49f,.60f));
        }
        if(category==1&&starFilter==0&&string.IsNullOrWhiteSpace(filter))foreach(HeroArmor armor in Enum.GetValues(typeof(HeroArmor)))
        {
            if(armor==HeroArmor.None||entries.Exists(e=>e.category=="equipment"&&e.rarity>=(int)EquipmentRank.C&&
                e.id.StartsWith("equipment:1:"+(int)armor+":",StringComparison.Ordinal)))continue;
            Row("UnknownArmor-"+armor,"◆  ? ? ?\n"+GameText.Get("summon.archive.unknown"),new Color(.42f,.49f,.60f));
        }
        if(category==0)foreach(SummonBannerDefinition value in SummonBannerRules.Definitions)
        {
            bool obtained=GameSaveService.Current.summonHistory.Exists(h=>h.bannerId==value.id)||
                entries.Exists(e=>e.id=="banner:"+value.id);
            if(!obtained&&string.IsNullOrWhiteSpace(filter)&&(starFilter==0||starFilter==value.stars))
            {
                Image row=Row("Silhouette-"+value.id,"? ? ?  •  "+value.stars+"★\n"+GameText.Get("summon.archive.unknown"),new Color(.42f,.49f,.60f));
                var icon=SummonUiElements.Rect("UnknownPortrait",row.transform,new Vector2(.01f,.05f),new Vector2(.085f,.95f)).gameObject.AddComponent<SummonSilhouetteGraphic>();
                icon.color=new Color(.3f,.38f,.5f);icon.raycastTarget=false;
                Text label=row.GetComponentInChildren<Text>();label.rectTransform.anchorMin=new Vector2(.10f,.04f);
            }
        }
        if(category==2)foreach(RankedMaterialKind kind in Enum.GetValues(typeof(RankedMaterialKind)))
        {
            if(!string.IsNullOrWhiteSpace(filter)||starFilter>0&&(int)RankedMaterialRules.FixedRank(kind)!=starFilter-1)continue;
            if(RankedMaterialRules.FixedRank(kind)<EquipmentRank.C||entries.Exists(e=>e.id=="material:"+(int)kind))continue;
            Row("UnknownMaterial-"+kind,"◆  ? ? ?  •  "+RankedMaterialRules.RankLabel(kind)+"\n"+GameText.Get("summon.archive.unknown"),new Color(.42f,.49f,.60f));
        }
    }
}
