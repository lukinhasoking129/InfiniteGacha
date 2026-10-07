using UnityEngine;
using UnityEngine.UI;

/// Original code-native transfer mark; shared UI shader, no downloaded artwork or animation loop.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class SynthesisSealGraphic : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear(); var rect = rectTransform.rect; var center = rect.center;
        float radius = Mathf.Min(rect.width, rect.height) * .42f;
        for (int i = 0; i < 32; i++)
        {
            float a = i * Mathf.PI * 2 / 32, b = (i + 1) * Mathf.PI * 2 / 32;
            Line(mesh, center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius,
                center + new Vector2(Mathf.Cos(b), Mathf.Sin(b)) * radius, 1.2f, new Color(color.r, color.g, color.b, .45f));
        }
        var left = center + Vector2.left * radius * .58f; var right = center + Vector2.right * radius * .58f;
        var top = center + Vector2.up * radius * .8f; var bottom = center + Vector2.down * radius * .8f;
        Line(mesh, left, top, 1.6f, color); Line(mesh, top, right, 1.6f, color);
        Line(mesh, right, bottom, 1.6f, color); Line(mesh, bottom, left, 1.6f, color);
        Line(mesh, left, right, 1.4f, color);
    }
    static void Line(VertexHelper mesh, Vector2 a, Vector2 b, float thickness, Color tint)
    {
        Vector2 side = new Vector2(-(b - a).y, (b - a).x).normalized * thickness * .5f; int start = mesh.currentVertCount;
        mesh.AddVert(a - side, tint, Vector2.zero); mesh.AddVert(a + side, tint, Vector2.zero);
        mesh.AddVert(b + side, tint, Vector2.zero); mesh.AddVert(b - side, tint, Vector2.zero);
        mesh.AddTriangle(start, start + 1, start + 2); mesh.AddTriangle(start, start + 2, start + 3);
    }
}
