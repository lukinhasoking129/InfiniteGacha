using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class V094DomainChecks
{
    static int checks;
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    public static void RunBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            string before=JsonUtility.ToJson(GameSaveService.Current);
            Check(!string.IsNullOrEmpty(SummonHubStatus.Short(null,null,false,SummonTier.Standard,1)),"Missing save should fail closed");
            var texture=Resources.Load<Texture2D>("UI/Summon94/HeroAltarIllustrations");Check(texture!=null,"Altar painting missing");Check(texture.width==1024&&texture.height==1536,"Unexpected atlas proportions");
            var importer=(TextureImporter)AssetImporter.GetAtPath("Assets/Resources/UI/Summon94/HeroAltarIllustrations.png");Check(!importer.isReadable&&!importer.mipmapEnabled,"Atlas retains CPU copy or mip bleed");
            Check(importer.GetPlatformTextureSettings("Android").format==TextureImporterFormat.ASTC_6x6,"Android compression");Check(importer.GetPlatformTextureSettings("iPhone").format==TextureImporterFormat.ASTC_6x6,"iOS compression");
            for(int tier=0;tier<3;tier++)for(int width=320;width<=3840;width+=37)
            {
                var crop=SummonBannerArt.Crop(tier,width,768);Check(crop.xMin>=-0.0001f&&crop.xMax<=1.0001f,"Horizontal atlas bleed");
                Check(crop.yMin>=(2-tier)/3f-.0001f&&crop.yMax<=(3-tier)/3f+.0001f,"Wrong altar band");
                Check(crop.width>0&&crop.height>0,"Empty banner crop");
            }
            foreach(string language in new[]{"pt-BR","en",GameText.PseudoLocale})
            {
                GameText.SetLocale(language,false);
                foreach(string key in new[]{"altar.0","altar.1","altar.2","title.0","title.1","title.2","heroLabel","equipmentLabel","heroArt","equipmentArt","guarantee","housing","slots","missing","altarDetails"})Check(!SummonHubView.P(key).StartsWith("summon94."),"Missing localization "+key);
                string cost=SummonHubView.P("pull",GameText.Arg("count",10),GameText.Arg("cost",2500),GameText.Arg("currency","gold"));Check(cost.Contains("2500")&&cost.Contains("10")&&!cost.Contains("{cost}"),"Named arguments missing");
            }
            GameText.SetLocale("pt-BR",false);Check(before==JsonUtility.ToJson(GameSaveService.Current),"Presentation changed campaign state");
            Directory.CreateDirectory("Docs/0.94.0");File.WriteAllText("Docs/0.94.0/domain-result.txt","PASS "+checks+"\nAtlas boundaries, compression, localization, immutable presentation.\n");Debug.Log("V094_DOMAIN_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception error){Debug.LogException(error);EditorApplication.Exit(1);}
    }
}
