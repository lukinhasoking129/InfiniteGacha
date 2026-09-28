using System;
using UnityEngine;
using UnityEngine.UI;

/// Read-only, clocked by logical countdowns. Never pauses or rescues a unit.
public sealed class MortalityHud : MonoBehaviour
{
    ExpeditionController owner;
    Text warning, hint;
    GameObject panel;
    int shownSeconds=-1;
    int shownMode=-1,shownPenalty=-1;
    string shownId,shownLocale;
    public void Initialize(ExpeditionController expedition, Canvas canvas, Font font)
    {
        owner=expedition;
        var safe=new GameObject("MortalitySafeArea",typeof(RectTransform),typeof(SafeAreaInset));
        safe.layer=canvas.gameObject.layer;safe.transform.SetParent(canvas.transform,false);
        panel=new GameObject("NearDeathWarning",typeof(RectTransform),typeof(Canvas),typeof(Image));
        panel.layer=canvas.gameObject.layer;panel.transform.SetParent(safe.transform,false);
        var rect=(RectTransform)panel.transform;rect.anchorMin=new Vector2(.025f,.77f);rect.anchorMax=new Vector2(.72f,.895f);rect.offsetMin=rect.offsetMax=Vector2.zero;
        var overlay=panel.GetComponent<Canvas>();overlay.overrideSorting=true;overlay.sortingOrder=330;
        var background=panel.GetComponent<Image>();background.color=new Color(.10f,.018f,.03f,.95f);background.raycastTarget=false;
        warning=Label("CriticalCountdown",font,.52f,.96f,23);hint=Label("CriticalHelp",font,.06f,.49f,17);
        AnimeUiPolish.AddVisibleFrame(rect,new Color(.92f,.40f,.43f));panel.SetActive(false);
    }
    Text Label(string name,Font font,float y0,float y1,int size)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(Text));go.layer=panel.layer;go.transform.SetParent(panel.transform,false);
        var text=go.GetComponent<Text>();text.font=font;text.fontSize=size;text.color=Color.white;text.raycastTarget=false;
        text.alignment=TextAnchor.MiddleLeft;text.resizeTextForBestFit=true;text.resizeTextMinSize=14;text.resizeTextMaxSize=size;
        var r=(RectTransform)go.transform;r.anchorMin=new Vector2(.025f,y0);r.anchorMax=new Vector2(.975f,y1);r.offsetMin=r.offsetMax=Vector2.zero;
        return text;
    }
    void LateUpdate()
    {
        MissionRun run=owner==null?null:owner.Run;
        CombatUnit critical=null;
        if(owner!=null && owner.ArenaOpen && MortalityRules.Enabled(run) && run.phase==MissionPhase.Active)
            foreach(var unit in run.heroes)
                if(unit!=null && !unit.dead && unit.nearDeath && (critical==null || unit.bleedOutTime<critical.bleedOutTime))critical=unit;
        int mode=0;
        if(critical==null && owner!=null && owner.ArenaOpen && MortalityRules.Enabled(run) && run.phase==MissionPhase.Active)
            foreach(var unit in run.heroes)
                if(unit!=null && !unit.dead && unit.hp>0 && (unit.refusesTarget || unit.mentalState==MentalState.Despair || unit.mentalState==MentalState.Fury))
                { critical=unit;mode=unit.mentalState==MentalState.Fury?3:unit.refusesTarget?1:2;break; }
        panel.SetActive(critical!=null);
        if(critical==null){shownId=null;return;}
        int seconds=mode==0?(int)Math.Ceiling(critical.bleedOutTime):mode==3?(int)Math.Ceiling(critical.furyRemaining):0;
        int penalty=MissionMentalRules.Penalty(critical);
        if(shownId==critical.id && shownSeconds==seconds && shownMode==mode && shownPenalty==penalty && shownLocale==GameText.Locale)return;
        shownId=critical.id;shownSeconds=seconds;shownMode=mode;shownPenalty=penalty;shownLocale=GameText.Locale;
        string state=mode==1?"refusal":mode==2?"despair":"fury";
        warning.text=GameText.Get(mode==0?"mortality.critical":"mental.warning."+state,GameText.Arg("name",critical.name),GameText.Arg("seconds",seconds),GameText.Arg("penalty",penalty));
        hint.text=GameText.Get(mode==0?"mortality.criticalHelp":"mental.warning."+state+"Help");
    }
    void OnDestroy(){if(panel!=null)Destroy(panel.transform.parent.gameObject);}
}
