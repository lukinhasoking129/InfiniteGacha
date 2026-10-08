using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class V0961DomainChecks
{
    public static void RunBatch()
    {
        int checks = 0;
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
            GameText.Initialize(null);
            foreach (bool mobile in new[] { false, true }) foreach (GameQualityTier tier in Enum.GetValues(typeof(GameQualityTier)))
            foreach (var viewport in new[] { new Vector2(1366,768),new Vector2(1920,1080),new Vector2(2520,1080),new Vector2(2360,1640),new Vector2(3840,2160) })
            {
                var size = NexusViewportBudget.Size(viewport,tier,mobile);
                if (Mathf.Abs((float)size.x/size.y - viewport.x/viewport.y) > .006f) throw new Exception("Distorted aspect"); checks++;
                if (size.x > viewport.x || size.y > viewport.y || size.x < 1 || size.y < 1) throw new Exception("Bad resolution"); checks++;
                var small = NexusViewportBudget.Size(viewport,tier,mobile,1024);
                if (Mathf.Max(small.x,small.y) > 1024) throw new Exception("GPU limit ignored"); checks++;
                if (size != NexusViewportBudget.Size(viewport,tier,mobile)) throw new Exception("Unstable budget"); checks++;
                if (tier == GameQualityTier.Low && size.x * size.y > (mobile?518400:921600)+3000) throw new Exception("Pixel budget exceeded"); checks++;
            }
            for (int seed=1;seed<=100;seed++)
            {
                var s=V095DomainChecks.Fixture(seed);s.highestTowerFloor=seed%100;
                string before=JsonUtility.ToJson(s);
                NexusHudProjection.NextChallenge(s);
                if (before != JsonUtility.ToJson(s)) throw new Exception("Goal changes campaign"); checks++;
            }
            Directory.CreateDirectory("Docs/0.96.1");File.WriteAllText("Docs/0.96.1/domain-result.txt","PASS "+checks+"\nAspect, resolution caps, stable budget and pure goals.");
            EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e);EditorApplication.Exit(1); }
    }
}
