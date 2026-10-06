using UnityEngine;
using UnityEngine.UI;

/// <summary>Lightweight dodecagonal Nexus island with a visible construction grid.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public sealed class NexusIslandGraphic : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Rect rect = rectTransform.rect;
        Vector2 center = rect.center;
        float radius = Mathf.Min(rect.width, rect.height) * 0.43f;
        Color32 ground = new Color(0.18f, 0.33f, 0.27f, 1f);
        Color32 wall = new Color(0.48f, 0.52f, 0.55f, 1f);
        Color32 grid = new Color(0.62f, 0.88f, 0.76f, 0.18f);

        vh.AddVert(center, ground, Vector2.zero);
        for (int i = 0; i < 12; i++) vh.AddVert(Point(center, radius * 0.91f, i), ground, Vector2.zero);
        for (int i = 0; i < 12; i++) vh.AddTriangle(0, i + 1, (i + 1) % 12 + 1);

        for (int i = 0; i < 12; i++)
        {
            Vector2 a = Point(center, radius * 0.91f, i);
            Vector2 b = Point(center, radius * 0.91f, (i + 1) % 12);
            Vector2 c = Point(center, radius, i);
            Vector2 d = Point(center, radius, (i + 1) % 12);
            int start = vh.currentVertCount;
            vh.AddVert(a, wall, Vector2.zero); vh.AddVert(b, wall, Vector2.zero);
            vh.AddVert(c, wall, Vector2.zero); vh.AddVert(d, wall, Vector2.zero);
            vh.AddTriangle(start, start + 2, start + 1); vh.AddTriangle(start + 1, start + 2, start + 3);
        }

        for (int i = -4; i <= 4; i++)
        {
            float offset = radius * i / 5f;
            float half = Mathf.Sqrt(Mathf.Max(0, radius * radius * 0.72f - offset * offset));
            AddLine(vh, new Vector2(center.x - half, center.y + offset), new Vector2(center.x + half, center.y + offset), 1.1f, grid);
            AddLine(vh, new Vector2(center.x + offset, center.y - half), new Vector2(center.x + offset, center.y + half), 1.1f, grid);
        }
    }

    static Vector2 Point(Vector2 center, float radius, int index)
    {
        float angle = (index * 30f + 15f) * Mathf.Deg2Rad;
        return center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
    }

    static void AddLine(VertexHelper vh, Vector2 a, Vector2 b, float width, Color32 color)
    {
        Vector2 normal = new Vector2(-(b.y - a.y), b.x - a.x).normalized * width;
        int start = vh.currentVertCount;
        vh.AddVert(a - normal, color, Vector2.zero); vh.AddVert(a + normal, color, Vector2.zero);
        vh.AddVert(b - normal, color, Vector2.zero); vh.AddVert(b + normal, color, Vector2.zero);
        vh.AddTriangle(start, start + 1, start + 2); vh.AddTriangle(start + 1, start + 3, start + 2);
    }
}
