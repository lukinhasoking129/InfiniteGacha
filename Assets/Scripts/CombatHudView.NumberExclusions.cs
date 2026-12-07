using UnityEngine;

public sealed partial class CombatHudView
{
    readonly Vector3[] numberCorners=new Vector3[4];
    public int CopyNumberExclusions(RectTransform destination,Rect[] buffer)
    {
        int n=0;if(root==null||!root.gameObject.activeInHierarchy||buffer==null)return 0;
        CopyNumberExclusion(objectivePlate,destination,buffer,ref n);CopyNumberExclusion(targetPlate,destination,buffer,ref n);
        CopyNumberExclusion(modePlate,destination,buffer,ref n);CopyNumberExclusion(roster,destination,buffer,ref n);
        CopyNumberExclusion(commands,destination,buffer,ref n);CopyNumberExclusion(actions,destination,buffer,ref n);
        CopyNumberExclusion(palette,destination,buffer,ref n);CopyNumberExclusion(formations,destination,buffer,ref n);
        CopyNumberExclusion(quickInspection,destination,buffer,ref n);
        if(!string.IsNullOrEmpty(critical.text))CopyNumberExclusion(critical.rectTransform,destination,buffer,ref n);
        return n;
    }
    void CopyNumberExclusion(RectTransform source,RectTransform destination,Rect[] buffer,ref int count)
    {
        if(source==null||!source.gameObject.activeInHierarchy||count>=buffer.Length)return;
        var sourceCanvas=source.GetComponentInParent<Canvas>().rootCanvas;var destCanvas=destination.GetComponentInParent<Canvas>().rootCanvas;
        var sourceCamera=sourceCanvas.renderMode==RenderMode.ScreenSpaceOverlay?null:sourceCanvas.worldCamera;
        var destCamera=destCanvas.renderMode==RenderMode.ScreenSpaceOverlay?null:destCanvas.worldCamera;
        source.GetWorldCorners(numberCorners);Vector2 low=new Vector2(float.MaxValue,float.MaxValue),high=new Vector2(float.MinValue,float.MinValue);
        foreach(var corner in numberCorners){var screen=RectTransformUtility.WorldToScreenPoint(sourceCamera,corner);RectTransformUtility.ScreenPointToLocalPointInRectangle(destination,screen,destCamera,out Vector2 p);low=Vector2.Min(low,p);high=Vector2.Max(high,p);}
        buffer[count++]=Rect.MinMaxRect(low.x-4,low.y-4,high.x+4,high.y+4);
    }
}
