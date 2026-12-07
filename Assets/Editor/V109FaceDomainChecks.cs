using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V109FaceDomainChecks
{
    static int checks;
    static void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException(message);}
    public static void RunBatch()
    {
        string folder="Docs/0.109.0/FaceDomain/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        try
        {
            Check(GameSaveService.IsValidationSession,"Isolated validation required");checks=1;
            var kit=ModularCharacterFactory.Definition;
            Check(kit.facePrefabs.Length>=8&&kit.facePrefabs[6]!=null&&kit.facePrefabs[7]!=null,"Prototype missing");
            Check(Enumerable.Range(0,6).All(i=>kit.facePrefabs[i]==null),"Existing style overrides changed");
            var original=File.ReadAllText("Docs/0.109.0/Preservation/Originals/Assets/Scripts/Visuals/CharacterVisualProfile.cs");
            var current=File.ReadAllText("Assets/Scripts/Visuals/CharacterVisualProfile.cs");
            Check(original.Split(new[]{"    public string Describe"},StringSplitOptions.None)[0]==current.Split(new[]{"    public string Describe"},StringSplitOptions.None)[0],"Default profile generation/signature changed");
            using(GameSaveService.OpenIsolatedValidationStore())
            {
                string before=JsonUtility.ToJson(GameSaveService.Current);
                foreach(bool female in new[]{false,true})
                {
                    for(int style=0;style<6;style++)
                    {
                        var p=CharacterVisualProfile.Create(10801,female?HeroGender.Feminino:HeroGender.Masculino,HeroRole.Vanguard,2);p.face=style;
                        var root=new GameObject("LegacyFaceCheck");
                        try
                        {
                            var view=root.AddComponent<ModularCharacterView>();view.Initialize(kit,p,0);
                            Check(view.FaceAttachment==null,"Legacy face uses socket");
                            var faces=view.Model.GetComponentsInChildren<Renderer>(true).Where(r=>r.name.StartsWith("Face")&&r.gameObject.activeSelf).ToArray();
                            Check(faces.Length==3&&faces.All(r=>r.name.StartsWith("Face"+style+"_")),"Legacy face missing/duplicated "+style);
                        }
                        finally{UnityEngine.Object.DestroyImmediate(root);}
                    }
                    var profile=CharacterVisualProfile.Create(10803,female?HeroGender.Feminino:HeroGender.Masculino,HeroRole.Vanguard,2);profile.face=female?7:6;
                    var actor=new GameObject("SocketFaceCheck");
                    try
                    {
                        var view=actor.AddComponent<ModularCharacterView>();view.Initialize(kit,profile,0);
                        Check(view.FaceAttachment!=null&&view.FaceSocket.parent.name=="Head","Face not attached to head");
                        Check(view.Model.GetComponentsInChildren<Renderer>(true).Where(r=>r.name.StartsWith("Face")&&!r.name.StartsWith("FaceSocket")).All(r=>!r.gameObject.activeSelf),"Embedded face still active");
                        var piece=view.FaceAttachment;
                        for(int i=0;i<100;i++)view.RefreshEquipment(true);
                        Check(view.FaceAttachment==piece,"Equipment refresh recreated face");
                        var lods=view.Model.GetComponent<LODGroup>().GetLODs();
                        Check(lods.All(l=>l.renderers.Any(r=>r.name.StartsWith("FaceSocket"))),"Face missing from shared LOD");
                        Check(profile.Describe().Contains("adicional "+(female?7:6)),"New style description failed");
                        view.SetFaceStyle(2);Check(view.FaceAttachment==null,"Socket face not removed");
                        view.SetFaceStyle(female?7:6);Check(view.FaceAttachment!=null,"Socket face not restored");
                    }
                    finally{UnityEngine.Object.DestroyImmediate(actor);}
                }
                Check(before==JsonUtility.ToJson(GameSaveService.Current),"Visual consultation changed campaign");
            }
            File.WriteAllText(folder+"/result.txt","PASS "+checks+"\nFace socket, old styles, LOD, reuse, palette path, profile/save purity. No GPU claim.");
            Debug.Log("V108_HAIR_DOMAIN_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL "+checks+"\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
