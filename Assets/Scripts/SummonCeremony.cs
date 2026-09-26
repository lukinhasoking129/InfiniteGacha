using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Plays an immutable result list. Never generates heroes, saves rewards or reads campaign RNG.
public sealed partial class SummonCeremony : MonoBehaviour
{
    Canvas canvas;
    GameObject root, cardObject;
    RectTransform stage;
    RawImage silhouette;
    Text heading, subtitle, position;
    Button next;
    SummonPortalGraphic portal;
    SummonPresentationAudio audioHooks;
    PreviewRenderer.PreviewHandle preview;
    IReadOnlyList<HeroInstance> heroes;
    Action closed;
    int index;
    float elapsed;
    Vector3 cameraStart;
    bool revealed, summary;
    public bool Busy => root != null;
    public bool ManualClock { get; set; }
    public int CurrentIndex => index;
    public float Duration => PlayerAccessibility.ReduceMotion ? 1.3f : 2f + heroes[index].starGrade*.35f;

    public void Initialize(Canvas target)
    {
        canvas=target;
        audioHooks=gameObject.AddComponent<SummonPresentationAudio>();
    }
    public void Begin(IReadOnlyList<HeroInstance> results, Action onClosed = null)
    {
        Close();
        if(results==null||results.Count==0)return;
        heroes=results; closed=onClosed; index=0; summary=false;
        root=SummonUiElements.Modal("SummonCeremony",canvas);
        RectTransform safe=SummonUiElements.Rect("SafeContent",root.transform,Vector2.zero,Vector2.one);
        safe.gameObject.AddComponent<SafeAreaInset>();
        heading=SummonUiElements.Label("CeremonyHeading",safe,new Vector2(.08f,.86f),new Vector2(.78f,.96f),"",34);
        subtitle=SummonUiElements.Label("CeremonySubtitle",safe,new Vector2(.10f,.12f),new Vector2(.90f,.20f),"",23);
        position=SummonUiElements.Label("CeremonyPosition",safe,new Vector2(.02f,.02f),new Vector2(.22f,.09f),"",19);
        stage=SummonUiElements.Rect("Stage",safe,new Vector2(.22f,.22f),new Vector2(.78f,.85f));
        portal=SummonUiElements.Rect("Portal",stage,Vector2.zero,Vector2.one).gameObject.AddComponent<SummonPortalGraphic>();
        portal.raycastTarget=false;
        silhouette=SummonUiElements.Rect("Silhouette",stage,new Vector2(.19f,.02f),new Vector2(.81f,.98f)).gameObject.AddComponent<RawImage>();
        var aspect=silhouette.gameObject.AddComponent<AspectRatioFitter>();aspect.aspectMode=AspectRatioFitter.AspectMode.FitInParent;aspect.aspectRatio=1;
        silhouette.raycastTarget=false;
        next=SummonUiElements.Button("NextReveal",safe,new Vector2(.75f,.02f),new Vector2(.97f,.10f),GameText.Get("summon.ceremony.next"),Next);
        SummonUiElements.Button("SkipAll",safe,new Vector2(.80f,.88f),new Vector2(.97f,.96f),GameText.Get("summon.ceremony.skip"),SkipAll);
        ShowHero();
    }
    void ShowHero()
    {
        ReleasePreview();
        if(cardObject!=null){cardObject.SetActive(false);Destroy(cardObject);cardObject=null;}
        elapsed=0;revealed=false;
        HeroInstance hero=heroes[index];
        portal.gameObject.SetActive(true);silhouette.gameObject.SetActive(true);
        portal.Stars=hero.starGrade;portal.HeroId=hero.instanceId;portal.Reduced=PlayerAccessibility.ReduceMotion;
        portal.ResetReveal();
        portal.color=PlayerAccessibility.AdaptColor(ResultSlot.RarityColor(hero.starGrade));
        heading.text=GameText.Get("summon.ceremony.call");
        subtitle.text=GameText.Get("summon.ceremony.arrival");
        position.text=(index+1)+" / "+heroes.Count;
        if(PreviewRenderer.Instance!=null)
        {
            preview=PreviewRenderer.Instance.CreateHeroPreview(hero,silhouette,512,1,new Color(.012f,.02f,.045f,0));
            if(preview!=null){cameraStart=preview.cam.transform.position;preview.cam.allowMSAA=true;}
        }
        silhouette.color=new Color(.06f,.07f,.10f,1);
    }
    void Update()
    {
        if(!Busy||summary||ManualClock)return;
        elapsed+=Time.unscaledDeltaTime;
        Evaluate(elapsed/Duration);
        if(elapsed>=Duration+.65f)Next();
    }
    public void Evaluate(float progress)
    {
        if(!Busy||summary)return;
        progress=Mathf.Clamp01(progress);
        portal.Animate(elapsed);
        if(preview!=null&&!PlayerAccessibility.ReduceMotion)
            preview.cam.transform.position=cameraStart+preview.cam.transform.forward*(-.65f*(1-Mathf.SmoothStep(0,1,progress)));
        if(progress>=.50f&&!revealed)
        {
            revealed=true;
            HeroInstance hero=heroes[index];
            heading.text=hero.displayName;
            subtitle.text=GameText.LocalizeLiteral(HeroClassRules.DisplayClass(hero))+"  •  "+hero.Stars;
            audioHooks.Reveal(hero);
        }
        silhouette.color=progress<.5f?new Color(.06f,.07f,.10f,1):Color.white;
        if(progress>=.76f&&cardObject==null)
        {
            ReleasePreview();silhouette.gameObject.SetActive(false);
            var card=SummonHeroCard.Create(stage,heroes[index],false);
            cardObject=card.gameObject;
            SummonResultsView.Stretch(card.transform as RectTransform,new Vector2(.24f,0),new Vector2(.76f,1));
        }
        if(cardObject!=null)
            cardObject.transform.localScale=PlayerAccessibility.ReduceMotion?Vector3.one:
                new Vector3(Mathf.Max(.02f,Mathf.Sin(Mathf.Clamp01((progress-.76f)/.24f)*Mathf.PI/2)),1,1);
    }
    public void Next()
    {
        if(!Busy)return;
        if(summary){Close();return;}
        if(index+1<heroes.Count){index++;ShowHero();}else SkipAll();
    }
    public void SkipAll()
    {
        if(!Busy||summary)return;
        summary=true;ReleasePreview();
        portal.gameObject.SetActive(false);silhouette.gameObject.SetActive(false);
        if(cardObject!=null){cardObject.SetActive(false);Destroy(cardObject);cardObject=null;}
        BuildSummary();
    }
    public void Close()
    {
        ReleasePreview();
        if(root!=null){root.SetActive(false);Destroy(root);root=null;}
        heroes=null;cardObject=null;
        Action callback=closed;closed=null;callback?.Invoke();
    }
    void ReleasePreview()
    { if(preview!=null)PreviewRenderer.Instance?.ReleasePreview(preview);preview=null; }
    void OnDisable()=>Close();
}
