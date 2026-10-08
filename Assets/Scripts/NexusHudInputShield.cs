using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// Stops drag/scroll bubbling from non-modal contextual panels to the world.
public sealed class NexusHudInputShield : MonoBehaviour, IScrollHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public void OnScroll(PointerEventData _) { }
    public void OnBeginDrag(PointerEventData _) { }
    public void OnDrag(PointerEventData _) { }
    public void OnEndDrag(PointerEventData _) { }
    static readonly List<RaycastResult> hits=new List<RaycastResult>(32);
    static readonly HashSet<int> blockedFingers=new HashSet<int>();
    public static bool TouchBlocked()
    {
        if(EventSystem.current==null)return false;
        if(Input.touchCount==0){blockedFingers.Clear();return false;}
        bool blocked=false;
        for(int i=0;i<Input.touchCount;i++)
        {
            var t=Input.GetTouch(i);
            if(t.phase==TouchPhase.Began)
            {
                blockedFingers.Remove(t.fingerId); // OS finger ids may be reused after an interruption.
                hits.Clear();EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=t.position,pointerId=t.fingerId},hits);
                if(hits.Count>0 && hits[0].gameObject.GetComponent<NexusWorldView>()==null)blockedFingers.Add(t.fingerId);
            }
            blocked|=blockedFingers.Contains(t.fingerId);
            if(t.phase==TouchPhase.Ended || t.phase==TouchPhase.Canceled)blockedFingers.Remove(t.fingerId);
        }
        hits.Clear();return blocked;
    }
}
