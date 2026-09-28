using UnityEngine;

public sealed partial class ExpeditionArenaView
{
    readonly System.Collections.Generic.List<Renderer> captureRuneRenderers = new System.Collections.Generic.List<Renderer>();
    readonly System.Collections.Generic.List<string> captureRunePointIds = new System.Collections.Generic.List<string>();
    MaterialPropertyBlock captureRuneProperties;
    float nextCaptureRuneRefresh;
    void BuildFloor20Landmarks(MissionRun run, Color roomColor)
    {
        captureRuneRenderers.Clear(); captureRunePointIds.Clear();
        var divine = TowerChallengeRules.Point(run, "divine");
        BuildTwinGoddessStatue(run, roomColor);
        var shrine = objectiveRoot.Find("TwinGoddessShrine");
        if (shrine != null) shrine.localPosition = new Vector3(divine.x, .32f, divine.z);
        var bond = objectiveRoot.Find("GoddessBond");
        if (bond != null) bond.localPosition = new Vector3(divine.x, 3.05f, divine.z);
        foreach (var point in run.encounter.points)
        {
            Color signal = point.id == "divine" ? new Color(.93f, .73f, .32f) : new Color(.38f, .56f, 1);
            if (point.id != "divine")
            {
                Primitive("SealShrine", objectiveRoot, PrimitiveType.Cylinder, new Vector3(point.x, .2f, point.z),
                    new Vector3(2.8f, .2f, 2.8f), new Color(.72f, .76f, .82f));
                var rune = GlowPrimitive("ImmunityCrystal_" + point.id, PrimitiveType.Cube,
                    new Vector3(point.x, 1.25f, point.z), new Vector3(.42f, 1.2f, .42f), signal, .6f);
                rune.transform.SetParent(objectiveRoot, true); rune.transform.localRotation = Quaternion.Euler(0, 45, 22);
            }
            for (int n = 0; n < 12; n++)
            {
                float angle = n * Mathf.PI / 6;
                var ring = GlowPrimitive("CaptureRune_" + point.id, PrimitiveType.Cube,
                    new Vector3(point.x + Mathf.Cos(angle) * 3.8f, .045f, point.z + Mathf.Sin(angle) * 3.8f),
                    new Vector3(.35f, .025f, .13f), signal, .38f);
                ring.transform.SetParent(objectiveRoot, true); ring.transform.localRotation = Quaternion.Euler(0, -angle * Mathf.Rad2Deg, 0);
                captureRuneRenderers.Add(ring.GetComponent<Renderer>()); captureRunePointIds.Add(point.id);
            }
        }
    }
    void RefreshFloor20Landmarks(MissionRun run)
    {
        if (!TowerChallengeRules.IsFloor20(run) || Time.unscaledTime < nextCaptureRuneRefresh) return;
        if (captureRuneProperties == null) captureRuneProperties = new MaterialPropertyBlock();
        nextCaptureRuneRefresh = Time.unscaledTime + .2f;
        for (int i = 0; i < captureRuneRenderers.Count; i++)
        {
            var renderer = captureRuneRenderers[i]; if (renderer == null) continue;
            var point = TowerChallengeRules.Point(run, captureRunePointIds[i]);
            Color color = point.contested ? new Color(1, .5f, .19f) : point.captured ? new Color(.35f, 1, .72f) :
                Color.Lerp(new Color(.28f, .4f, .85f), new Color(.65f, .85f, 1), point.progress / 100);
            captureRuneProperties.Clear(); captureRuneProperties.SetColor("_Color", color);
            captureRuneProperties.SetColor("_BaseColor", color); captureRuneProperties.SetColor("_EmissionColor", color * .6f);
            renderer.SetPropertyBlock(captureRuneProperties);
        }
    }
}
