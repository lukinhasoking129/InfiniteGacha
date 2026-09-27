using UnityEngine;

public sealed partial class CombatPresentationController
{
    struct DisplayEvent { public int type, amount; public string actor, target; public bool critical, bossFinal;public CombatUnit source,victim; }
    DisplayEvent[] pending;
    int queueCount;
    void Subscribe()
    {
        if (subscribed) return; subscribed=true;
        GameEventBus.Subscribe<HeroHit>(Hit); GameEventBus.Subscribe<CriticalHit>(Critical);
        GameEventBus.Subscribe<HeroNearDeath>(NearDeath); GameEventBus.Subscribe<HeroDied>(Death);
        GameEventBus.Subscribe<SkillCast>(Cast); GameEventBus.Subscribe<SkillAwakened>(Awakened);
        GameEventBus.Subscribe<FloorEntered>(Entered);
    }
    void Unsubscribe()
    {
        if(!subscribed)return; subscribed=false;
        GameEventBus.Unsubscribe<HeroHit>(Hit); GameEventBus.Unsubscribe<CriticalHit>(Critical);
        GameEventBus.Unsubscribe<HeroNearDeath>(NearDeath); GameEventBus.Unsubscribe<HeroDied>(Death);
        GameEventBus.Unsubscribe<SkillCast>(Cast); GameEventBus.Unsubscribe<SkillAwakened>(Awakened);
        GameEventBus.Unsubscribe<FloorEntered>(Entered);
    }
    void Queue(DisplayEvent e) { if(!EffectsEnabled)return; if(queueCount>=pending.Length){DroppedEvents++;return;} pending[queueCount++]=e; }
    void Hit(HeroHit e)
    {
        var target=Unit(e.victimId);var mission=owner==null || owner.Expedition==null?run:owner.Expedition.Run;
        // Keep the factual unit reference until drain: a killing blow can remove
        // the victim from the next wave before presentation samples the queue.
        Queue(new DisplayEvent { type=0,actor=e.attackerId,target=e.victimId,amount=e.damage,source=Unit(e.attackerId),victim=target,
            bossFinal=target!=null && target.enemy && target.hp<=0 && mission!=null && mission.currentRoomType==TowerRoomType.Boss });
    }
    void Critical(CriticalHit e)
    {
        // CriticalHit follows HeroHit in the same logical tick; upgrade it, never display twice.
        for(int i=queueCount-1;i>=0;i--) if(pending[i].type==0 && pending[i].actor==e.attackerId && pending[i].target==e.victimId)
        { pending[i].critical=true; return; }
    }
    void NearDeath(HeroNearDeath e) { Queue(new DisplayEvent { type=1,target=e.heroId }); }
    void Death(HeroDied e) { Queue(new DisplayEvent { type=1,target=e.heroId }); }
    void Cast(SkillCast e) { Queue(new DisplayEvent { type=2,actor=e.casterId }); }
    void Entered(FloorEntered e) { ResetPresentation(); }
    void Awakened(SkillAwakened e)
    {
        if(!EffectsEnabled)return;
        string name=e.heroId;
        string skillName=e.skillId;
        foreach(var hero in GameSaveService.Current.heroes) if(hero.instanceId==e.heroId)
        {name=hero.displayName;if(hero.abilities!=null)foreach(var ability in hero.abilities)if(ability.skillId==e.skillId){skillName=ability.displayName;break;}break;}
        LearnKey(e.heroId,e.skillId);
        ShowAlert(GameText.Get("combatFx.awakened",GameText.Arg("hero",name),GameText.Arg("skill",GameText.LocalizeLiteral(skillName))));
        Queue(new DisplayEvent { type=3,actor=e.heroId });
    }
    void DrainEvents()
    {
        for(int i=0;i<queueCount;i++)
        {
            var e=pending[i]; var attacker=Unit(e.actor)??e.source; var victim=Unit(e.target)??e.victim;
            if(e.type==0 && victim!=null)
            {
                var kind=e.amount<=0?CombatFxKind.Immune:e.critical?(victim.vitalStrike?CombatFxKind.Vital:CombatFxKind.Critical):CombatFxKind.Normal;
                Number(Position(victim)+Vector3.up*2.25f,e.amount,kind);
                SnapshotHit(victim,e.amount); ProcessedHits++;
                Vector3 point=Position(victim)+Vector3.up*1.15f;
                HeroWeapon weapon=attacker==null?HeroWeapon.Sword:attacker.weapon;
                Color color=e.critical?Profile.critical:Profile.normal;
                Slash(attacker,victim,color);
                Burst(point, victim.armor==HeroArmor.None?color:new Color(.85f,.95f,1),e.critical?14:7,.035f,4.5f);
                if(!ReducedFlashes) { Burst(point,Color.white,3,.14f,.7f,.1f);if(arena!=null)arena.ShowImpactFlash(victim.id); }
                if(!Preferences.noBlood && e.amount>0) Burst(point,new Color(.64f,.14f,.30f),4,.045f,1.7f,.3f);
                if(!ReducedShake) { if(realClock>=nextHitStop){TimeSource.HitStop(Profile.StopFor(weapon));nextHitStop=realClock+Profile.hitStopCooldown;} shakeStrength=e.critical?Profile.criticalShake:Profile.normalShake;shakeRemaining=.18f; }
                if(e.bossFinal || victim.enemy && victim.hp<=0 && run.currentRoomType==TowerRoomType.Boss) Drama(victim);
            }
            else if(e.type==1 && victim!=null) Drama(victim);
            else if((e.type==2 || e.type==3) && attacker!=null) SkillEffect(attacker,e.type==3);
            pending[i]=default;
        }
        queueCount=0;
    }
    CombatFxElement Element(CombatUnit unit)
    {
        if(unit.specialEffectId=="flame")return CombatFxElement.Fire;
        if(unit.specialEffectId=="frost")return CombatFxElement.Water;
        if(unit.specialEffectId=="poison")return CombatFxElement.Poison;
        if(unit.role==HeroRole.Support || unit.role==HeroRole.Guardian)return CombatFxElement.Support;
        foreach(var hero in GameSaveService.Current.heroes) if(hero.instanceId==unit.id)
        {
            switch(hero.magicAffinity) { case MagicAffinity.Fire:return CombatFxElement.Fire;case MagicAffinity.Water:return CombatFxElement.Water;
                case MagicAffinity.Wind:return CombatFxElement.Wind;case MagicAffinity.Earth:return CombatFxElement.Earth;
                case MagicAffinity.Space:return CombatFxElement.Space;case MagicAffinity.Light:return CombatFxElement.Divine; }
        }
        return CombatFxElement.Neutral;
    }
    void SkillEffect(CombatUnit unit,bool awakening)
    {
        var tag=awakening?CombatFxElement.Divine:Element(unit); Color color=CombatFxProfile.ElementColor(tag);
        float rank=Mathf.Clamp((int)unit.equipmentRank/4f,0,2);
        Ring(Position(unit)+Vector3.up*.08f,awakening?1.7f:1.05f+rank*.25f,color,16,.55f);
        TaggedSkill(Position(unit)+Vector3.up*.35f,tag,rank);
        if(tag==CombatFxElement.Space || tag==CombatFxElement.Wind) Ring(Position(unit)+Vector3.up*1.15f,.7f,color,12,.45f);
    }
}
