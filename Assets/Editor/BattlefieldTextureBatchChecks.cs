using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>GPU-import proof for every battlefield texture used at runtime.</summary>
public static class BattlefieldTextureBatchChecks
{
    [MenuItem("Infinite Gacha/Capturar texturas importadas")]
    public static void CaptureImportedTextures()
    {
        if (Application.isBatchMode && !GameSaveService.IsValidationSession)
        {
            Debug.LogError("[Texturas de bioma] Sessão de validação não autorizada.");
            EditorApplication.Exit(1);
            return;
        }

        try
        {
            string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/imported-biomes"));
            Directory.CreateDirectory(output);
            foreach (BattlefieldType field in Enum.GetValues(typeof(BattlefieldType)))
            {
                string resourcePath = BattlefieldRules.TextureResourcePath(field);
                string assetPath = "Assets/Resources/" + resourcePath + ".png";
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                Texture2D source = Resources.Load<Texture2D>(resourcePath);
                if (source == null) throw new InvalidOperationException("Textura ausente: " + resourcePath);

                var target = new RenderTexture(512, 512, 0, RenderTextureFormat.ARGB32);
                var capture = new Texture2D(512, 512, TextureFormat.RGB24, false);
                RenderTexture previous = RenderTexture.active;
                try
                {
                    target.Create();
                    Graphics.Blit(source, target);
                    RenderTexture.active = target;
                    capture.ReadPixels(new Rect(0, 0, 512, 512), 0, 0, false);
                    capture.Apply(false, false);
                    File.WriteAllBytes(Path.Combine(output, field + ".png"), capture.EncodeToPNG());
                    Debug.Log("[Texturas de bioma] " + field + " <- " + resourcePath + " / " +
                        source.width + "x" + source.height + " / " + source.graphicsFormat);
                }
                finally
                {
                    RenderTexture.active = previous;
                    target.Release();
                    UnityEngine.Object.DestroyImmediate(target);
                    UnityEngine.Object.DestroyImmediate(capture);
                }
            }
            Debug.Log("[Texturas de bioma] PASSOU: assets importados capturados em " + output);
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            if (Application.isBatchMode) EditorApplication.Exit(1);
            else throw;
        }
    }
}
