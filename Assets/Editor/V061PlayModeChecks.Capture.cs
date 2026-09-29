using System.IO;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public static partial class V061PlayModeChecks
{
    static IEnumerator SceneGatheringBot(MissionRun run,ExpeditionController controller)
    {
        var mesh=UnityEngine.AI.NavMesh.CalculateTriangulation();var bounds=new Bounds();
        if(mesh.vertices.Length>0){bounds=new Bounds(mesh.vertices[0],Vector3.zero);foreach(var p in mesh.vertices)bounds.Encapsulate(p);}
        File.WriteAllText(folder+"/navigation-diagnostic.txt","stage="+run.stageCenterX+","+run.stageCenterZ+
            "\nportal="+run.extractionX+","+run.extractionZ+"\nmap="+run.mapHalfWidth+","+run.mapHalfDepth+
            "\ntriangles="+mesh.indices.Length/3+"\nbounds="+bounds+"\nready="+TacticalNavMeshRuntime.ActiveReady+"\n");
        Check(TacticalNavMeshRuntime.ActiveReady,"Gathering scene has no baked NavMesh");
        if(!controller.SimulationPaused)controller.TogglePause();
        // Navigation regression, not a balance benchmark. Boost only this isolated test roster.
        foreach(var unit in run.heroes)
        {unit.hp=unit.maxHp=300;unit.attack=60;unit.defense=60;unit.speed=5;unit.energy=unit.maxEnergy=100;}
        int ticks=0;
        while(run.phase==MissionPhase.Active && ticks<18000)
        {
            MissionSimulation.Step(run,.1f,0,0,false,false,true);ticks++;
            // The native path cache expires on Unity's frame clock. A synchronous
            // 18,000-tick loop freezes that clock and is not a valid scene test.
            if(ticks%10==0)yield return null;
        }
        File.WriteAllText(folder+"/gathering-native.txt","seed="+run.seed+"\nticks="+ticks+"\ndelivered="+run.dailyMaterialDelivered+
            "/"+run.dailyMaterialTarget+"\nphase="+run.phase+"\nBaked Unity NavMesh; frame-paced bot (10 ticks/frame), boosted isolated roster, not balance certification.\n");
        File.WriteAllText(folder+"/gathering-scene-state.json",JsonUtility.ToJson(run,true));
        Check(run.phase==MissionPhase.Victory && run.dailyMaterialDelivered>=run.dailyMaterialTarget,"Native gathering could not finish: "+run.lastEvent);
    }
    static void Capture(string name,int width,int height,Transform panel)
    {
        var mode=canvas.renderMode;var oldCamera=canvas.worldCamera;float distance=canvas.planeDistance;var prior=RenderTexture.active;
        var go=new GameObject("ProgressionCaptureCamera");var camera=go.AddComponent<Camera>();
        var target=new RenderTexture(width,height,24,RenderTextureFormat.ARGB32);var image=new Texture2D(width,height,TextureFormat.RGB24,false);
        try
        {
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;
            camera.cullingMask=1<<canvas.gameObject.layer;camera.targetTexture=target;target.Create();
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
            Canvas.ForceUpdateCanvases();camera.Render();
            if(panel!=null)
            {
                foreach(var text in panel.GetComponentsInChildren<Text>())
                    if(!text.canvasRenderer.cull && !string.IsNullOrEmpty(text.text))
                        Check(text.cachedTextGenerator.characterCountVisible+1>=text.text.Length,"Truncated: "+text.text+" / "+width);
                var buttons=panel.GetComponentsInChildren<Button>();
                for(int i=0;i<buttons.Length;i++)
                {
                    var rect=(RectTransform)buttons[i].transform;
                    Check(rect.rect.width>=48 && rect.rect.height>=48,"Small touch target: "+buttons[i].name);
                    var a=Corners(rect);
                    for(int j=i+1;j<buttons.Length;j++)
                    {
                        var b=Corners((RectTransform)buttons[j].transform);
                        Check(Mathf.Min(a[2].x,b[2].x)-Mathf.Max(a[0].x,b[0].x)<=.001f || Mathf.Min(a[2].y,b[2].y)-Mathf.Max(a[0].y,b[0].y)<=.001f,
                            "Overlapping: "+buttons[i].name+" / "+buttons[j].name);
                    }
                }
            }
            RenderTexture.active=target;image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();
            File.WriteAllBytes(folder+"/"+name+"-"+width+"x"+height+".png",image.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode=mode;canvas.worldCamera=oldCamera;canvas.planeDistance=distance;Canvas.ForceUpdateCanvases();RenderTexture.active=prior;
            target.Release();UnityEngine.Object.Destroy(target);UnityEngine.Object.Destroy(image);UnityEngine.Object.Destroy(go);
        }
    }
    static Vector3[] Corners(RectTransform rect){var points=new Vector3[4];rect.GetWorldCorners(points);return points;}
}
