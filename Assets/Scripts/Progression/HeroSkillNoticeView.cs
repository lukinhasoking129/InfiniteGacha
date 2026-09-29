using UnityEngine;
using UnityEngine.UI;

/// <summary>Presentation-only pooled notice; never advances logical time or campaign randomness.</summary>
public sealed class HeroSkillNoticeView : MonoBehaviour
{
    Text caption;
    GameObject panel;
    float hideAt;
    public string LastNotice { get; private set; }
    public int NoticesShown { get; private set; }
    public void Initialize(Canvas canvas,Font font)
    {
        if(canvas==null)return;
        var root=new GameObject("HeroSkillNotices",typeof(RectTransform));root.transform.SetParent(canvas.transform,false);root.layer=canvas.gameObject.layer;
        var rect=(RectTransform)root.transform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
        var overlay=root.AddComponent<Canvas>();overlay.overrideSorting=true;overlay.sortingOrder=960;
        root.AddComponent<SafeAreaInset>();
        panel=new GameObject("SkillNoticePanel",typeof(RectTransform));panel.transform.SetParent(root.transform,false);panel.layer=root.layer;
        rect=(RectTransform)panel.transform;rect.anchorMin=new Vector2(.20f,.77f);rect.anchorMax=new Vector2(.80f,.94f);rect.offsetMin=rect.offsetMax=Vector2.zero;
        var background=panel.AddComponent<Image>();background.color=new Color(.025f,.08f,.14f,.98f);background.raycastTarget=false;
        var border=panel.AddComponent<Outline>();border.effectColor=new Color(.4f,.86f,1);border.effectDistance=new Vector2(1,-1);
        var label=new GameObject("SkillNotice",typeof(RectTransform));label.transform.SetParent(panel.transform,false);label.layer=panel.layer;
        rect=(RectTransform)label.transform;rect.anchorMin=new Vector2(.04f,.08f);rect.anchorMax=new Vector2(.96f,.92f);rect.offsetMin=rect.offsetMax=Vector2.zero;
        caption=label.AddComponent<Text>();caption.font=font;caption.fontSize=24;caption.resizeTextForBestFit=true;caption.resizeTextMinSize=17;caption.resizeTextMaxSize=24;
        caption.alignment=TextAnchor.MiddleCenter;caption.color=Color.white;caption.raycastTarget=false;panel.SetActive(false);
        GameEventBus.Subscribe<SkillAwakened>(Learned);GameEventBus.Subscribe<SkillCombined>(Combined);
    }
    void Learned(SkillAwakened e)=>Show(e.heroId,e.skillId,false);
    void Combined(SkillCombined e)=>Show(e.heroId,e.skillId,true);
    void Show(string id,string skillId,bool combined)
    {
        if(panel==null)return;var h=GameSaveService.Current.heroes.Find(x=>x!=null && x.instanceId==id);
        if(h==null)return;var skill=h.abilities?.Find(x=>x!=null && x.skillId==skillId);if(skill==null)return;
        LastNotice=ProgressionText.Format(combined?"combinedSkill":"newSkill",GameText.Arg("hero",h.displayName),GameText.Arg("skill",skill.displayName));
        caption.text=LastNotice;panel.SetActive(true);hideAt=Time.unscaledTime+5;NoticesShown++;
    }
    void Update(){if(panel!=null && panel.activeSelf && Time.unscaledTime>=hideAt)panel.SetActive(false);}
    void OnDestroy(){GameEventBus.Unsubscribe<SkillAwakened>(Learned);GameEventBus.Unsubscribe<SkillCombined>(Combined);if(panel!=null)Destroy(panel.transform.parent.gameObject);}
}
