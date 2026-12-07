using UnityEngine;

public sealed partial class CombatHudView
{
    float healthClock,lastHealthWall;MissionRun healthMission;string healthTarget;
    CombatUnit healthTargetUnit;int targetSignature,targetHp,targetMax;
    string HealthSummary(CombatUnit unit,string condition)
    {
        string hp="HP "+unit.hp+"/"+unit.maxHp;
        return condition==null?hp:hp+" · "+T(condition)+(unit.nearDeath?" · "+Mathf.CeilToInt(unit.bleedOutTime)+"s":"");
    }
    void RefreshImmediateHealth()
    {
        float wall=Time.unscaledTime;
        if(!ReferenceEquals(healthMission,run)){foreach(var r in rows.Values){r.readout?.State.Clear();r.signatureReady=false;}targetReadout?.State.Clear();healthMission=run;healthTarget=null;healthTargetUnit=null;lastHealthWall=wall;}
        var fx=CombatPresentationController.Instance;
        if(fx!=null)healthClock=fx.TimeSource.Clock;else if(!paused)healthClock+=Mathf.Max(0,wall-lastHealthWall);
        lastHealthWall=wall;bool animate=!PlayerAccessibility.ReduceMotion&&(fx==null||fx.EffectsEnabled);
        TickCommandCues();
        bool reflow=false;
        foreach(var u in run.heroes)if(rows.TryGetValue(u.id,out var row))
        {
            row.readout.Sample(u,healthClock,animate);
            bool deployed=TowerChallengeRules.IsDeployed(run,u),selected=quickInspection!=null&&quickInspection.gameObject.activeSelf&&inspectedId==u.id;
            string condition=CombatHudState.Condition(u);int signature=HealthSignature(u,condition,deployed,selected);
            if(row.signatureReady&&ReferenceEquals(row.vitalOwner,u)&&row.vitalSignature==signature&&row.presentedHp==u.hp&&row.presentedMax==u.maxHp)continue;
            row.signatureReady=true;row.vitalSignature=signature;row.vitalOwner=u;
            row.presentedHp=u.hp;row.presentedMax=u.maxHp;
            string state=HealthSummary(u,condition);
            if(!deployed)state=T("reserve")+" · "+state;
            if(preferences.details)state+="\nMP "+Mathf.FloorToInt(u.mana)+"/"+Mathf.FloorToInt(u.maxMana)+" · "+T("energy")+" "+Mathf.FloorToInt(u.energy);
            // Critical/HP text is never hidden behind the slow decorative band or the text throttle.
            string markers=(run.heroes.Count>0&&u.id==run.heroes[0].id?T("leader"):"")+(u.id==run.controlledId?" · "+T("controlled"):"")+(u.id==focusId?" · "+T("camera"):"");
            if(markers.Length>0)state+="\n"+markers.TrimStart(' ','·');Set(row.state,state);
            row.state.color=condition==null?new Color(.76f,.85f,.89f):new Color(1,.72f,.51f);
            Set(row.label,u.name);RowReadability(row,u,condition,selected);
            float font=PlayerAccessibility.FontPercent/100f;
            float needed=Mathf.Max((preferences.details?86:70)*font,row.state.preferredHeight+30*font+18);
            reflow|=Mathf.Abs(needed-row.root.rect.height)>1;
        }
        if(reflow)Layout();
        CombatUnit selectedTarget=null;foreach(var u in run.enemies)if(u.id==run.selectedEnemyId){selectedTarget=u;break;}
        UpdateTargetReadout(selectedTarget,animate);
        int targetState=selectedTarget==null?0:HealthSignature(selectedTarget,CombatHudState.Condition(selectedTarget),true,false);
        if(!ReferenceEquals(healthTargetUnit,selectedTarget)||targetSignature!=targetState||healthTarget!=run.selectedEnemyId||selectedTarget!=null&&(targetHp!=selectedTarget.hp||targetMax!=selectedTarget.maxHp))
        {
        healthTargetUnit=selectedTarget;targetSignature=targetState;
        targetHp=selectedTarget?.hp??0;targetMax=selectedTarget?.maxHp??0;
        Set(target,selectedTarget==null?T("noTarget"):GameText.Get("combat120.targetName",GameText.Arg("name",ShowEnemyNames?selectedTarget.name:T("unidentified"))));
        Set(targetHealth,selectedTarget==null?"":"HP "+selectedTarget.hp+"/"+selectedTarget.maxHp+(selectedTarget.hp<=0?" · "+T(CombatHudState.Condition(selectedTarget)??"down"):""));
        if(healthTarget!=run.selectedEnemyId){healthTarget=run.selectedEnemyId;target.fontStyle=selectedTarget==null?FontStyle.Normal:FontStyle.Bold;}
        if(target.preferredHeight>target.rectTransform.rect.height+1)Layout();
        }
        RefreshQuickInspection();
    }
    int HealthSignature(CombatUnit u,string condition,bool deployed,bool selected)
    {
        unchecked
        {
            int n=u.hp*397^u.maxHp;n=n*397^Mathf.FloorToInt(u.mana);n=n*397^Mathf.FloorToInt(u.maxMana);n=n*397^Mathf.FloorToInt(u.energy);
            n=n*397^(condition?.GetHashCode()??0);n=n*397^(u.nearDeath?Mathf.CeilToInt(u.bleedOutTime):0);n=n*397^(u.name?.GetHashCode()??0);
            n=n*397^(deployed?1:0);n=n*397^(selected?1:0);n=n*397^(u.id==run.controlledId?1:0);n=n*397^(u.id==focusId?1:0);
            n=n*397^(run.heroes.Count>0&&u.id==run.heroes[0].id?1:0);
            n=n*397^(preferences.details?1:0);n=n*397^GameText.Locale.GetHashCode();n=n*397^(ShowEnemyNames?1:0);return n;
        }
    }
}
