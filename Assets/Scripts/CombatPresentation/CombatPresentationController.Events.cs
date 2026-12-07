using UnityEngine;

public sealed partial class CombatPresentationController
{
    struct DisplayEvent
    {
        public int type, amount; public string actor,target;public bool critical,bossFinal,vital,killed,armored,metal;
        public CombatUnit source,victim;public CombatImpactSpec impact;public Vector3 direction;
    }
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
        var source=Unit(e.attackerId);
        Queue(new DisplayEvent { type=0,actor=e.attackerId,target=e.victimId,amount=e.damage,source=source,victim=target,
            impact=CombatImpactPolicy.For(source==null?HeroWeapon.Sword:source.weapon,source!=null,source!=null&&source.fightingUnarmed),
            direction=source==null||target==null?Vector3.right:(Position(target)-Position(source)).normalized,
            armored=target!=null&&target.armor!=HeroArmor.None,metal=target!=null&&GameAudioMappings.KnownMaterialCue(target.armor)=="impact.metal",vital=target!=null&&target.vitalStrike,killed=target!=null&&target.hp<=0,
            bossFinal=target!=null&&target.enemy&&target.hp<=0&&mission!=null&&mission.currentRoomType==TowerRoomType.Boss&&
                (mission.encounter!=null&&target.id==mission.encounter.bossId||target.enemyCommander) });
    }
    void Critical(CriticalHit e)
    {
        // CriticalHit follows HeroHit in the same logical tick; upgrade it, never display twice.
        for(int i=queueCount-1;i>=0;i--) if(pending[i].type==0&&!pending[i].critical&&pending[i].amount>0&&pending[i].actor==e.attackerId&&pending[i].target==e.victimId&&pending[i].amount==e.damage)
        { pending[i].critical=true;CriticalUpgrades++;return; }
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
        chosenPriority=-1;chosenWeight=0;frameImpactCount=0;
        for(int i=0;i<queueCount;i++)
        {
            var e=pending[i]; var attacker=Unit(e.actor)??e.source; var victim=Unit(e.target)??e.victim;
            if(e.type==0 && victim!=null)
            {
                var kind=e.amount<=0?CombatFxKind.NoDamage:e.critical?(e.vital?CombatFxKind.Vital:CombatFxKind.Critical):CombatFxKind.Normal;
                EmitNumber(Position(victim)+Vector3.up*2.25f,e.amount,kind,e.bossFinal?3:0,victim.id);
                SnapshotHit(victim,Mathf.Max(0,e.amount));ProcessedHits++;
                WeaponFact(attacker,victim);
                if(e.amount<=0)NeutralZeroHits++;
                if(e.bossFinal)Drama(victim);
            }
            else if(e.type==1 && victim!=null) Drama(victim);
            else if((e.type==2 || e.type==3) && attacker!=null){SkillEffect(attacker,e.type==3);if(e.type==2)WeaponFact(attacker,null);}
        }
        // Reserve contact budget for exceptional facts before routine simultaneous hits.
        // Numbers keep the factual event order and are never duplicated by CriticalHit.
        for(int priority=4;priority>=0;priority--)for(int i=0;i<queueCount;i++)
        {
            var e=pending[i];if(e.type!=0||Importance(e)!=priority)continue;
            var victim=Unit(e.target)??e.victim;if(victim==null)continue;
            if(e.amount>0)PresentImpact(e,victim);else ZeroContact(e,victim);
        }
        CommitCameraImpact();
        for(int i=0;i<queueCount;i++)pending[i]=default;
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
