using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class V115ShieldAxesAudit
{
    public static void RunBatch()
    {
        string folder="Docs/0.115.0/ShieldAxes/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"); Directory.CreateDirectory(folder);
        var text=new StringBuilder(); GameObject avatar=null;
        try
        {
            if(!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated audit only");
            avatar=ProceduralAvatarFactory.Build(V115DomainChecks.Sample(HeroWeapon.Shield),null,29);
            var view=avatar.GetComponent<ModularCharacterView>();
            var exact=avatar.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="Meshy.Shield");
            var equipped=exact.parent;
            foreach(var f in equipped.GetComponentsInChildren<MeshFilter>(true).Where(f=>!f.transform.IsChildOf(exact)))
            {
                var size=f.sharedMesh.bounds.size;
                int major=size.x>size.y?(size.x>size.z?0:2):(size.y>size.z?1:2);
                int minor=size.x<size.y?(size.x<size.z?0:2):(size.y<size.z?1:2);
                Vector3 Axis(int i)=>i==0?Vector3.right:i==1?Vector3.up:Vector3.forward;
                var matrix=equipped.worldToLocalMatrix*f.transform.localToWorldMatrix;
                text.AppendLine(f.name+" size="+size+" oldLongInEquipped="+matrix.MultiplyVector(Axis(major)).normalized+" oldThinInEquipped="+matrix.MultiplyVector(Axis(minor)).normalized);
            }
            foreach(string pose in new[]{"Idle","Guard"})
            {
                view.Sample(pose,.3f); var filter=exact.GetComponentInChildren<MeshFilter>();
                text.AppendLine(pose+" nativeZ="+filter.transform.forward+" nativeY="+filter.transform.up+" modelUp="+view.Model.up+" modelForward="+view.Model.forward);
            }
            File.WriteAllText(folder+"/axes.txt",text.ToString()); Debug.Log(text.ToString()); EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
        finally {if(avatar!=null)UnityEngine.Object.DestroyImmediate(avatar);}
    }
}
