using UnityEngine;

public sealed partial class ExpeditionArenaView
{
    readonly Vector3[] numberVitalCorners=new Vector3[4];
    public bool TryNumberScreenAnchor(string id,Vector2 size,out Vector2 screenPoint)
    {
        screenPoint=default;if(id==null||!actors.TryGetValue(id,out var actor)||actor.vitals==null)return false;
        var canvas=image.GetComponentInParent<Canvas>().rootCanvas;
        var camera=canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera;
        var r=actor.vitals.rect;
        // Enemy numbers occupy the body side of its gauge; ally numbers stay above
        // the label. Account for the entire semantic label, not just its baseline.
        float edge=actor.numberEnemy?r.yMin:r.yMax;
        screenPoint=RectTransformUtility.WorldToScreenPoint(camera,actor.vitals.TransformPoint(new Vector3(r.center.x,edge,0)));
        screenPoint.y+=(actor.numberEnemy?-(size.y*.5f+8):size.y*.5f+20)*canvas.scaleFactor;return true;
    }
    public int CopyVitalNumberExclusions(RectTransform destination,Rect[] buffer,int start)
    {
        var from=image.GetComponentInParent<Canvas>().rootCanvas;var to=destination.GetComponentInParent<Canvas>().rootCanvas;
        var fromCamera=from.renderMode==RenderMode.ScreenSpaceOverlay?null:from.worldCamera;
        var toCamera=to.renderMode==RenderMode.ScreenSpaceOverlay?null:to.worldCamera;
        foreach(var actor in actors.Values)
        {
            if(start>=buffer.Length)break;if(actor.vitals==null||!actor.vitals.gameObject.activeInHierarchy)continue;
            actor.vitals.GetWorldCorners(numberVitalCorners);Vector2 low=new Vector2(float.MaxValue,float.MaxValue),high=new Vector2(float.MinValue,float.MinValue);
            foreach(var corner in numberVitalCorners){var p=RectTransformUtility.WorldToScreenPoint(fromCamera,corner);RectTransformUtility.ScreenPointToLocalPointInRectangle(destination,p,toCamera,out Vector2 local);low=Vector2.Min(low,local);high=Vector2.Max(high,local);}
            buffer[start++]=UnityEngine.Rect.MinMaxRect(low.x-3,low.y-3,high.x+3,high.y+16);
        }
        return start;
    }
}
