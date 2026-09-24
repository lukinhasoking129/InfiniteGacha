using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Captures the visual identity of a hero into a persistent PNG. Equipment
/// changes do not alter the front of the card; a new photograph is taken only
/// when the star grade changes. The live model remains available on the back.
/// </summary>
public static class HeroCardPortraitService
{
    static readonly Dictionary<string, Texture2D> Cache = new Dictionary<string, Texture2D>(StringComparer.Ordinal);

    public static Texture2D GetOrCapture(HeroInstance hero, RawImage target, int size, float scale)
    {
        if (hero == null || target == null) return null;
        string path = PortraitPath(hero);
        if (hero.cardPortraitStar == hero.starGrade && File.Exists(path))
        {
            Texture2D loaded = Load(path);
            if (IsUsefulPortrait(loaded)) return loaded;
            Discard(path, loaded);
        }
        return Capture(hero, target, Math.Max(256, size), scale, path);
    }

    public static Texture2D LoadCurrent(HeroInstance hero)
    {
        if (hero == null || hero.cardPortraitStar != hero.starGrade) return null;
        string path = PortraitPath(hero);
        if (!File.Exists(path)) return null;
        Texture2D loaded = Load(path);
        if (IsUsefulPortrait(loaded)) return loaded;
        Discard(path, loaded);
        return null;
    }

    static Texture2D Capture(HeroInstance hero, RawImage target, int size, float scale, string path)
    {
        PreviewRenderer renderer = PreviewRenderer.Instance;
        if (renderer == null) return null;
        PreviewRenderer.PreviewHandle handle = null;
        RenderTexture previous = RenderTexture.active;
        try
        {
            Color portraitBackground = Color.Lerp(new Color(0.012f,0.018f,0.03f),ResultSlot.RarityColor(hero.starGrade),.12f);
            handle = renderer.CreateHeroPreview(hero, target, size, scale, portraitBackground);
            if (handle == null || handle.cam == null || handle.rt == null) return null;
            PreviewRotator rotator = handle.instance == null ? null : handle.instance.GetComponent<PreviewRotator>();
            if (rotator != null) rotator.enabled = false;
            ModularCharacterView modular = handle.instance == null ? null : handle.instance.GetComponentInChildren<ModularCharacterView>();
            if (modular != null)
            {
                modular.Sample(hero.weapon == HeroWeapon.None ? "Idle" : "Guard", .28f);
                // Card face is a portrait, not the tiny full-body inspection view.
                // Skinned bounds include the entire animation envelope. Use
                // the common rig's torso/head region, not inflated LOD bounds.
                Vector3 targetPoint = modular.Model.TransformPoint(new Vector3(0,1.32f,0));
                handle.cam.orthographic = true;
                handle.cam.orthographicSize = modular.Model.lossyScale.y * .58f;
                handle.cam.transform.position = targetPoint + new Vector3(.12f,0,-6f);
                handle.cam.transform.LookAt(targetPoint);
            }
            handle.cam.Render();
            RenderTexture.active = handle.rt;
            var portrait = new Texture2D(handle.rt.width, handle.rt.height, TextureFormat.RGBA32, false, false)
            {
                name = "CardPortrait_" + SafeName(hero.instanceId) + "_star" + hero.starGrade,
                hideFlags = HideFlags.DontSave
            };
            portrait.ReadPixels(new Rect(0, 0, handle.rt.width, handle.rt.height), 0, 0, false);
            portrait.Apply(false, false);

            if (!IsUsefulPortrait(portrait))
            {
                UnityEngine.Object.Destroy(portrait);
                Debug.LogWarning("A câmera produziu um retrato uniforme para " + hero.displayName +
                    "; a imagem não foi gravada e será tentada novamente com renderização válida.");
                return null;
            }

            string directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(directory)) Directory.CreateDirectory(directory);
            File.WriteAllBytes(path, portrait.EncodeToPNG());
            hero.cardPortraitStar = Math.Max(1, hero.starGrade);
            hero.cardPortraitFileName = Path.GetFileName(path);
            hero.cardPortraitMainHandId = hero.equippedMainHandId;
            hero.cardPortraitOffHandId = hero.equippedOffHandId;
            hero.cardPortraitArmorId = hero.equippedArmorId;
            Cache[path] = portrait;
            GameSaveService.Save();
            return portrait;
        }
        catch (Exception exception)
        {
            Debug.LogError("Falha ao registrar a imagem fixa da carta de " + hero.displayName + ": " + exception);
            return null;
        }
        finally
        {
            RenderTexture.active = previous;
            if (handle != null) renderer.ReleasePreview(handle);
        }
    }

    static Texture2D Load(string path)
    {
        if (Cache.TryGetValue(path, out Texture2D cached) && cached != null) return cached;
        try
        {
            byte[] bytes = File.ReadAllBytes(path);
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false, false)
            {
                name = Path.GetFileNameWithoutExtension(path),
                hideFlags = HideFlags.DontSave
            };
            if (!texture.LoadImage(bytes, false))
            {
                UnityEngine.Object.Destroy(texture);
                return null;
            }
            Cache[path] = texture;
            return texture;
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Retrato de carta ilegível; ele será recapturado: " + exception.Message);
            return null;
        }
    }

    static bool IsUsefulPortrait(Texture2D texture)
    {
        if (texture == null || !texture.isReadable || texture.width < 32 || texture.height < 32) return false;
        Color32[] pixels = texture.GetPixels32();
        if (pixels == null || pixels.Length == 0) return false;
        int min = 255, max = 0, opaque = 0;
        int stride = Math.Max(1, pixels.Length / 509);
        for (int i = 0; i < pixels.Length; i += stride)
        {
            Color32 pixel = pixels[i];
            if (pixel.a > 24) opaque++;
            int luminance = (pixel.r * 54 + pixel.g * 183 + pixel.b * 19) >> 8;
            min = Math.Min(min, luminance);
            max = Math.Max(max, luminance);
        }
        return opaque >= 8 && max - min >= 18;
    }

    static void Discard(string path, Texture2D texture)
    {
        Cache.Remove(path);
        if (texture != null) UnityEngine.Object.Destroy(texture);
        try { if (File.Exists(path)) File.Delete(path); }
        catch (Exception exception) { Debug.LogWarning("Não foi possível remover retrato inválido: " + exception.Message); }
    }

    static string PortraitPath(HeroInstance hero)
    {
        string file = hero != null && hero.cardPortraitStar == hero.starGrade && !string.IsNullOrWhiteSpace(hero.cardPortraitFileName)
            ? hero.cardPortraitFileName
            : SafeName(hero == null ? "hero" : hero.instanceId) + "_star" + Math.Max(1, hero == null ? 1 : hero.starGrade) + ".png";
        string root = GameSaveService.IsValidationSession ? Path.Combine(Application.temporaryCachePath,"V044Validation") : Application.persistentDataPath;
        return Path.Combine(root, "HeroCards", file);
    }

    static string SafeName(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "hero";
        foreach (char invalid in Path.GetInvalidFileNameChars()) value = value.Replace(invalid, '_');
        return value;
    }
}
