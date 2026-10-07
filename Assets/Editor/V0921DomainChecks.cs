using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class V0921DomainChecks
{
    static int checks;
    static void Check(bool value,string why){checks++;if(!value)throw new InvalidOperationException(why);}
    public static void RunBatch()
    {
        try
        {
            V0921AtlasImporter.Ensure();
            foreach(int width in new[]{640,960,1366,1920,2340,2520,2556,3840})
            foreach(int font in new[]{17,21,32})foreach(int size in new[]{0,1,2})
            {
                int columns=ItemCollectionLayout.Columns(width,size,font,false);float cell=(width-(columns-1)*12f)/columns;
                Check(ItemCollectionLayout.GridHeight(cell,font)+.01f>=font*8.1f,"Insufficient label budget");
                Check(ItemCollectionLayout.GridHeight(cell,font)<cell*1.65f,"Tall narrow cells");
                Check(ItemCollectionLayout.SummaryWidth(width)<=370,"Oversized summary");
            }
            var save=V092DomainChecks.Fixture(200);string before=JsonUtility.ToJson(save);
            foreach(var row in ItemInventoryProjection.Equipment(save))
            {int id=ItemIconGraphic.Illustration(row);Check(id>=0&&id<46,"Invalid illustration");var uv=ItemIconGraphic.IllustrationUv(id);Check(uv.xMin>=0&&uv.yMin>=0&&uv.xMax<=1.001f&&uv.yMax<=1.001f,"UV outside atlas");}
            foreach(var row in ItemInventoryProjection.Materials(save))Check(ItemIconGraphic.Illustration(row)>=24,"Material uses weapon artwork");
            foreach(string id in new[]{"RawMeat","DragonScale","LifeTreeWood","ArcaneFiber","LowFireAttributeStone","LowWaterAttributeStone","LowWindAttributeStone","LowEarthAttributeStone"})
                Check(ItemIconGraphic.Illustration(new ItemCollectionRow{kind=ItemCollectionKind.Material,id="material:"+id})>=30,"Missing distinct material "+id);
            Check(JsonUtility.ToJson(save)==before,"Illustration/projection changed gameplay");
            var p=new ItemCollectionPreferences{grouping=ItemCollectionGrouping.Category};p.Normalize();Check(p.grouping==ItemCollectionGrouping.Category,"Existing grouping reset");
            p.RestoreDefault();Check(p.grouping==ItemCollectionGrouping.None,"Default grid contains category holes");
            p.SaveView("Default");p.grouping=ItemCollectionGrouping.Rank;p.LoadView(p.views[0]);Check(p.grouping==ItemCollectionGrouping.None,"Named preferences lost");
            Check(ItemCollectionCell.ShortName("Sabre da Bruma «Lulen»")=="Sabre da Bruma","Name shortening lost meaning");
            Check(ItemCollectionCell.ShortName("Adaga")=="Adaga","Simple name altered");
            foreach(var key in new[]{"illustration","selectionHint","attr.strength","effectMore","durabilityShort"})Check(GameText.HasKey("items92."+key,"en"),"EN missing "+key);
            Directory.CreateDirectory("Docs/0.92.1");File.WriteAllText("Docs/0.92.1/domain-result.txt","PASS "+checks+"\nLayout/atlas mapping/preferences/immutable projection. Not visual certification.");
            Debug.Log("V0921_DOMAIN_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
