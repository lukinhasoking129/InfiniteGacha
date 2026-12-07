using UnityEngine;

/// Keeps interactive screens within the operating system's landscape safe area.
public sealed class SafeAreaInset : MonoBehaviour
{
    RectTransform rect;
    Rect lastArea;
    Vector2Int lastSize;
    void Awake() => rect = transform as RectTransform;
    void OnEnable() => Apply();
    void OnTransformParentChanged() { if (isActiveAndEnabled) Apply(); }
    void Update()
    {
        if (lastArea != Screen.safeArea || lastSize.x != Screen.width || lastSize.y != Screen.height) Apply();
    }
    public void Apply()
    {
        if (rect == null) rect = transform as RectTransform;
        if (rect == null || Screen.width <= 0 || Screen.height <= 0) return;
        // OnEnable can run inside GameObject's constructor, before SetParent.
        if(transform.parent!=null && transform.parent.GetComponentInParent<NexusPageRegion>()!=null)
        {
            lastArea=Screen.safeArea; lastSize=new Vector2Int(Screen.width,Screen.height);
            rect.anchorMin=Vector2.zero; rect.anchorMax=Vector2.one; rect.offsetMin=rect.offsetMax=Vector2.zero; return;
        }
        lastArea = Screen.safeArea;
        lastSize = new Vector2Int(Screen.width, Screen.height);
        rect.anchorMin = new Vector2(lastArea.xMin / Screen.width, lastArea.yMin / Screen.height);
        rect.anchorMax = new Vector2(lastArea.xMax / Screen.width, lastArea.yMax / Screen.height);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
}
