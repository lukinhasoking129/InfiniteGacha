using System;

public sealed partial class GameAudioEventRouter
{
    struct Contact
    {
        public string attacker, victim;
        public int floor, damage;
        public uint ticket;
        public HeroWeapon weapon;
        public string material;
        public bool sourceKnown, sourceHero, targetHero;
        public UnityEngine.Vector3 position;
        public bool spatial;
        public bool generic, matchedDamage, critical;
    }
    readonly Contact[] contacts = new Contact[128];
    int contactCount;
    uint nextContactTicket;
    uint ContactTicket(){unchecked{nextContactTicket++;if(nextContactTicket==0)nextContactTicket++;}return nextContactTicket;}
    public int CoalescedDamage { get; private set; }
    public int CoalescedCritical { get; private set; }
    public int ContactFeedback { get; private set; }
    public int OverflowedFacts { get; private set; }
    public int PendingFacts => contactCount;
    void ClearPending() { Array.Clear(contacts, 0, contactCount); contactCount = 0; }
    bool Paused => owner != null && owner.Expedition != null && owner.Expedition.SimulationPaused;
    void LateUpdate() { FlushContacts(); }
    void QueueHit(HeroHit fact)
    {
        if (Paused) return;
        if (contactCount >= contacts.Length) { OverflowedFacts++; return; }
        var position = CuePosition(fact.victimId, out bool spatial);
        var source=Unit(fact.attackerId);var target=Unit(fact.victimId);
        var view=PresentationArena;
        if(view!=null&&source!=null&&target!=null&&view.TryPresentationContact(target.id,view.PresentationPosition(target)-view.PresentationPosition(source),out var contactPoint))position=contactPoint;
        contacts[contactCount++] = new Contact { attacker = fact.attackerId, victim = fact.victimId,
            floor = fact.floor, damage = fact.damage, ticket=ContactTicket(), sourceKnown=source!=null, sourceHero=source!=null&&!source.enemy,
            targetHero=target!=null&&!target.enemy, weapon=source==null||source.fightingUnarmed?HeroWeapon.None:source.weapon,
            material=target==null?null:GameAudioMappings.KnownMaterialCue(target.armor), position=position, spatial=spatial };
    }
    void QueueDamage(HeroDamaged fact)
    {
        if (Paused) return;
        // MissionSimulation sends Hit -> Damaged -> Critical. Pair exactly once; standalone DoT remains audible.
        for (int i = contactCount - 1; i >= 0; i--)
        {
            ref Contact hit = ref contacts[i];
            if (!hit.generic && !hit.matchedDamage && hit.floor == fact.floor && hit.victim == fact.heroId && hit.damage == fact.damage)
            { hit.matchedDamage = true; CoalescedDamage++; return; }
        }
        if (contactCount >= contacts.Length) { OverflowedFacts++; return; }
        var position = CuePosition(fact.heroId, out bool spatial);
        var target=Unit(fact.heroId);
        contacts[contactCount++] = new Contact { generic = true, victim = fact.heroId,
            floor = fact.floor, damage = fact.damage, ticket=ContactTicket(), targetHero=target!=null&&!target.enemy, position=position, spatial=spatial };
    }
    void UpgradeCritical(CriticalHit fact)
    {
        if (Paused) return;
        for (int i = contactCount - 1; i >= 0; i--)
        {
            ref Contact hit = ref contacts[i];
            if (!hit.generic && !hit.critical && hit.floor == fact.floor && hit.attacker == fact.attackerId &&
                hit.victim == fact.victimId && hit.damage == fact.damage)
            { hit.critical = true; CoalescedCritical++; return; }
        }
        // A standalone official critical is still meaningful, but does not invent a weapon/material hit.
        Cue("combat.critical", fact.victimId, GameAudioRole.Critical);
    }
    void FlushContacts()
    {
        if (Paused) { ClearPending(); return; }
        // Same-rendered-frame coalescing, not an animation timer. Important contacts get first admission.
        for (int pass = 0; pass < 2; pass++) for (int i = 0; i < contactCount; i++)
        {
            ref Contact hit = ref contacts[i]; if (hit.critical != (pass == 0)) continue;
            ContactFeedback++;
            if (hit.damage <= 0)
            {
                // Typed facts do not tell immunity/miss/block apart. Quiet neutral acknowledgment only.
                ContactCue(hit,"combat.damage", GameAudioRole.Contact, .20f, 1, .065f);
                continue;
            }
            HeroWeapon weapon = hit.weapon;
            if(hit.sourceKnown&&!hit.generic&&(weapon==HeroWeapon.Pistol||weapon==HeroWeapon.Crossbow))
            {
                var origin=DischargePosition(hit,out bool spatial);
                GameEventBus.Publish(new AudioCueRequested(GameAudioMappings.WeaponCue(weapon),origin,spatial,GameAudioRole.Discharge,hit.attacker,.65f,ticket:hit.ticket));
            }
            string id = hit.generic || !hit.sourceKnown ? "combat.damage" : GameAudioMappings.WeaponCue(weapon);
            ContactCue(hit,id, hit.critical ? GameAudioRole.Critical : GameAudioRole.Contact,
                hit.critical ? 1 : .65f, GameAudioMixPolicy.WeaponPitch(weapon) * (hit.critical ? .90f : 1),
                GameAudioMixPolicy.ContactDuration(weapon) * (hit.critical ? 1.30f : 1));
            // Critical is a different primary envelope/pitch, NOT a second full generic impact.
            if (!hit.generic && hit.material != null)
                ContactCue(hit,hit.material,
                    GameAudioRole.Resonance, 1, 1, .18f, .10f);
            if (hit.sourceHero) Reaction(hit.attacker, HeroReactionKind.Effort);
            if (hit.targetHero) Reaction(hit.victim, HeroReactionKind.Pain);
        }
        ClearPending();
    }
    void ContactCue(Contact hit, string id, GameAudioRole role, float gain=1, float pitch=1, float duration=0, float offset=0)
    {
        if(id!=null)GameEventBus.Publish(new AudioCueRequested(id,hit.position,hit.spatial,role,hit.attacker??hit.victim,gain,pitch,duration,offset,hit.ticket));
    }
}
