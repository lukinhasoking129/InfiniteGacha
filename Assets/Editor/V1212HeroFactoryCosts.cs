using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

public static class V1212HeroFactoryCosts
{
    public static IEnumerable<Renderer> AtLod(GameObject avatar,int lod)
    {
        var groups=avatar.GetComponentsInChildren<LODGroup>(true).Where(g=>g.enabled&&g.gameObject.activeInHierarchy).ToArray();
        var listed=new HashSet<Renderer>(groups.SelectMany(g=>g.GetLODs()).SelectMany(l=>l.renderers));
        return groups.SelectMany(g=>g.GetLODs()[Math.Min(lod,g.GetLODs().Length-1)].renderers)
            .Concat(avatar.GetComponentsInChildren<Renderer>(true).Where(r=>r.enabled&&!listed.Contains(r)))
            .Where(r=>r!=null&&r.gameObject.activeInHierarchy).Distinct();
    }
    public static long Triangles(Renderer renderer){var mesh=renderer is SkinnedMeshRenderer s?s.sharedMesh:renderer.GetComponent<MeshFilter>()?.sharedMesh;long total=0;if(mesh!=null)for(int i=0;i<mesh.subMeshCount;i++)total+=mesh.GetIndexCount(i)/3;return total;}
    public static void RunBatch()
    {
        string folder="Docs/0.121.2/FactoryCosts/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        var field=typeof(ModularCharacterFactory).GetField("cached",BindingFlags.Static|BindingFlags.NonPublic);var previous=field.GetValue(null);
        var rows=new List<string>{"Sex,Armor,MainHand,OffHand,LOD,Renderers,Triangles"};long max=0;
        try{
            using(var scope=new V1212HeroAssetBuilder.KitScope())using(GameSaveService.OpenIsolatedValidationStore()){
                field.SetValue(null,scope.kit);
                foreach(bool female in new[]{false,true})foreach(var armor in new[]{HeroArmor.None,HeroArmor.Leather,HeroArmor.Plate})foreach(HeroWeapon weapon in Enum.GetValues(typeof(HeroWeapon)))foreach(bool shield in new[]{false,true}){
                    if(!ModularCharacterFactory.Supports(HeroRace.Human,weapon,shield?HeroWeapon.Shield:HeroWeapon.None))continue;
                    var unit=V115DomainChecks.Sample(weapon);unit.gender=female?HeroGender.Feminino:HeroGender.Masculino;unit.armor=armor;unit.offHandWeapon=shield?HeroWeapon.Shield:HeroWeapon.None;
                    var avatar=ProceduralAvatarFactory.Build(unit,null,29);
                    try{
                        var view=avatar.GetComponent<ModularCharacterView>();if(view==null||string.IsNullOrEmpty(view.SelectedBodyVariantId))throw new InvalidOperationException("Actual factory did not use new body");
                        for(int lod=0;lod<3;lod++){
                            var renderers=AtLod(avatar,lod).ToArray();long triangles=renderers.Sum(Triangles);if(lod==0)max=Math.Max(max,triangles);
                            rows.Add((female?"Female":"Male")+","+armor+","+weapon+","+unit.offHandWeapon+","+lod+","+renderers.Length+","+triangles);
                        }
                    }finally{Object.DestroyImmediate(avatar);}
                }
            }
            File.WriteAllLines(folder+"/costs.csv",rows);File.WriteAllText(folder+"/result.txt","MEASURED actual ProceduralAvatarFactory with Meshy weapon replacement, all supported enum pairs (including non-legal shield combinations for conservative envelope). Max LOD0="+max+". Budget=15000; "+(max<15000?"PASS":"OVER BUDGET; not admitted"));EditorApplication.Exit(0);
        }catch(Exception e){File.WriteAllLines(folder+"/costs.csv",rows);File.WriteAllText(folder+"/result.txt","FAIL\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
        finally{field.SetValue(null,previous);}
    }
}
