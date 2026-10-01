using UnityEngine;

public static class V067PlayModeChecks
{
    public static void RunBatch() => V054PlayModeChecks.RunFreshBatch();
    public static void RunTouchBatch() => V054PlayModeChecks.RunFreshTouchBatch();
}

// A real New Game reloads the scene. The bot must survive that reload, just as the save service does.
public sealed class V067CoroutineHost : MonoBehaviour { }
