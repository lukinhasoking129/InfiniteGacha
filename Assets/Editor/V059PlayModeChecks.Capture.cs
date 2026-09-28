using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public static partial class V059PlayModeChecks
{
    static void Capture(string name, int width, int height, Transform panel)
    {
        var mode = canvas.renderMode; var oldCamera = canvas.worldCamera; float distance = canvas.planeDistance;
        var prior = RenderTexture.active; var go = new GameObject("SettlementCaptureCamera"); var camera = go.AddComponent<Camera>();
        var target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32); var image = new Texture2D(width, height, TextureFormat.RGB24, false);
        try
        {
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black;
            camera.cullingMask = 1 << canvas.gameObject.layer; camera.targetTexture = target; target.Create();
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            Canvas.ForceUpdateCanvases(); camera.Render();
            if (panel != null)
            {
                foreach (var text in panel.GetComponentsInChildren<Text>())
                    if (!text.canvasRenderer.cull && !string.IsNullOrEmpty(text.text))
                        Check(text.cachedTextGenerator.characterCountVisible + 1 >= text.text.Length, "Truncated: " + text.name + " / " + text.text + " / " + width);
                var buttons = panel.GetComponentsInChildren<Button>();
                for (int i = 0; i < buttons.Length; i++)
                {
                    var rect = (RectTransform)buttons[i].transform; Check(rect.rect.width >= 48 && rect.rect.height >= 48, "Small target: " + buttons[i].name + " " + rect.rect.size);
                    var a = Corners(rect);
                    for (int j = i + 1; j < buttons.Length; j++)
                    {
                        var b = Corners((RectTransform)buttons[j].transform);
                        Check(Mathf.Min(a[2].x, b[2].x) - Mathf.Max(a[0].x, b[0].x) <= .001f || Mathf.Min(a[2].y, b[2].y) - Mathf.Max(a[0].y, b[0].y) <= .001f,
                            "Overlapping: " + buttons[i].name + " / " + buttons[j].name);
                    }
                }
            }
            RenderTexture.active = target; image.ReadPixels(new Rect(0, 0, width, height), 0, 0); image.Apply();
            File.WriteAllBytes(folder + "/" + name + "-" + width + "x" + height + ".png", image.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode = mode; canvas.worldCamera = oldCamera; canvas.planeDistance = distance; Canvas.ForceUpdateCanvases(); RenderTexture.active = prior;
            target.Release(); UnityEngine.Object.Destroy(target); UnityEngine.Object.Destroy(image); UnityEngine.Object.Destroy(go);
        }
    }
    static Vector3[] Corners(RectTransform rect) { var points = new Vector3[4]; rect.GetWorldCorners(points); return points; }
    static void CheckSectionPointer(NexusWorldView view, GameSaveData save, NexusBuildingState dorm)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var camera = (Camera)typeof(NexusWorldView).GetField("worldCamera", flags).GetValue(view);
        var world = (GameObject)typeof(NexusWorldView).GetField("world", flags).GetValue(view);
        var image = (RawImage)typeof(NexusWorldView).GetField("target", flags).GetValue(view);
        var viewport = camera.WorldToViewportPoint(world.transform.TransformPoint(new Vector3(0, .1f, 20 * 2.05f)));
        var rect = image.rectTransform.rect;
        var local = new Vector3(Mathf.Lerp(rect.xMin, rect.xMax, viewport.x), Mathf.Lerp(rect.yMin, rect.yMax, viewport.y), 0);
        var screen = RectTransformUtility.WorldToScreenPoint(null, image.rectTransform.TransformPoint(local));
        var pointer = new PointerEventData(EventSystem.current) { position = screen,
            pointerId = GameInput.TouchMode ? 0 : -1, button = PointerEventData.InputButton.Left };
        view.BeginMoveSelected(); view.OnPointerMove(pointer); view.OnPointerClick(pointer);
        var preview = (NexusBuildingState)typeof(NexusWorldView).GetField("previewState", flags).GetValue(view);
        Check(preview.gridX == 0 && preview.gridZ == 20, "Pointer disagrees with section grid spacing");
        view.ConfirmEditing();
        Check(dorm.gridX == 0 && dorm.gridZ == 20 && !view.IsEditing, "Pointer-confirmed group did not move into new section");
        Check(NexusBaseRules.AttachedComplex(save, dorm).Count == 4, "Section move detached annexes");
    }
    static void CheckEarlySectionPath(NexusWorldView view, GameSaveData save)
    {
        foreach (var building in save.nexusBuildings) if (SettlementRules.CountsForPlaza(building)) building.level = 1;
        NexusBaseRules.FindFirst(save, NexusBuildingType.NexusCore).level = 2;
        save.settlement.accountExperience = 200; save.settlement.accountLevel = 1;
        SettlementRules.Normalize(save); view.RefreshBase(save, save.heroes);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var residents = (System.Collections.IList)typeof(NexusWorldView).GetField("residents", flags).GetValue(view);
        Check(residents.Count > 0, "No resident for early bridge path");
        var resident = residents[0];
        typeof(NexusWorldView).GetMethod("BuildResidentPath", flags).Invoke(view,
            new object[] { resident, new Vector2Int(-1, 4), new Vector2Int(0, 19) });
        var path = (System.Collections.Generic.Queue<Vector3>)resident.GetType().GetField("path").GetValue(resident);
        Check(path.Count > 0, "Resident cannot plan a route to the new section with Plaza level 2");
        bool crosses = false; Vector3 last = Vector3.zero;
        foreach (var step in path) { last = step; if (Mathf.RoundToInt(step.z / 2.05f) == 7) crosses = true; }
        Check(crosses && Mathf.RoundToInt(last.z / 2.05f) == 19, "Early bridge route has a gap or wrong destination");
    }
}
