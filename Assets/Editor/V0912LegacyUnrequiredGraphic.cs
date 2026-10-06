using UnityEngine;
using UnityEngine.UI;

// Editor-only reproduction of the former dependency omission. Never serialized.
public sealed class V0912LegacyUnrequiredGraphic : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper mesh){mesh.Clear();}
    // Ensure cleanup itself does not call the faulty getter with a missing renderer.
    protected override void OnDisable()
    {
        if(GetComponent<CanvasRenderer>()==null)gameObject.AddComponent<CanvasRenderer>();
        base.OnDisable();
    }
}
