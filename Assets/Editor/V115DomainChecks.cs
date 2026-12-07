using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

public static class V115DomainChecks
{
    [Serializable] sealed class Entry { public string path, sha256; }
    [Serializable] sealed class Manifest { public string license, packageId; public Entry[] files; }
    static int checks;
    static void Check(bool value, string reason) { checks++; if (!value) throw new InvalidOperationException(reason); }
    static bool Finite(Vector3 v) => !float.IsNaN(v.x+v.y+v.z) && !float.IsInfinity(v.x+v.y+v.z);
    public static CombatUnit Sample(HeroWeapon weapon)
    {
        var unit = V104DomainChecks.Sample(weapon == HeroWeapon.Shield ? HeroWeapon.Sword : weapon);
        if (weapon == HeroWeapon.Shield) unit.offHandWeapon = HeroWeapon.Shield;
        return unit;
    }
    public static void RunBatch()
    {
        string folder = "Docs/0.115.0/Domain/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
        Directory.CreateDirectory(folder);
        try
        {
            Check(GameSaveService.IsValidationSession, "Isolated validation required");
            int cached = MeshyTenWeaponsPresentation.LoadedModelCount;
            Check(MeshyTenWeaponsPresentation.Weapon(HeroWeapon.Sword) == null && MeshyTenWeaponsPresentation.LoadedModelCount == cached, "Unrelated query eagerly loads new models");
            for (int i = 0; i < MeshyTenWeaponsBuilder.Names.Length; i++)
            {
                string name = MeshyTenWeaponsBuilder.Names[i], path = MeshyTenWeaponsBuilder.Root + "/" + name;
                var model = MeshyTenWeaponsPresentation.Weapon(MeshyTenWeaponsBuilder.Weapons[i]);
                Check(model != null && model.Ready && model.weapon == MeshyTenWeaponsBuilder.Weapons[i], "Missing exact record " + name);
                Check(ReferenceEquals(model, MeshyTenWeaponsPresentation.Weapon(model.weapon)), "Per-type cache not shared");
                var record = AssetDatabase.LoadAssetAtPath<MeshyTenWeaponModel>(path + "/Model.asset");
                Check(record != null && ReferenceEquals(record.model, model), "Runtime record differs from native asset");
                int last = int.MaxValue, total = 0;
                for (int lod=0; lod<3; lod++)
                {
                    var mesh = model.lods[lod]; int triangles = mesh.triangles.Length/3; total += triangles;
                    Check(triangles > 0 && triangles < last, "LOD reduction " + name); last = triangles;
                    Check(mesh.vertexCount > 0 && mesh.uv.Length == mesh.vertexCount && mesh.tangents.Length == mesh.vertexCount && mesh.normals.Length == mesh.vertexCount, "Mesh attributes " + name);
                    Check(mesh.vertices.All(Finite) && mesh.normals.All(n => Finite(n) && n.sqrMagnitude > .9f && n.sqrMagnitude < 1.1f), "Invalid geometry/normal " + name);
                    Check(Mathf.Abs(mesh.bounds.size.z - MeshyTenWeaponsBuilder.Lengths[i]) < .04f && mesh.bounds.min.z < 0 && mesh.bounds.max.z > 0, "Scale/grip " + name);
                }
                Check(total < 8000, "Triangle budget " + name);
                var material = model.surface;
                Check(material.shader.name == "Universal Render Pipeline/Lit" && material.IsKeywordEnabled("_NORMALMAP"), "PBR shader " + name);
                foreach (string map in new[] { "BaseColor", "Normal", "MetallicSmoothness" })
                {
                    var importer = (TextureImporter)AssetImporter.GetAtPath(path + "/" + map + ".png");
                    Check(importer != null && importer.sRGBTexture == (map == "BaseColor") && importer.maxTextureSize == 2048 && importer.mipmapEnabled && !importer.isReadable, "Texture policy " + name);
                    foreach(string platform in new[] { "Android", "iPhone" }) Check(importer.GetPlatformTextureSettings(platform).format == TextureImporterFormat.ASTC_6x6, "Mobile import policy");
                }
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path + "/" + name + ".prefab");
                Check(prefab != null && prefab.GetComponent<LODGroup>().GetLODs().Length == 3, "Native prefab " + name);
                Check(prefab.GetComponentsInChildren<Collider>(true).Length == 0 && prefab.GetComponentsInChildren<Camera>(true).Length == 0 && prefab.GetComponentsInChildren<Light>(true).Length == 0 && prefab.GetComponentsInChildren<Animator>(true).Length == 0, "Unrequested resources " + name);
                string package = "Vendor/MeshyTenWeaponsV115/" + name;
                var manifest = JsonUtility.FromJson<Manifest>(File.ReadAllText(package + "/manifest.json"));
                Check(manifest.license == "LicenseRef-Meshy-Pro" && !string.IsNullOrEmpty(manifest.packageId), "License/provenance");
                foreach(var file in manifest.files)
                {
                    string target = Path.GetFullPath(Path.Combine(package,file.path));
                    Check(target.StartsWith(Path.GetFullPath(package)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase), "Package escape");
                    using(var sha=SHA256.Create()) Check(BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(target))).Replace("-", "").ToLowerInvariant() == file.sha256, "Canonical file changed");
                }
            }
            using (GameSaveService.OpenIsolatedValidationStore())
            {
                string save = JsonUtility.ToJson(GameSaveService.Current);
                foreach(var weapon in MeshyTenWeaponsBuilder.Weapons)
                {
                    var unit=Sample(weapon); string before=JsonUtility.ToJson(unit);
                    var avatar=ProceduralAvatarFactory.Build(unit,null,29);
                    try
                    {
                        var exact=avatar.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="Meshy."+weapon);
                        var model=MeshyTenWeaponsPresentation.Weapon(weapon);
                        Check(exact.GetComponentsInChildren<MeshFilter>(true).All(f=>model.lods.Contains(f.sharedMesh)), "Wrong priority " + weapon);
                        Check(exact.GetComponentsInChildren<MeshRenderer>(true).All(r=>r.sharedMaterial==model.surface), "Material cloned");
                        var socket=exact.GetComponentInParent<MeshyWeaponSocket>();
                        Check(socket != null && Vector3.Distance(socket.transform.position,exact.position)<.002f, "Physical origin drift");
                        if(weapon==HeroWeapon.Shield) Check(socket.name=="Socket.Hand.L", "Shield not on official off-hand");
                        int nodes=avatar.GetComponentsInChildren<Transform>(true).Length;
                        for(int j=0;j<100;j++) foreach(var binding in avatar.GetComponentsInChildren<MeshyWeaponSocket>(true)) binding.RefreshNow();
                        Check(nodes==avatar.GetComponentsInChildren<Transform>(true).Length, "Refresh grows hierarchy");
                        Check(before==JsonUtility.ToJson(unit), "Presentation mutates unit");
                    }
                    finally { UnityEngine.Object.DestroyImmediate(avatar); }
                    if(weapon==HeroWeapon.Shield) continue;
                    foreach(int condition in new[] {0,1,2})
                    {
                        var emergency=Sample(weapon); emergency.weaponBroken=condition==0; emergency.usingRustyWeapon=condition==1; emergency.fightingUnarmed=condition==2;
                        var old=ProceduralAvatarFactory.Build(emergency,null,29);
                        try { Check(!old.GetComponentsInChildren<Transform>(true).Any(t=>t.name=="Meshy."+weapon), "Emergency visual replaced"); }
                        finally { UnityEngine.Object.DestroyImmediate(old); }
                    }
                }
                foreach(HeroWeapon weapon in Enum.GetValues(typeof(HeroWeapon))) Check(MeshyTenWeaponsPresentation.CanRepresent(weapon)==MeshyTenWeaponsBuilder.Weapons.Contains(weapon), "Exact-type expansion");
                Check(save==JsonUtility.ToJson(GameSaveService.Current) && GameSaveData.LatestVersion==46, "Campaign/RNG/format changed");
            }
            File.WriteAllText(folder+"/result.txt","PASS "+checks+"\nExact native packages, independent shared records, static LOD/PBR, pure state, shield off-hand, emergency fallback. Not GPU/device certification.");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { File.WriteAllText(folder+"/result.txt","FAIL "+checks+"\n"+e); Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
