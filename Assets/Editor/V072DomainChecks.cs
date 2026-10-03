using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public sealed class V072ContentGate : IPreprocessBuildWithReport
{
    public int callbackOrder => 91;
    public void OnPreprocessBuild(BuildReport report) => Validate();
    public static void Validate()
    {
        var d = NexusLivingContent.Data;
        if (d == null || d.schemaVersion != 1 || string.IsNullOrWhiteSpace(d.guideName) || d.toastSeconds < 3 || d.toastSeconds > 20)
            throw new BuildFailedException("Invalid living Nexus content");
    }
}

/// Geometry/navigation and presentation contracts only; no GPU/FPS certification.
public static class V072DomainChecks
{
    static int checks;
    static void Check(bool ok, string why) { checks++; if (!ok) throw new InvalidOperationException(why); }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Save isolation required");
            checks = 0; V072ContentGate.Validate(); Geometry(); Guidance(); TouchGeometry(); Inbox(); Migration();
            Directory.CreateDirectory("Docs/0.72.0");
            File.WriteAllText("Docs/0.72.0/domain-result.txt", "PASS " + checks + "\nGeometry, navigation reservation, seeds, tips, inbox and schema 46. No rendered certification.\n");
            Debug.Log("V072_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    public static GameSaveData Fixture(int seed, int sections = 1)
    {
        var s = V059DomainChecks.Fixture(); s.Upgrade(); s.worldSeed = seed;
        s.tutorialCompleted = true; if (s.ftue != null) s.ftue.skipped = true;
        s.settlement.accountLevel = sections == 1 ? 1 : sections == 2 ? 2 : 4;
        return s;
    }
    static void Geometry()
    {
        Directory.CreateDirectory("Docs/0.72.0");
        using (var csv = new SimulationCsv("Docs/0.72.0/geometry-plan.csv", "seed", "sections", "buildRadius", "props", "terrainTriangles", "wallTriangles", "planningMs", "certification"))
        foreach (int seed in new[] { 1, 72, 409, 99312 }) for (int sections = 1; sections <= 3; sections++) for (int expanded = 0; expanded < 2; expanded++)
        {
            var s = Fixture(seed, sections); if (expanded != 0) s.settlement.minimumBuildRadius = 9;
            Check(SettlementRules.SectionCount(s) == sections, "Section fixture"); string before = JsonUtility.ToJson(s);
            var watch = System.Diagnostics.Stopwatch.StartNew(); int props = 0, terrainTriangles = 0, wallTriangles = 0;
            for (int section = 0; section < sections; section++)
            {
                var a = NexusEnvironmentLayout.Props(s, section, false); var b = NexusEnvironmentLayout.Props(s, section, false);
                Check(a.Count == b.Count && a.Count > 0 && a.Count <= 42, "No garden or non-deterministic props in section " + section);
                Check(NexusEnvironmentLayout.Props(s, section, true).Count <= 22, "Low quality prop budget"); props += a.Count;
                for (int i = 0; i < a.Count; i++)
                {
                    Check(a[i].point == b[i].point && a[i].kind == b[i].kind && a[i].scale == b[i].scale, "Seed changed scenery");
                    var p = new Vector2(a[i].point.x, a[i].point.z);
                    Check(!NexusEnvironmentLayout.Protected(s, p) && !NexusEnvironmentLayout.IsGateway(s, section, p), "Prop on logical path/building/gateway");
                }
                Mesh terrain = NexusSceneryBatch.Terrain(s, section), wall = NexusSceneryBatch.Wall(s, section);
                try
                {
                    Check(terrain.subMeshCount == 2 && terrain.uv.Length == terrain.vertexCount, "Ground UV/material contract");
                    Check(terrain.vertexCount < 2500 && wall.vertexCount < 6000, "Geometry budget");
                    Check(wall.bounds.size.y > 1.5f && wall.triangles.Length > 100, "Missing independent perimeter");
                    Check(Vector2.Distance(new Vector2(wall.bounds.center.x, wall.bounds.center.z), NexusEnvironmentLayout.Center(section)) < 1, "Perimeter in wrong section");
                    terrainTriangles += terrain.triangles.Length / 3; wallTriangles += wall.triangles.Length / 3;
                    foreach (var v in terrain.vertices)
                    {
                        Check(!float.IsNaN(v.y) && v.y >= -.81f && v.y < .18f, "Terrain relief/skirt too high");
                        if (v.y > 0 && NexusEnvironmentLayout.Protected(s, new Vector2(v.x, v.z), .45f)) Check(Mathf.Abs(v.y - .015f) < .0001f, "Travel/building pad deformed");
                    }
                    var vertices=terrain.vertices;var normals=terrain.normals;Vector2 center=NexusEnvironmentLayout.Center(section);
                    for(int i=0;i<vertices.Length;i++)if(vertices[i].y<0)
                        Check(Vector2.Dot(new Vector2(normals[i].x,normals[i].z),new Vector2(vertices[i].x,vertices[i].z)-center)>0,"Garden skirt faces inward");
                    if (section > 0)
                    {
                        Vector2 opening = NexusEnvironmentLayout.Center(section) * (1 - NexusEnvironmentLayout.WallRadius(s, section) / NexusEnvironmentLayout.Center(section).magnitude);
                        Check(NexusEnvironmentLayout.IsGateway(s, section, opening), "Section passage closed");
                        Check(!Covers(wall, opening), "Wall triangle blocks inter-section passage");
                    }
                }
                finally { UnityEngine.Object.DestroyImmediate(terrain); UnityEngine.Object.DestroyImmediate(wall); }
            }
            Check(props > 0 && JsonUtility.ToJson(s) == before, "Presentation mutated save/RNG");
            foreach (var building in s.nexusBuildings)
                Check(NexusEnvironmentLayout.Height(s, new Vector2(building.gridX, building.gridZ) * NexusEnvironmentLayout.Cell) == 0, "Non-flat construction pad");
            watch.Stop(); csv.Row(seed, sections, NexusBaseRules.BuildRadius(s), props, terrainTriangles, wallTriangles, watch.Elapsed.TotalMilliseconds, "not_render_certified");
        }
        var gates = Fixture(72, 3); var gate = NexusBaseRules.FindFirst(gates, NexusBuildingType.TowerGate);
        for (int side = 0; side < 4; side++)
        {
            gate.rotationQuarterTurns = side; NexusBaseRules.EnsureLayout(gates);
            Vector2 dir = new Vector2(gate.gridX, gate.gridZ).normalized;
            Check(NexusEnvironmentLayout.IsGateway(gates, 0, dir * NexusEnvironmentLayout.WallRadius(gates, 0)), "Selected wall gate blocked");
        }
    }
    static bool Covers(Mesh mesh, Vector2 p)
    {
        var v = mesh.vertices; var f = mesh.triangles;
        for (int i = 0; i < f.Length; i += 3)
        {
            Vector2 a = new Vector2(v[f[i]].x, v[f[i]].z), b = new Vector2(v[f[i+1]].x, v[f[i+1]].z), c = new Vector2(v[f[i+2]].x, v[f[i+2]].z);
            float area = Cross(b-a,c-a); if (Mathf.Abs(area) < .0001f) continue;
            float u = Cross(p-a,c-a)/area, w = Cross(b-a,p-a)/area;
            if (u >= 0 && w >= 0 && u+w <= 1) return true;
        }
        return false;
    }
    static float Cross(Vector2 a, Vector2 b) => a.x*b.y-a.y*b.x;
    static void Guidance()
    {
        var s = Fixture(72); string before = JsonUtility.ToJson(s), old = GameText.Locale;
        Check(NexusLivingContent.Tip(s,NexusPage.Heroes) == "living.tip.team", "Post-tutorial team context");
        Check(NexusLivingContent.Tip(s,NexusPage.Equipment) == "living.tip.items", "Post-tutorial items context");
        Check(NexusLivingContent.Tip(s,NexusPage.Mission) == "living.tip.tower", "Post-tutorial tower context");
        foreach (string locale in new[] {"pt-BR","en",GameText.PseudoLocale})
        {
            GameText.SetLocale(locale,false);
            foreach (NexusPage page in Enum.GetValues(typeof(NexusPage)))
            { string key = NexusLivingContent.Tip(s,page), text = GameText.Get(key); Check(text != key && text.Length > 25, "Missing context help"); }
            string notice = NexusLivingContent.PlazaNotice(s,2); Check(!notice.Contains("{level}") && !notice.Contains("{sections}"), "Unresolved plaza toast");
        }
        GameText.SetLocale(old,false); Check(JsonUtility.ToJson(s) == before, "Help changed campaign");
    }
    static void Inbox()
    {
        var inbox = new NexusNoticeInbox();
        for(int i=0;i<100;i++) inbox.Push(new NexusNoticeInbox.Notice {key="event"+i,level=i});
        Check(inbox.Count == 8 && inbox.Latest.level == 99,"Unbounded inbox");
        Check(inbox.Pop(out var first) && first.level == 92,"Wrong eviction order");
        inbox = new NexusNoticeInbox(); inbox.Push(new NexusNoticeInbox.Notice {key="living.plaza",level=2});
        inbox.Push(new NexusNoticeInbox.Notice {key="living.plaza",level=3});
        Check(inbox.Count == 1 && inbox.Pop(out var item) && item.level == 3,"Duplicate plaza notices");
        Check(!inbox.Pop(out _),"Stale notice reused");
    }
    static void TouchGeometry()
    {
        foreach(float dpi in new[]{160f,264f,320f,480f})foreach(int percent in new[]{80,100,150})foreach(bool arena in new[]{false,true})
        {
            float pixels=NexusCompanionLayout.MinimumPixels(dpi,true,percent);
            NexusCompanionLayout.Corners(2300,1030,pixels,arena,true,out Rect a,out Rect b);
            Check(a.height*1030>=pixels-.01f&&b.width*2300>=pixels-.01f,"48 dp touch floor");
            Check(!a.Overlaps(b)&&a.xMin>=0&&b.xMax<=1&&a.yMin>=0&&a.yMax<=1,"Chrome overlap/safe bounds");
            if(arena)Check(a.yMax<.805f&&a.yMin>.51f,"Chrome covers mobile hero cards/joystick");
            float row=NexusCompanionLayout.HelpRow(1030,dpi,true,percent);
            Check(row*1030*.91f>=pixels-.01f&&(.74f-.1f-row*2)*1030*.91f>120,"Help footer too small or text viewport collapsed");
        }
    }
    static void Migration()
    {
        var s = Fixture(72,3); s.gold=54321; s.gems=321;
        string buildings=JsonUtility.ToJson(new Buildings {values=s.nexusBuildings}), heroes=JsonUtility.ToJson(new Heroes {values=s.heroes});
        var copy=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(s)); copy.Upgrade();
        Check(copy.gold==s.gold && copy.gems==s.gems && copy.randomState==s.randomState && copy.worldSeed==s.worldSeed,"Progress/RNG changed");
        Check(JsonUtility.ToJson(new Buildings {values=copy.nexusBuildings})==buildings && JsonUtility.ToJson(new Heroes {values=copy.heroes})==heroes,"Migration changed residents/buildings");
        Check(GameSaveData.LatestVersion==46,"Unnecessary save schema bump");
    }
    [Serializable] sealed class Buildings { public System.Collections.Generic.List<NexusBuildingState> values; }
    [Serializable] sealed class Heroes { public System.Collections.Generic.List<HeroInstance> values; }
}
