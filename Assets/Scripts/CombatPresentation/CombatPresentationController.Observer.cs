using UnityEngine;

public sealed partial class CombatPresentationController
{
    struct Snapshot {public string id;public int hp,maxHp,hitAmount;public bool broken,berserk,nearDeath,dead,windup;public Vector3 position;public float nextStep;}
    readonly Snapshot[] snapshots=new Snapshot[192];int snapshotCount;
    float protectionAt;
    int SnapshotIndex(CombatUnit unit)
    {
        for(int i=0;i<snapshotCount;i++)if(snapshots[i].id==unit.id)return i;
        if(snapshotCount>=snapshots.Length)return -1;
        int index=snapshotCount++;snapshots[index]=new Snapshot {id=unit.id,hp=unit.hp,maxHp=unit.maxHp,broken=unit.weaponBroken,berserk=unit.berserkActive,position=Position(unit),dead=unit.dead,nearDeath=unit.nearDeath};return index;
    }
    void SnapshotHit(CombatUnit unit,int damage) {int index=SnapshotIndex(unit);if(index>=0)snapshots[index].hitAmount+=damage;}
    void ObserveUnits()
    {
        if(run==null)return;
        for(int i=0;i<run.heroes.Count;i++)Observe(run.heroes[i]);
        for(int i=0;i<run.enemies.Count;i++)Observe(run.enemies[i]);
        if(TimeSource.Clock>=protectionAt && arena!=null && arena.TryProtectedPosition(out Vector3 point))
        {protectionAt=TimeSource.Clock+.45f;Ring(point+Vector3.up*.12f,1.35f,CombatFxProfile.ElementColor(CombatFxElement.Support),12,.5f);}
    }
    void Observe(CombatUnit unit)
    {
        int index=SnapshotIndex(unit);if(index<0)return;ref Snapshot s=ref snapshots[index];Vector3 point=Position(unit);
        int delta=s.hp-unit.hp;
        // A capacity change alone does not prove healing or additional damage.
        if(s.maxHp==unit.maxHp&&delta<0)EmitNumber(point+Vector3.up*2.25f,-delta,CombatFxKind.Heal,0,unit.id);
        else if(s.maxHp==unit.maxHp&&delta>s.hitAmount && unit.bleeding)EmitNumber(point+Vector3.up*2.25f,delta-s.hitAmount,CombatFxKind.Bleeding,0,unit.id);
        if(!s.broken && unit.weaponBroken)Burst(point+Vector3.up, new Color(.68f,.76f,.88f),18,.065f,3,.55f);
        if(!s.berserk && unit.berserkActive){Drama(unit);Ring(point,.85f,new Color(1,.28f,.45f),14,.6f);}
        if(s.berserk && !unit.berserkActive && unit.berserkCrashRemaining>0)
        {Ring(point,.75f,new Color(.56f,.61f,.79f),8,.5f);ShowAlert(GameText.Get("combatFx.exhausted",GameText.Arg("hero",unit.name)));}
        if((!s.dead && unit.dead || !s.nearDeath && unit.nearDeath) && !unit.enemy)Drama(unit);
        bool winding=unit.enemy && !string.IsNullOrEmpty(unit.pendingTargetId) && unit.windup>0;
        if(winding && !s.windup)
        {
            // Display the existing committed windup; no prediction and no hidden extra attack.
            Color warning=unit.enemyCommander?new Color(1,.64f,.18f):new Color(1,.38f,.45f);
            Ring(point+Vector3.up*.1f,unit.enemyCommander?1.7f:1.1f,warning,16,Mathf.Clamp(unit.windup,.12f,.65f));
            // Keep the existing committed-windup warning, not a predicted weapon trajectory.
            var target=Unit(unit.pendingTargetId);if(!WeaponMotionEnabled&&target!=null)Slash(unit,target,warning);
        }
        if(unit.hp>0 && TimeSource.Clock>=s.nextStep && (point-s.position).sqrMagnitude>.13f)
        {Burst(point+Vector3.up*.08f,new Color(.73f,.69f,.55f,.5f),2,.11f,.3f,.32f);s.nextStep=TimeSource.Clock+.25f;s.position=point;}
        s.hp=unit.hp;s.maxHp=unit.maxHp;s.hitAmount=0;s.broken=unit.weaponBroken;s.berserk=unit.berserkActive;s.dead=unit.dead;s.nearDeath=unit.nearDeath;s.windup=winding;
    }
}
