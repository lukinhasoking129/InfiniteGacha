using System.Collections.Generic;
using UnityEngine;

/// <summary>Local pose sampling, driven exclusively by the owner's presentation clock.</summary>
public sealed class GoblinAnimationPlayer
{
    struct Pose { public Vector3 position, scale; public Quaternion rotation; }
    readonly GameObject target;
    readonly Transform[] bones;
    readonly Pose[] rest, from;
    readonly GoblinAnimationSet set;
    readonly SkinnedMeshRenderer[] renderers;
    readonly Bounds[] restBounds;
    bool active, hasClock, winding;
    float lastClock, started, blendStarted, phase, speed, movedAt = -10;
    float previousAttack, previousHit, windupDuration, recoveryUntil, hitUntil, sampleTime;
    Vector3 previousPosition;
    public string Motion { get; private set; } = "Idle";
    public bool Walking { get; private set; }
    public bool Active => active;
    public float SampleTime => sampleTime;
    public GoblinAnimationSet Set => set;
    const float Strike = .576f, Transition = .12f;

    public GoblinAnimationPlayer(GameObject target, Dictionary<string, Transform> skeleton, GoblinAnimationSet set)
    {
        this.target = target; this.set = set;
        var list = new List<Transform>();
        foreach (var entry in skeleton) if (entry.Key.StartsWith("Bone_", System.StringComparison.Ordinal)) list.Add(entry.Value);
        bones = list.ToArray(); rest = new Pose[bones.Length]; from = new Pose[bones.Length];
        for (int i = 0; i < bones.Length; i++) rest[i] = Read(bones[i]);
        renderers = target.GetComponentsInChildren<SkinnedMeshRenderer>(true); restBounds = new Bounds[renderers.Length];
        for (int i = 0; i < renderers.Length; i++) restBounds[i] = renderers[i].localBounds;
    }
    static Pose Read(Transform bone) => new Pose { position = bone.localPosition, rotation = bone.localRotation, scale = bone.localScale };
    static void Write(Transform bone, Pose pose)
    { bone.localPosition = pose.position; bone.localRotation = pose.rotation; bone.localScale = pose.scale; }
    public void Restore()
    {
        if (!active) return;
        for (int i = 0; i < bones.Length; i++) Write(bones[i], rest[i]);
        for (int i = 0; i < renderers.Length; i++) renderers[i].localBounds = restBounds[i];
        active = hasClock = false; Walking = false;
    }
    AnimationClip Clip(string motion)
    {
        switch (motion)
        {
            case "Walk": return set.walk; case "Run": return set.run;
            case "SwordSlash": return set.swordSlash; case "Hit": return set.hit;
            case "Collapse": return set.collapse; default: return set.idle;
        }
    }
    void Change(string motion, float clock)
    {
        if (Motion == motion) return;
        for (int i = 0; i < bones.Length; i++) from[i] = Read(bones[i]);
        Motion = motion; started = blendStarted = clock;
    }
    public void Apply(CombatUnit unit, float clock, Vector3 position)
    {
        bool reset = !active || !hasClock || clock < lastClock;
        if (reset)
        {
            active = hasClock = true; lastClock = started = clock; blendStarted = clock - Transition;
            previousPosition = position; phase = speed = previousAttack = previousHit = 0;
            recoveryUntil = hitUntil = movedAt = -10; winding = false; Motion = "Idle";
            // Conservative per-instance animation bounds, not an imported mesh edit.
            for (int i = 0; i < renderers.Length; i++)
                if (set.animatedBounds != null && i < set.animatedBounds.Length) renderers[i].localBounds = set.animatedBounds[i];
        }
        float dt = Mathf.Max(0, clock - lastClock);
        // The approved distances include the existing .78 goblin display scale.
        // Arena/preview parents may add scale (arena currently multiplies by1.18).
        // Account for that in stride, never change the actor or simulation speed.
        Vector3 lossy = target.transform.lossyScale;
        float strideScale = Mathf.Max(.001f, Mathf.Sqrt(Mathf.Abs(lossy.x * lossy.z)) / .78f);
        Vector3 delta = position - previousPosition; delta.y = 0;
        float distance = delta.magnitude;
        if (dt > 0)
        {
            if (distance > .0005f && unit.hp > 0) movedAt = clock;
            speed = Mathf.Lerp(speed, distance / dt, 1 - Mathf.Exp(-dt * 16));
        }
        Walking = unit.hp > 0 && clock - movedAt < .12f;
        bool pending = unit.hp > 0 && !string.IsNullOrEmpty(unit.pendingTargetId) && unit.windup > 0;
        bool strike = unit.attackEffect > previousAttack + .015f;
        bool hit = unit.flash > previousHit + .015f;
        if (pending && !winding) windupDuration = Mathf.Max(.05f, unit.windup);
        if (strike) recoveryUntil = clock + set.swordSlash.length - Strike;
        if (hit) hitUntil = clock + set.hit.length;
        // Pending windup is already an official state. No timers are written back.
        string desired = unit.hp <= 0 ? "Collapse" : clock < hitUntil ? "Hit" :
            pending || clock < recoveryUntil ? "SwordSlash" : Walking ?
            (speed / strideScale > (Motion == "Run" ? 1.35f : 1.65f) ? "Run" : "Walk") : "Idle";
        Change(desired, clock);
        if (hit && desired == "Hit") started = clock;
        var clip = Clip(Motion);
        if (Motion == "Walk" || Motion == "Run")
        {
            if (dt > 0) phase = Mathf.Repeat(phase + distance / ((Motion == "Run" ? set.runCycleDistance : set.walkCycleDistance) * strideScale), 1);
            sampleTime = phase * clip.length;
        }
        else if (Motion == "SwordSlash")
            sampleTime = pending ? Strike * Mathf.Clamp01(1 - unit.windup / windupDuration) :
                Mathf.Clamp(clip.length - (recoveryUntil - clock), Strike, clip.length);
        else sampleTime = Motion == "Idle" ? Mathf.Repeat(clock - started, clip.length) : Mathf.Min(clock - started, clip.length);
        clip.SampleAnimation(target, sampleTime);
        float blend = Mathf.SmoothStep(0, 1, Mathf.Clamp01((clock - blendStarted) / Transition));
        if (blend < 1 && !reset)
            for (int i = 0; i < bones.Length; i++)
            {
                var bone = bones[i]; bone.localPosition = Vector3.Lerp(from[i].position, bone.localPosition, blend);
                bone.localRotation = Quaternion.Slerp(from[i].rotation, bone.localRotation, blend);
                bone.localScale = Vector3.Lerp(from[i].scale, bone.localScale, blend);
            }
        previousPosition = position; previousAttack = unit.attackEffect; previousHit = unit.flash;
        winding = pending; lastClock = clock;
    }
}
