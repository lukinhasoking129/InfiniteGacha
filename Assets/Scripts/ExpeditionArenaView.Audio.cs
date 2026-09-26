using UnityEngine;

public sealed partial class ExpeditionArenaView
{
    public Camera AudioCamera => Visible ? arenaCamera : null;
    public Vector3 AudioListenerPosition => world == null ? Vector3.zero : world.transform.TransformPoint(smoothedCameraFocus) + Vector3.up * 2;
    public Vector3 AudioPosition(string id)
    {
        if (id != null && actors.TryGetValue(id, out Actor actor) && actor.root != null) return actor.root.transform.position;
        return world == null ? Vector3.zero : world.transform.position;
    }
}
