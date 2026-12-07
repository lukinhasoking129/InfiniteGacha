using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class GoblinAnimationBuilder
{
    public const string Root = "Assets/Resources/GoblinAnimationsV113";
    public const string Source = "Assets/AnimationSources/GoblinV113/Goblin_Prototype.fbx";
    public static readonly string[] Names = { "Idle", "Walk", "Run", "SwordSlash", "Hit", "Collapse" };
    [Serializable] public sealed class Point { public string name; public Vector3 position; }
    [Serializable] public sealed class Sample
    { public string clip; public float time; public Point[] bones; public Vector3 grip, tipAxis, upAxis; }
    [Serializable] public sealed class Reference { public Point[] rest; public Sample[] samples; }
    // JSON vectors from Blender are arrays. This explicitly reads those arrays,
    // avoiding JsonUtility's object-shaped Vector3 contract.
    public static Reference ReadReference()
    {
        string json = File.ReadAllText("Docs/0.113.0/reference.json");
        json = System.Text.RegularExpressions.Regex.Replace(json,
            "\"(position|grip|tipAxis|upAxis)\"\\s*:\\s*\\[\\s*([^,]+),\\s*([^,]+),\\s*([^\\]]+)\\]",
            "\"$1\":{\"x\":$2,\"y\":$3,\"z\":$4}");
        return JsonUtility.FromJson<Reference>(json);
    }
    static Matrix4x4 Basis(Func<string, Vector3> point)
    {
        Vector3 origin = point("Bone_001"); var m = Matrix4x4.identity;
        m.SetColumn(0, point("Bone_009") - origin); m.SetColumn(1, point("Bone_017") - origin);
        m.SetColumn(2, point("Bone_015") - origin); m.SetColumn(3, new Vector4(origin.x, origin.y, origin.z, 1));
        return m;
    }
    public static Matrix4x4 ReferenceConversion(GameObject target, Reference reference)
    {
        var bones = target.GetComponentsInChildren<Transform>(true).ToDictionary(t => t.name);
        return Basis(n => target.transform.InverseTransformPoint(bones[n].position)) *
            Basis(n => reference.rest.Single(p => p.name == n).position).inverse;
    }
    public static void RunBatch()
    {
        try { Build(); EditorApplication.Exit(0); }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static void Build()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
        if (File.Exists(Root + "/ApprovedGoblin.asset")) throw new InvalidOperationException("Do not overwrite an admitted set");
        Directory.CreateDirectory(Root); AssetDatabase.Refresh();
        AssetDatabase.ImportAsset(Source, ImportAssetOptions.ForceUpdate);
        var clips = AssetDatabase.LoadAllAssetsAtPath(Source).OfType<AnimationClip>().Where(c => !c.name.StartsWith("__preview__")).ToArray();
        var original = UnityEngine.Object.Instantiate(MeshyCreaturePresentation.Set.Find(MeshyCreatureKind.Goblin).prefab);
        var report = new StringBuilder("Approved v1124 r03; native clips on original V106 mesh, no Animator/root motion/events.\n");
        try
        {
            var bones = original.GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("Bone_")).ToDictionary(t => t.name);
            if (bones.Count != 45) throw new InvalidOperationException("Expected original 45-bone skeleton");
            var reference = ReadReference(); var conversion = ReferenceConversion(original, reference);
            foreach (var p in reference.rest)
                if (Vector3.Distance(conversion.MultiplyPoint3x4(p.position), original.transform.InverseTransformPoint(bones[p.name].position)) > .0001f)
                    throw new InvalidOperationException("Source coordinate/rest mismatch: " + p.name);
            var set = ScriptableObject.CreateInstance<GoblinAnimationSet>(); var extracted = new AnimationClip[6];
            for (int i = 0; i < Names.Length; i++)
            {
                string name = Names[i]; var input = clips.Single(c => c.name.EndsWith("Goblin_" + name, StringComparison.Ordinal));
                var output = new AnimationClip { name = "Goblin_" + name, frameRate = 30, legacy = true,
                    wrapMode = i < 3 ? WrapMode.Loop : WrapMode.ClampForever };
                int count = 0;
                foreach (var binding in AnimationUtility.GetCurveBindings(input))
                {
                    string node = binding.path.Split('/').Last();
                    if (binding.type != typeof(Transform) || !bones.TryGetValue(node, out var bone)) continue;
                    // The FBX wrapper differs; bind by the verified original skeleton paths.
                    string path = AnimationUtility.CalculateTransformPath(bone, original.transform);
                    output.SetCurve(path, typeof(Transform), binding.propertyName, AnimationUtility.GetEditorCurve(input, binding)); count++;
                }
                if (count < 45 * 7) throw new InvalidOperationException("Missing baked channels " + name + ": " + count);
                output.EnsureQuaternionContinuity();
                if (File.Exists(Root + "/" + name + ".anim")) throw new InvalidOperationException("Output exists " + name);
                extracted[i] = output;
                report.AppendLine(name + " length=" + output.length + "; transform curves=" + count + "; events=" + output.events.Length);
            }
            set.idle = extracted[0]; set.walk = extracted[1]; set.run = extracted[2];
            set.swordSlash = extracted[3]; set.hit = extracted[4]; set.collapse = extracted[5];
            var sample = reference.samples[0]; set.idle.SampleAnimation(original, 0);
            Vector3 grip = original.transform.TransformPoint(conversion.MultiplyPoint3x4(sample.grip));
            Quaternion rotation = Quaternion.LookRotation(original.transform.TransformDirection(conversion.MultiplyVector(sample.tipAxis)),
                original.transform.TransformDirection(conversion.MultiplyVector(sample.upAxis)));
            set.gripPosition = bones["Bone_017"].InverseTransformPoint(grip);
            set.gripRotation = Quaternion.Inverse(bones["Bone_017"].rotation) * rotation;
            report.AppendLine("Grip local=" + set.gripPosition.ToString("F6") + "; rotation=" + set.gripRotation.ToString("F6"));
            // Compare every anatomical landmark, not just clip presence, against the approved work.
            foreach (var pose in reference.samples)
            {
                extracted[Array.IndexOf(Names, pose.clip)].SampleAnimation(original, pose.time);
                float error = pose.bones.Max(p => Vector3.Distance(conversion.MultiplyPoint3x4(p.position), original.transform.InverseTransformPoint(bones[p.name].position)));
                report.AppendLine(pose.clip + " source landmark max m=" + error);
                if (error > .001f) throw new InvalidOperationException("Animation conversion mismatch " + pose.clip + ": " + error);
            }
            var renderers = original.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            set.animatedBounds = new Bounds[renderers.Length];
            var baked = new Mesh();
            try
            {
                bool first = true;
                foreach (var clip in extracted)
                    for (int frame = 0; frame <= Mathf.RoundToInt(clip.length * 30); frame++)
                    {
                        clip.SampleAnimation(original, frame / 30f);
                        for (int i = 0; i < renderers.Length; i++)
                        {
                            renderers[i].BakeMesh(baked);
                            if (first) set.animatedBounds[i] = baked.bounds; else set.animatedBounds[i].Encapsulate(baked.bounds);
                        }
                        first = false;
                    }
                for (int i = 0; i < renderers.Length; i++) set.animatedBounds[i].Expand(.04f);
            }
            finally { UnityEngine.Object.DestroyImmediate(baked); }
            // Publish only after anatomical conversion and all baked bounds pass.
            for (int i = 0; i < Names.Length; i++) AssetDatabase.CreateAsset(extracted[i], Root + "/" + Names[i] + ".anim");
            AssetDatabase.CreateAsset(set, Root + "/ApprovedGoblin.asset"); AssetDatabase.SaveAssets();
            File.WriteAllText("Docs/0.113.0/native-import.txt", report.ToString());
            PlayerSettings.bundleVersion = GachaUI.UiVersion;
        }
        finally { UnityEngine.Object.DestroyImmediate(original); File.WriteAllText("Docs/0.113.0/import-attempt.txt", report.ToString()); }
    }
}
