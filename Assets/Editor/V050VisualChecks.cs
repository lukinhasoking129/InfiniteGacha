using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class V050VisualChecks
{
    public static void RunBatch()
    {
        try
        {
            int passed = 0;
            Check(Resources.Load<AnimeUiTheme>("UI/AnimeUiThemeP22") != null, "Tema ausente", ref passed);
            string[] templates = { "ActionButtonP22", "FloatingPanelP22", "HeroCardP22", "ThinBarP22",
                "ModalP22", "TabP22", "ListP22", "VitalCardP22" };
            foreach (string name in templates)
                Check(Resources.Load<GameObject>("UI/Prefabs/" + name) != null, "Prefab ausente: " + name, ref passed);
            AnimeUiTheme theme = Resources.Load<AnimeUiTheme>("UI/AnimeUiThemeP22");
            Check(theme.minimumTouchTarget >= 48, "Tema permite alvo de toque menor que 48", ref passed);
            Check(typeof(AnimeUiPolish).GetMethod("Update", System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic) == null, "Polimento ainda faz polling", ref passed);
            Button action = Resources.Load<GameObject>("UI/Prefabs/ActionButtonP22").GetComponent<Button>();
            Check(action != null && action.colors.disabledColor != action.colors.normalColor &&
                action.colors.pressedColor != action.colors.normalColor, "Estados do botão não são distintos", ref passed);
            Check(Resources.Load<GameObject>("UI/Prefabs/ListP22").GetComponent<VerticalLayoutGroup>() != null,
                "Lista não usa layout automático", ref passed);
            Check(Resources.Load<Texture2D>("Textures/Biomes/ForestPainterlyP22") != null,
                "Arte de chão ausente", ref passed);
            Check(Resources.Load<Texture2D>("Textures/Biomes/SwampPainterlyP22") != null,
                "Arte de pântano ausente", ref passed);
            Check(GameRenderPipeline.Ground != null && GameRenderPipeline.Ground.isSupported,
                "Material de solo incompatível", ref passed);
            Mesh first = CheckMesh("AncientTreeTrunk", ref passed);
            Mesh second = CheckMesh("LayeredCanopy", ref passed);
            Mesh third = CheckMesh("FacetedRock", ref passed);
            CheckMesh("DistantTreeTrunk", ref passed, PrimitiveType.Cylinder);
            Check(first != second && second != third && first != third,
                "Silhuetas de árvores e pedras não são distintas", ref passed);
            Debug.Log("[V050 Visual] PASSOU: " + passed + " verificações de tema, prefabs, chão e malhas.");
            EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }

    static Mesh CheckMesh(string name, ref int passed, PrimitiveType primitive = PrimitiveType.Cube)
    {
        GameObject fixture = GameObject.CreatePrimitive(primitive);
        try
        {
            Mesh source = fixture.GetComponent<MeshFilter>().sharedMesh;
            Check(StylizedBiomeMeshesP22.Apply(fixture, name), "Kit não aplicado: " + name, ref passed);
            Mesh result = fixture.GetComponent<MeshFilter>().sharedMesh;
            Check(result != null && result != source && result.vertexCount > 12,
                "Malha ainda é primitiva: " + name, ref passed);
            Check((result.bounds.size - source.bounds.size).sqrMagnitude < .0001f &&
                result.bounds.center.sqrMagnitude < .0001f,
                "Malha excede footprint do collider original: " + name, ref passed);
            return result;
        }
        finally { UnityEngine.Object.DestroyImmediate(fixture); }
    }

    static void Check(bool condition, string message, ref int passed)
    {
        if (!condition) throw new InvalidOperationException(message);
        passed++;
    }
}
