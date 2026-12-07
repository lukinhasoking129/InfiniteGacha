using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V108HairDomainChecks
{
    static int checks;
    static void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException(message);}
    public static void RunBatch()
    {
        string folder="Docs/0.108.0/HairDomain/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        try
        {
            Check(GameSaveService.IsValidationSession,"Isolated validation required");checks=1;
            var kit=ModularCharacterFactory.Definition;
            Check(kit.hairPrefabs.Length>=11&&kit.hairPrefabs[10]!=null,"Prototype missing");
            Check(Enumerable.Range(0,10).All(i=>kit.hairPrefabs[i]==null),"Existing style overrides changed");
            var original=File.ReadAllText("Docs/0.108.0/Preservation/Originals/Assets/Scripts/Visuals/CharacterVisualProfile.cs");
            var current=File.ReadAllText("Assets/Scripts/Visuals/CharacterVisualProfile.cs");
            Check(original.Split(new[]{"    public string Describe"},StringSplitOptions.None)[0]==current.Split(new[]{"    public string Describe"},StringSplitOptions.None)[0],"Default profile generation/signature changed");
            using(GameSaveService.OpenIsolatedValidationStore())
            {
                string before=JsonUtility.ToJson(GameSaveService.Current);
                foreach(bool female in new[]{false,true})
                {
                    for(int style=0;style<10;style++)
                    {
                        var p=CharacterVisualProfile.Create(10801,female?HeroGender.Feminino:HeroGender.Masculino,HeroRole.Vanguard,2);p.hair=style;
                        var root=new GameObject("LegacyHairCheck");
                        try
                        {
                            var view=root.AddComponent<ModularCharacterView>();view.Initialize(kit,p,0);
                            Check(view.HairAttachment==null,"Legacy hair uses socket");
                            var hairs=view.Model.GetComponentsInChildren<Renderer>(true).Where(r=>r.name.StartsWith("Hair")&&r.gameObject.activeSelf).ToArray();
                            Check(hairs.Length==3&&hairs.All(r=>r.name.StartsWith("Hair"+style+"_")),"Legacy hair missing/duplicated "+style);
                        }
                        finally{UnityEngine.Object.DestroyImmediate(root);}
                    }
                    var profile=CharacterVisualProfile.Create(10803,female?HeroGender.Feminino:HeroGender.Masculino,HeroRole.Vanguard,2);profile.hair=10;
                    var actor=new GameObject("SocketHairCheck");
                    try
                    {
                        var view=actor.AddComponent<ModularCharacterView>();view.Initialize(kit,profile,0);
                        Check(view.HairAttachment!=null&&view.HairSocket.parent.name=="Head","Hair not attached to head");
                        Check(view.Model.GetComponentsInChildren<Renderer>(true).Where(r=>r.name.StartsWith("Hair")&&!r.name.StartsWith("HairSocketDemo")).All(r=>!r.gameObject.activeSelf),"Embedded hair still active");
                        var piece=view.HairAttachment;
                        for(int i=0;i<100;i++)view.RefreshEquipment(true);
                        Check(view.HairAttachment==piece,"Equipment refresh recreated hair");
                        var lods=view.Model.GetComponent<LODGroup>().GetLODs();
                        Check(lods.All(l=>l.renderers.Any(r=>r.name.StartsWith("HairSocketDemo"))),"Hair missing from shared LOD");
                        Check(profile.Describe().Contains("adicional 10"),"New style description failed");
                        view.SetHairStyle(2);Check(view.HairAttachment==null,"Socket hair not removed");
                        view.SetHairStyle(10);Check(view.HairAttachment!=null,"Socket hair not restored");
                    }
                    finally{UnityEngine.Object.DestroyImmediate(actor);}
                }
                Check(before==JsonUtility.ToJson(GameSaveService.Current),"Visual consultation changed campaign");
            }
            File.WriteAllText(folder+"/result.txt","PASS "+checks+"\nHair socket, old styles, LOD, reuse, palette path, profile/save purity. No GPU claim.");
            Debug.Log("V108_HAIR_DOMAIN_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL "+checks+"\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
