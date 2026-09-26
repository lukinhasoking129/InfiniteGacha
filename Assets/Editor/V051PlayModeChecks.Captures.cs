using System.IO;
using UnityEngine;
using UnityEngine.UI;

public static partial class V051PlayModeChecks
{
    static void CaptureSet(Canvas canvas,string folder,string screen)
    {
        int[,] sizes=GameInput.TouchMode?new[,]{{2340,1080},{2556,1179},{2360,1640}}:
            new[,]{{1280,720},{1920,1080},{2520,1080}};
        for(int i=0;i<sizes.GetLength(0);i++)
            Capture(canvas,Path.Combine(folder,screen+"-"+sizes[i,0]+"x"+sizes[i,1]+(GameInput.TouchMode?"-TouchSim":"-PC")+".png"),sizes[i,0],sizes[i,1]);
    }
    static void Capture(Canvas canvas,string path,int width,int height)
    {
        RenderMode mode=canvas.renderMode;Camera prior=canvas.worldCamera;float distance=canvas.planeDistance;
        RenderTexture previous=RenderTexture.active;
        var node=new GameObject("P23CaptureCamera");Camera camera=node.AddComponent<Camera>();
        var target=new RenderTexture(width,height,24,RenderTextureFormat.ARGB32);
        var frame=new Texture2D(width,height,TextureFormat.RGB24,false);
        try
        {
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;
            camera.cullingMask=1<<canvas.gameObject.layer;camera.targetTexture=target;target.Create();
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
            Canvas.ForceUpdateCanvases();camera.Render();AuditSummonLayout(canvas,path);RenderTexture.active=target;
            frame.ReadPixels(new Rect(0,0,width,height),0,0);frame.Apply();File.WriteAllBytes(path,frame.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode=mode;canvas.worldCamera=prior;canvas.planeDistance=distance;
            RenderTexture.active=previous;target.Release();Object.Destroy(target);Object.Destroy(frame);Object.Destroy(node);
        }
    }
    static void AuditSummonLayout(Canvas canvas,string path)
    {
        Transform modal=null;
        foreach(Transform child in canvas.transform)
            if(child.gameObject.activeInHierarchy&&(child.name=="SummonCeremony"||child.name=="SummonArchive"))modal=child;
        if(modal==null)return;
        int checkedTexts=0;
        foreach(Text text in modal.GetComponentsInChildren<Text>(false))
        {
            if(string.IsNullOrWhiteSpace(text.text)||text.canvasRenderer.cull)continue;
            checkedTexts++;
            Assert(text.cachedTextGenerator.characterCountVisible+1>=text.text.Length,"Truncated summon text: "+text.name+" in "+path);
        }
        Button[] buttons=modal.GetComponentsInChildren<Button>(false);
        for(int i=0;i<buttons.Length;i++)for(int j=i+1;j<buttons.Length;j++)
        {
            if(buttons[i].targetGraphic.canvasRenderer.cull||buttons[j].targetGraphic.canvasRenderer.cull)continue;
            Vector3[] a=new Vector3[4],b=new Vector3[4];
            ((RectTransform)buttons[i].transform).GetWorldCorners(a);((RectTransform)buttons[j].transform).GetWorldCorners(b);
            Assert(Mathf.Min(a[2].x,b[2].x)-Mathf.Max(a[0].x,b[0].x)<=1||
                Mathf.Min(a[2].y,b[2].y)-Mathf.Max(a[0].y,b[0].y)<=1,
                "Overlapping summon buttons: "+buttons[i].name+" / "+buttons[j].name);
        }
        string report=Path.Combine(Path.GetDirectoryName(path),GameInput.TouchMode?"layout-TouchSim.csv":"layout-PC.csv");
        if(!File.Exists(report))File.WriteAllText(report,"capture,texts_checked,truncated\n");
        File.AppendAllText(report,Path.GetFileName(path)+","+checkedTexts+",0\n");
    }
}
