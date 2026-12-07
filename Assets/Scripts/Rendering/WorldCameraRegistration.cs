using UnityEngine;

[DisallowMultipleComponent]
[ExecuteAlways]
public sealed class WorldCameraRegistration : MonoBehaviour
{
    void OnDestroy() { GameRenderPipeline.Unregister(GetComponent<Camera>()); }
}
