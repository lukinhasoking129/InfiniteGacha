using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class V049PlayModeChecks
{
    const string Key = "V049.Rendering.Play.Active";
    static double deadline;
    static bool checkedScene, finished;
    static int exitCode;

    static V049PlayModeChecks() { if (SessionState.GetBool(Key, false)) Subscribe(); }

    public static void RunBatch()
    {
        SessionState.SetBool(Key, true);
        checkedScene = finished = false;
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Subscribe();
        EditorApplication.EnterPlaymode();
    }

    static void Subscribe()
    {
        deadline = EditorApplication.timeSinceStartup + 90;
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
    }

    static void Tick()
    {
        if (finished && !EditorApplication.isPlaying)
        {
            SessionState.EraseBool(Key);
            EditorApplication.update -= Tick;
            EditorApplication.Exit(exitCode);
            return;
        }
        if (EditorApplication.timeSinceStartup > deadline) { Finish(false, "timeout"); return; }
        if (checkedScene || !EditorApplication.isPlaying) return;
        checkedScene = true;
        try
        {
            var root = new GameObject("BatchFixture");
            root.AddComponent<ProceduralAvatarMaterials>();
            var pivot = new GameObject("HeadJoint");
            pivot.transform.SetParent(root.transform, false);
            var material = new Material(GameRenderPipeline.Toon);
            for (int i = 0; i < 2; i++)
            {
                var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
                part.name = "HairPiece" + i;
                part.transform.SetParent(pivot.transform, false);
                part.transform.localPosition = new Vector3(i * 0.2f, 0, 0);
                part.GetComponent<Renderer>().sharedMaterial = material;
            }
            int before = CountEnabled(pivot.transform);
            AvatarMeshBatcher.TryBatch(root);
            var batcher = root.GetComponent<AvatarMeshBatcher>();
            int after = CountEnabled(pivot.transform);
            if (batcher == null || batcher.SavedRenderers != 1 || before != 2 || after != 1)
                throw new InvalidOperationException("Peças rígidas não foram combinadas preservando o pivô.");
            if (pivot.transform.Find("BatchedAvatarPiece") == null)
                throw new InvalidOperationException("Malha combinada não acompanha o pivô animado.");
            UnityEngine.Object.Destroy(root);
            UnityEngine.Object.Destroy(material);
            Debug.Log("[V049 Rendering PlayMode] PASSOU: batching rígido por material/pivô.");
            Finish(true, "ok");
        }
        catch (Exception error) { Debug.LogException(error); Finish(false, error.Message); }
    }

    static int CountEnabled(Transform root)
    {
        int count = 0;
        foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>()) if (renderer.enabled) count++;
        return count;
    }

    static void Finish(bool success, string message)
    {
        if (finished) return;
        finished = true;
        exitCode = success ? 0 : 1;
        if (!success) Debug.LogError("[V049 Rendering PlayMode] " + message);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
