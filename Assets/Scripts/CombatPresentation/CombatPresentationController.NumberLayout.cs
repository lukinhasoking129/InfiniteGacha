using UnityEngine;
using TMPro;

public sealed partial class CombatPresentationController
{
    readonly Rect[] numberExclusions=new Rect[128],numberOccupied=new Rect[64];
    int exclusionCount,placedNumbers,numberFontPercent;
    string numberLocale;
    public int EvictedRoutineNumbers {get;private set;}
    public int LayoutCulledNumbers {get;private set;}
    public int VisibleNumbers=>placedNumbers;
    string NumberMeaning(CombatFxKind kind)
    {
        string key=kind==CombatFxKind.Critical?"critical":kind==CombatFxKind.Vital?"vital":kind==CombatFxKind.Poison?"poison":kind==CombatFxKind.Bleeding?"bleeding":kind==CombatFxKind.Immune?"immune":kind==CombatFxKind.NoDamage?"zero":null;
        return key==null?"":GameText.Get("combat1201.number."+key);
    }
    int FindNumberSlot(int priority)
    {
        int free=0,index=-1,oldest=-1;float life=float.MaxValue;
        for(int i=0;i<numbers.Length;i++)
        {
            if(numbers[i].life<=0){free++;if(index<0)index=i;}
            else if(numbers[i].priority<priority&&numbers[i].life<life){life=numbers[i].life;oldest=i;}
        }
        int reserve=MobileBudget?3:4;
        if(priority==0&&free<=reserve)return -1;
        if(index>=0)return index;
        if(oldest>=0){EvictedRoutineNumbers++;return oldest;}
        return -1;
    }
    void SizeNumber(NumberSlot slot)
    {
        float scale=PlayerAccessibility.FontPercent/100f;
        slot.text.fontSize=(slot.priority>=2?36:28)*scale;
        slot.text.fontStyle=slot.priority>=2?FontStyles.Bold:FontStyles.Normal;
        slot.text.margin=Vector4.zero;slot.meaning.fontSize=16*scale;
        var preferred=slot.text.GetPreferredValues();var tag=slot.meaning.gameObject.activeSelf?slot.meaning.GetPreferredValues():Vector2.zero;
        float tagHeight=tag.y>0?Mathf.Max(20*scale,tag.y):0;
        slot.size=new Vector2(Mathf.Max(48,Mathf.Max(preferred.x,tag.x)+14),Mathf.Max(36,preferred.y+tagHeight+6));
        slot.text.margin=new Vector4(0,tagHeight,0,0);
        slot.text.rectTransform.sizeDelta=slot.size;
        var r=slot.meaning.rectTransform;r.anchorMin=new Vector2(0,1);r.anchorMax=Vector2.one;r.pivot=new Vector2(.5f,1);r.sizeDelta=new Vector2(0,tagHeight);r.anchoredPosition=new Vector2(0,-2);
        slot.placed=slot.suppressed=false;
    }
    void PrepareNumberLayout()
    {
        placedNumbers=0;exclusionCount=arena?.CombatHud==null?0:arena.CombatHud.CopyNumberExclusions(numberRoot,numberExclusions);
        if(arena!=null)exclusionCount=arena.CopyVitalNumberExclusions(numberRoot,numberExclusions,exclusionCount);
        bool language=numberLocale!=GameText.Locale;
        if(numberFontPercent==PlayerAccessibility.FontPercent&&!language)return;numberFontPercent=PlayerAccessibility.FontPercent;numberLocale=GameText.Locale;
        foreach(var slot in numbers)if(slot.life>0){if(language)slot.meaning.text=NumberMeaning(slot.kind);SizeNumber(slot);}
    }
    void PlaceNumber(NumberSlot slot)
    {
        var p=cameraView==null?new Vector3(.5f,.5f,1):cameraView.WorldToViewportPoint(slot.point);
        bool visible=p.z>0&&p.x>0&&p.x<1&&p.y>0&&p.y<1;
        Rect bounds=numberRoot.rect;bounds.xMin+=8;bounds.xMax-=8;bounds.yMin+=8;bounds.yMax-=8;
        float age=slot.duration-slot.life;
        float rise=PlayerAccessibility.ReduceMotion?0:Mathf.Clamp01(age/slot.duration)*(slot.priority>=2?9:14);
        // Safe-area coordinates, not full-screen anchors followed by unbounded offsets.
        var screen=arena!=null?arena.PresentationViewportToScreen(p):new Vector2(p.x*Screen.width,p.y*Screen.height);
        if(arena!=null&&arena.TryNumberScreenAnchor(slot.targetId,slot.size,out Vector2 attached))screen=attached;
        var rootCanvas=numberRoot.GetComponentInParent<Canvas>();var eventCamera=rootCanvas.renderMode==RenderMode.ScreenSpaceOverlay?null:rootCanvas.worldCamera;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(numberRoot,screen,eventCamera,out Vector2 anchor);visible&=numberRoot.rect.Contains(anchor);anchor.y+=rise+(slot.targetId==null?24:0);
        if(visible&&!slot.suppressed)
        {
            if(!slot.placed){slot.placed=CombatNumberReadability.TryLocal(anchor,slot.size,bounds,numberOccupied,placedNumbers,numberExclusions,exclusionCount,out slot.offset);if(!slot.placed)slot.suppressed=true;}
            else if(!CombatNumberReadability.Fits(new Rect(anchor+slot.offset-slot.size*.5f,slot.size),bounds,numberOccupied,placedNumbers,numberExclusions,exclusionCount))slot.suppressed=true;
        }
        Rect placement=new Rect(anchor+slot.offset-slot.size*.5f,slot.size);
        visible=visible&&slot.placed&&!slot.suppressed&&placedNumbers<numberOccupied.Length;
        slot.text.gameObject.SetActive(visible);
        if(!visible){if(!slot.culled){slot.culled=true;LayoutCulledNumbers++;}return;}
        numberOccupied[placedNumbers++]=placement;
        var r=slot.text.rectTransform;r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.anchoredPosition=placement.center;
        slot.text.rectTransform.localScale=Vector3.one*CombatNumberReadability.Scale(slot.kind,age,PlayerAccessibility.ReduceMotion||ReducedFlashes);
        slot.text.alpha=Mathf.Clamp01(slot.life/.16f);slot.meaning.alpha=slot.text.alpha;
    }
#if UNITY_EDITOR
    public Rect[] NumberRectsForValidation(){var copy=new Rect[placedNumbers];System.Array.Copy(numberOccupied,copy,placedNumbers);return copy;}
#endif
}
