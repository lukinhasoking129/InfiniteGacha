using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Native clip and pure-presentation regression. Uses isolated fixtures only.</summary>
public static class V113DomainChecks
{
    static int checks;
    static void Check(bool condition, string reason) { checks++; if (!condition) throw new InvalidOperationException(reason); }
    public static void RunBatch()
    {
        string folder = "Docs/0.113.0/Domain/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"); Directory.CreateDirectory(folder);
        try { int total = Validate(); File.WriteAllText(folder + "/result.txt", "PASS " + total); EditorApplication.Exit(0); }
        catch (Exception e) { File.WriteAllText(folder + "/result.txt", "FAIL " + checks + "\n" + e); Debug.LogException(e); EditorApplication.Exit(1); }
    }
    public static CombatUnit Sample() => V106DomainChecks.Sample(MeshyCreatureKind.Goblin);
    public static string Pose(MeshyCreatureView view) => string.Join(";", view.GetComponentsInChildren<Transform>(true)
        .Where(t => t.name.StartsWith("Bone_", StringComparison.Ordinal)).Select(t => t.name + t.localPosition.ToString("F6") + t.localRotation.ToString("F6")));
    public static int Validate()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
        checks = 0;
        using (GameSaveService.OpenIsolatedValidationStore())
        {
            string saveBefore = JsonUtility.ToJson(GameSaveService.Current);
            var set = Resources.Load<GoblinAnimationSet>(GoblinAnimationSet.Resource);
            Check(set != null && set.Ready, "Approved set missing");
            Check(set.animatedBounds != null && set.animatedBounds.Length == 3, "Animation culling bounds missing");
            AnimationClip[] clips = { set.idle, set.walk, set.run, set.swordSlash, set.hit, set.collapse };
            float[] durations = { 2.4f, 32f / 30, .6f, 1.2f, .7f, 1.8f };
            var root = new GameObject("V113DisposableDomain");
            try
            {
                var unit = Sample(); var avatar = ProceduralAvatarFactory.Build(unit, root.transform, 29);
                var motion = avatar.GetComponent<ProceduralAvatarMotion>(); motion.enabled = false;
                var view = avatar.GetComponentInChildren<MeshyCreatureView>();
                Check(view != null && view.Kind == MeshyCreatureKind.Goblin, "Factory did not resolve goblin");
                Check(avatar.GetComponentsInChildren<Animator>(true).Length == 0, "Autonomous Animator introduced");
                Check(avatar.GetComponentsInChildren<Collider>(true).Length == 0, "Presentation adds colliders");
                var reference = GoblinAnimationBuilder.ReadReference();
                var conversion = GoblinAnimationBuilder.ReferenceConversion(view.gameObject, reference);
                var bones = view.GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("Bone_")).ToDictionary(t => t.name);
                for (int i = 0; i < clips.Length; i++)
                {
                    var clip = clips[i]; Check(clip.legacy && clip.events.Length == 0, "Events/nonlegacy clip " + clip.name);
                    Check(Mathf.Abs(clip.length - durations[i]) < .0001f, "Duration changed " + clip.name);
                    var bindings = AnimationUtility.GetCurveBindings(clip);
                    Check(bindings.Length == 450 && bindings.All(b => b.type == typeof(Transform) && b.path.Contains("Bone_")), "Non-skeleton/root-motion channels");
                    foreach (var binding in bindings)
                        Check(view.transform.Find(binding.path) != null, "Unresolved original skeleton path " + binding.path);
                    if (i < 3)
                    {
                        clip.SampleAnimation(view.gameObject, 0); var positions = bones.Values.Select(t => t.localPosition).ToArray(); var rotations = bones.Values.Select(t => t.localRotation).ToArray();
                        clip.SampleAnimation(view.gameObject, clip.length);
                        int j = 0; foreach (var b in bones.Values)
                        { Check(Vector3.Distance(positions[j], b.localPosition) < .0001f, "Loop position seam"); Check(Quaternion.Angle(rotations[j++], b.localRotation) < .05f, "Loop rotation seam"); }
                    }
                }
                foreach (var pose in reference.samples)
                {
                    clips[Array.IndexOf(GoblinAnimationBuilder.Names, pose.clip)].SampleAnimation(view.gameObject, pose.time);
                    foreach (var point in pose.bones)
                        Check(Vector3.Distance(conversion.MultiplyPoint3x4(point.position), view.transform.InverseTransformPoint(bones[point.name].position)) < .001f, "Approved source mismatch " + pose.clip + "/" + point.name);
                    Vector3 grip = bones["Bone_017"].TransformPoint(set.gripPosition);
                    Check(Vector3.Distance(view.transform.InverseTransformPoint(grip), conversion.MultiplyPoint3x4(pose.grip)) < .001f, "Grip center drift " + pose.clip);
                    Vector3 blade = bones["Bone_017"].rotation * set.gripRotation * Vector3.forward;
                    Check(Vector3.Angle(view.transform.InverseTransformDirection(blade), conversion.MultiplyVector(pose.tipAxis)) < .05f, "Grip orientation drift " + pose.clip);
                }
                unit = Sample(); string before = JsonUtility.ToJson(unit); motion.Apply(unit, 0);
                Check(view.UsesApprovedAnimation && view.CurrentMotion == "Idle", "Approved Idle inactive");
                string paused = Pose(view);
                for (int i = 0; i < 100; i++) { motion.Apply(unit, 0); Check(paused == Pose(view), "Same-clock pose changed"); }
                Check(before == JsonUtility.ToJson(unit), "Idle/pause mutates unit");
                for (int i = 1; i <= 96; i++)
                { root.transform.position += Vector3.right * (set.walkCycleDistance / set.walk.length / 30); motion.Apply(unit, i / 30f); }
                Check(view.CurrentMotion == "Walk" && view.IsWalking, "Walk missing");
                Check(Mathf.Min(view.AnimationTime, set.walk.length - view.AnimationTime) < .001f, "Distance phase no longer closes after 3 walk cycles");
                float clock = 3.2f;
                for (int i = 1; i <= 54; i++)
                { root.transform.position += Vector3.right * (set.runCycleDistance / set.run.length / 30); motion.Apply(unit, clock + i / 30f); }
                Check(view.CurrentMotion == "Run", "Run missing at actual faster displacement");
                clock += 1.8f; for (int i = 1; i <= 15; i++) motion.Apply(unit, clock + i / 30f); clock += .5f;
                Check(view.CurrentMotion == "Idle", "Movement latch did not return to Idle");
                unit.pendingTargetId = "fixture-target";
                for (int i = 0; i <= 12; i++)
                { unit.windup = .45f - i / 30f; before = JsonUtility.ToJson(unit); motion.Apply(unit, clock + i / 30f); Check(before == JsonUtility.ToJson(unit), "Windup mutates unit"); }
                Check(view.CurrentMotion == "SwordSlash" && view.AnimationTime > .45f, "Official anticipation missing");
                clock += .45f; unit.pendingTargetId = null; unit.windup = 0; unit.attackEffect = .18f;
                before = JsonUtility.ToJson(unit); motion.Apply(unit, clock);
                Check(view.CurrentMotion == "SwordSlash" && Mathf.Abs(view.AnimationTime - .576f) < .001f, "Strike waits for visual windup");
                Check(before == JsonUtility.ToJson(unit), "Strike presentation changes rule state");
                unit.attackEffect = 0; unit.flash = .16f; motion.Apply(unit, clock += .05f);
                Check(view.CurrentMotion == "Hit", "Hit did not interrupt attack");
                unit.flash = 0; motion.Apply(unit, clock += .8f); Check(view.CurrentMotion == "Idle", "Interrupted action stuck");
                unit.hp = 0; motion.Apply(unit, clock += .05f); Check(view.CurrentMotion == "Collapse", "Collapse missing");
                motion.Apply(unit, clock += 2); Check(Mathf.Abs(view.AnimationTime - set.collapse.length) < .001f, "Collapse loops");
                paused = Pose(view); motion.Apply(unit, clock + 8); Check(paused == Pose(view), "Collapsed pose restarts");
                clock += 8; unit.hp = 10; motion.Apply(unit, clock += .1f); motion.Apply(unit, clock += .2f);
                Check(view.CurrentMotion == "Idle", "Fresh living state stuck after collapse fixture");
                unit.weapon = HeroWeapon.Spear; motion.Apply(unit, clock += .1f); Check(!view.UsesApprovedAnimation, "Unapproved weapon uses sword clips");
                unit.weapon = HeroWeapon.Sword; motion.Apply(unit, clock += .1f); Check(view.UsesApprovedAnimation, "Approved weapon not restored");
                unit.mounted = true; motion.Apply(unit, clock += .1f); Check(!view.UsesApprovedAnimation, "Unapproved mounted gait");
                unit.mounted = false; unit.weaponBroken = true; motion.Apply(unit, clock += .1f); Check(!view.UsesApprovedAnimation, "Broken/unarmed uses sword attack");
                unit.weaponBroken = false; unit.fightingUnarmed = true; motion.Apply(unit, clock += .1f); Check(!view.UsesApprovedAnimation, "Unarmed uses approved sword");
                unit.fightingUnarmed = false; motion.Apply(unit, 0); Check(view.UsesApprovedAnimation && view.AnimationTime == 0, "Rewound presentation clock not reset");
                int nodes = avatar.GetComponentsInChildren<Transform>(true).Length;
                before = JsonUtility.ToJson(unit);
                for (int i = 1; i <= 240; i++) motion.Apply(unit, i / 60f);
                Check(nodes == avatar.GetComponentsInChildren<Transform>(true).Length, "Sampling grows hierarchy");
                Check(before == JsonUtility.ToJson(unit), "Sampling changes unit/RNG-related data");
                avatar.transform.localScale *= 1.18f; motion.Apply(unit, -1);
                for (int i = 1; i <= 96; i++)
                { root.transform.position += Vector3.right * (1.18f * set.walkCycleDistance / set.walk.length / 30); motion.Apply(unit, -1 + i / 30f); }
                Check(view.CurrentMotion == "Walk", "Scaled arena actor chooses wrong gait");
                Check(Mathf.Min(view.AnimationTime, set.walk.length - view.AnimationTime) < .001f, "Scaled stride slips: 3 cycles no longer close");
                foreach (MeshyCreatureKind kind in Enum.GetValues(typeof(MeshyCreatureKind)))
                {
                    if (kind == MeshyCreatureKind.Goblin || kind == MeshyCreatureKind.WolfMount) continue;
                    var other = ProceduralAvatarFactory.Build(V106DomainChecks.Sample(kind), root.transform, 29);
                    foreach (var v in other.GetComponentsInChildren<MeshyCreatureView>(true)) Check(!v.UsesApprovedAnimation && v.ApprovedSet == null, "Other creature changed " + kind);
                }
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
            Check(saveBefore == JsonUtility.ToJson(GameSaveService.Current), "Presentation changed campaign/RNG");
            Check(GameSaveService.CurrentSaveVersion == 46, "Unneeded save version change");
        }
        return checks;
    }
}
