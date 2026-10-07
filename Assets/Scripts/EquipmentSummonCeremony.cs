using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Short equipment counterpart, sharing the hero ceremony frame/portal/timing/confirmation.
/// Accepts awarded items only. Never rolls, pays, awards or mutates campaign state.
public sealed class EquipmentSummonCeremony : MonoBehaviour
{
    Canvas canvas;
    EquipmentDetailsUI details;
    CeremonyFrame frame;
    IReadOnlyList<EquipmentInstance> items;
    GameObject card;
    Action repeat;
    Action refreshed;
    int index;
    float elapsed;
    bool revealed, summary;
    public bool Busy => frame!=null&&frame.Root!=null;
    public bool ManualClock { get; set; }
    public bool Summary => summary;
    public float Duration=>CeremonyFrame.Duration(Busy?Grade(items[index]):1,true,PlayerAccessibility.ReduceMotion||SummonPresentationPreferences.Read(GameSaveService.Current).quick);
    public void Initialize(Canvas target, EquipmentDetailsUI itemDetails,Action onClose=null){canvas=target;details=itemDetails;refreshed=onClose;}
    public void Begin(IReadOnlyList<EquipmentInstance> results,Action onRepeat=null)
    {
        Close();if(results==null||results.Count==0)return;
        items=results;repeat=onRepeat;index=0;summary=false;
        frame=CeremonyFrame.Create(canvas,"EquipmentSummonCeremony",Next,SkipAll);
        GameEventBus.Publish(new EquipmentSummonPresentationStarted(results.Count));
        if(SummonPresentationPreferences.Read(GameSaveService.Current).skip)SkipAll();else ShowItem();
    }
    static int Grade(EquipmentInstance item)=>Mathf.Clamp((int)item.rank+1,1,7);
    void ShowItem()
    {
        if(card!=null){card.SetActive(false);Destroy(card);}
        elapsed=0;revealed=false;
        frame.Portal.Stars=Grade(items[index]);frame.Portal.HeroId=items[index].instanceId;frame.Portal.Reduced=PlayerAccessibility.ReduceMotion;
        frame.Portal.color=PlayerAccessibility.AdaptColor(EquipmentAppearanceView.RankColor(items[index].rank));frame.Portal.ResetReveal();
        frame.Heading.text=GameText.Get("summon.item.call");frame.Subtitle.text=GameText.Get("summon.item.arrival");
        frame.Position.text=(index+1)+" / "+items.Count;
        frame.Next.GetComponentInChildren<Text>().text=GameText.Get("summon.ceremony.reveal");
        card=EquipmentRevealCard.Create(frame.Stage,items[index],false,ShowDetails);
        SummonResultsView.Stretch(card.transform as RectTransform,new Vector2(.22f,.02f),new Vector2(.78f,.98f));
        card.SetActive(false);
    }
    void Update()
    {
        if(!Busy||ManualClock||summary||details!=null&&details.Visible)return;
        elapsed+=Time.unscaledDeltaTime;Evaluate(elapsed/Duration);
        if(elapsed>Duration+.65f)Next();
    }
    public void Evaluate(float progress)
    {
        if(!Busy||summary)return;progress=Mathf.Clamp01(progress);int grade=Grade(items[index]);
        frame.Animate(progress*Duration,progress,grade);
        float revealAt=CeremonyFrame.RevealPoint(grade,PlayerAccessibility.ReduceMotion);
        if(progress>=revealAt&&!revealed)
        {
            revealed=true;var item=items[index];card.SetActive(true);
            frame.Heading.text=item.displayName;frame.Subtitle.text=EquipmentGachaRules.RankTag(item)+"  •  "+GameText.LocalizeLiteral(EquipmentGachaRules.KindText(item));
            frame.Next.GetComponentInChildren<Text>().text=GameText.Get("summon.ceremony.next");
            GameEventBus.Publish(new EquipmentSummonPresentationCue(item.instanceId,item.rank,PlayerAccessibility.ReduceMotion));
        }
        if(revealed)card.transform.localScale=PlayerAccessibility.ReduceMotion?Vector3.one:Vector3.one*Mathf.Lerp(.75f,1,Mathf.SmoothStep(0,1,(progress-revealAt)/(1-revealAt)));
    }
    public void Next()
    {
        if(!Busy)return;if(summary){Close();return;}
        if(!revealed){Evaluate(1);elapsed=Duration;return;}
        if(index+1<items.Count){index++;ShowItem();}else SkipAll();
    }
    public void SkipAll()
    {
        if(!Busy||summary)return;
        summary=true;frame.Portal.gameObject.SetActive(false);
        if(card!=null){card.SetActive(false);Destroy(card);card=null;}
        int best=0;for(int i=1;i<items.Count;i++)if((int)items[i].rank*4+(int)items[i].rankModifier>(int)items[best].rank*4+(int)items[best].rankModifier)best=i;
        frame.Heading.text=GameText.Get("summon.item.complete");frame.Subtitle.text=GameText.Get("summon.item.summary");
        frame.Position.text=items.Count.ToString();frame.Complete(repeat);
        var content=frame.SummaryRow(out ScrollRect scroll,items.Count==1);
        var order=SummonResultLayout.Order(items.Count,i=>(int)items[i].rank*4+(int)items[i].rankModifier);
        for(int n=0;n<order.Length;n++)
        {
            int i=order[n];
            var entry=EquipmentRevealCard.Create(content,items[i],items.Count>1&&i==best,ShowDetails);
            var layout=entry.AddComponent<LayoutElement>();layout.minWidth=240;layout.preferredWidth=items.Count==1?400:280;
        }
        frame.FocusButton(scroll,Array.IndexOf(order,best));Canvas.ForceUpdateCanvases();scroll.horizontalNormalizedPosition=0;
    }
    public void ReportRepeatUnavailable(string message) { if (Busy) frame.Subtitle.text = message; }
    void ShowDetails(EquipmentInstance item)=>details?.ShowFromSummon(item);
    public void Close()
    {bool wasBusy=Busy;details?.Hide();frame?.Close();frame=null;items=null;card=null;repeat=null;if(wasBusy)refreshed?.Invoke();}
    void OnDisable()=>Close();
}
public readonly struct EquipmentSummonPresentationStarted
{ public readonly int count; public EquipmentSummonPresentationStarted(int value){count=value;} }
public readonly struct EquipmentSummonPresentationCue
{
    public readonly string itemId;public readonly EquipmentRank rank;public readonly bool reducedFlashes;
    public EquipmentSummonPresentationCue(string id,EquipmentRank value,bool reduced){itemId=id;rank=value;reducedFlashes=reduced;}
}
