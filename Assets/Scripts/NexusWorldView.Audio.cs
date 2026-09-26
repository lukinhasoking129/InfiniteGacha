using UnityEngine;

public sealed partial class NexusWorldView
{
    public Camera AudioCamera => worldCamera != null && worldCamera.enabled ? worldCamera : null;
    public Vector3 AudioListenerPosition => world == null ? Vector3.zero : world.transform.TransformPoint(cameraFocus) + Vector3.up * 2;
    public void ObserveResidentAudio(float[] distance, Vector3[] previous, bool[] ready)
    {
        int count = Mathf.Min(residents.Count, distance.Length);
        for (int i = 0; i < count; i++)
        {
            Resident resident = residents[i]; if (resident.root == null) continue;
            Vector3 point = resident.root.transform.position;
            if (!ready[i]) { previous[i] = point; ready[i] = true; }
            float moved = Vector3.Distance(previous[i], point); previous[i] = point;
            if (moved > 3) { distance[i] = 0; continue; }
            if (resident.state != NexusResidentActivityState.Walking || resident.insideBuilding) continue;
            distance[i] += moved;
            if (distance[i] < .85f) continue; distance[i] = 0;
            GameEventBus.Publish(new AudioCueRequested("step.stone", point, true));
        }
    }
}
