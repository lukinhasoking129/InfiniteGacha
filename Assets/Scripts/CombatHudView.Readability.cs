using UnityEngine;
using UnityEngine.UI;

public sealed partial class CombatHudView
{
    RectTransform targetTrack;CombatHealthReadout targetReadout;
    readonly CombatCommandCue[] commandCues=new CombatCommandCue[17];
    readonly Button[] cueButtons=new Button[17];readonly float[] cueUntil=new float[17];int cueCount;
    void BuildReadability()
    {
        targetTrack=Plate("TargetHP",targetPlate);targetTrack.GetComponent<Image>().raycastTarget=false;
        var fill=Plate("Fill",targetTrack).GetComponent<Image>();fill.raycastTarget=false;fill.color=new Color(1,.77f,.37f);
        RosterUiElements.Stretch(fill.rectTransform);targetReadout=new CombatHealthReadout(fill);targetTrack.gameObject.SetActive(false);
        foreach(var b in orderButtons)BuildCommandCue(b);foreach(var b in quickButtons)BuildCommandCue(b);foreach(var b in formationButtons)BuildCommandCue(b);BuildCommandCue(formationToggle);
    }
    void BuildCommandCue(Button button)
    {
        if(button==null)return;var r=RosterUiElements.Rect("CommandResponse",button.transform);RosterUiElements.Stretch(r);
        var cue=r.gameObject.AddComponent<CombatCommandCue>();cue.raycastTarget=false;cue.enabled=false;
        cueButtons[cueCount]=button;commandCues[cueCount++]=cue;
    }
    void Cue(Button button,bool accepted)
    {for(int i=0;i<cueCount;i++)if(cueButtons[i]==button){cueUntil[i]=Time.unscaledTime+.65f;commandCues[i].Show(accepted,.85f);}}
    void CueOrder(SquadOrder order,bool accepted)
    {
        int id=(int)order;if(id<0||id>=orderButtons.Length)return;Cue(orderButtons[id],accepted);
        if(touch)for(int i=0;i<4;i++)if(preferences.shortcuts[i]==id)Cue(quickButtons[i],accepted);
    }
    void CueFormation(bool accepted)
    {var mission=controller.Run;if(mission==null)return;int id=(int)mission.formation;if(id>=0&&id<formationButtons.Length)Cue(formationButtons[id],accepted);Cue(formationToggle,accepted);}
    void TickCommandCues()
    {for(int i=0;i<cueCount;i++)if(commandCues[i].enabled){float remaining=cueUntil[i]-Time.unscaledTime;commandCues[i].Show(commandCues[i].Accepted,Mathf.Clamp01(remaining/.18f)*.85f);}}
    void ClearCommandCues()
    {for(int i=0;i<cueCount;i++){cueUntil[i]=0;if(commandCues[i]!=null)commandCues[i].enabled=false;}targetReadout?.State.Clear();}
    void BuildRowReadability(Row row)
    {
        row.signal=Plate("StateSignal",row.root).GetComponent<Image>();row.signal.raycastTarget=false;
        row.glyph=Caption("StateGlyph",row.root,20);row.glyph.fontStyle=FontStyle.Bold;row.glyph.alignment=TextAnchor.MiddleCenter;
        row.glyph.gameObject.SetActive(false);row.signal.enabled=false;
    }
    void RowReadability(Row row,CombatUnit unit,string condition,bool selected)
    {
        bool marked=condition!=null||selected||unit.id==run.controlledId;
        Color signal=unit.dead?new Color(.62f,.67f,.71f):unit.nearDeath||unit.hp<=0?new Color(1,.69f,.35f):condition!=null?new Color(.98f,.76f,.48f):Accent;
        row.signal.enabled=marked;row.signal.color=signal;row.glyph.color=signal;
        Set(row.glyph,unit.dead?"×":unit.nearDeath||unit.hp<=0?"!":condition!=null?"•":"›");row.glyph.gameObject.SetActive(marked);
        row.root.GetComponent<Image>().color=unit.dead?new Color(.035f,.04f,.05f,.94f):unit.nearDeath||unit.hp<=0?new Color(.12f,.045f,.025f,.95f):Ink;
        row.health.color=unit.dead?new Color(.5f,.54f,.56f):unit.nearDeath?new Color(1,.69f,.35f):new Color(.43f,.78f,.62f);
    }
    void LayoutRowReadability(Row row,float fontScale,float left,float height)
    {
        Place(row.signal,0,2,3,height-4);Place(row.glyph,6,4,20,24*fontScale);
        Place(row.label,29,4,left-49,24*fontScale);
    }
    void UpdateTargetReadout(CombatUnit unit,bool animate)
    {
        targetTrack.gameObject.SetActive(unit!=null);
        if(unit==null){targetReadout.State.Clear();return;}
        targetReadout.Sample(unit,healthClock,animate);
    }
}
