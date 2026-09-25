using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

/// <summary>Inventory of likely player-facing Portuguese literals; candidates are never auto-translated.</summary>
public sealed class V047LocalizationScanner : EditorWindow
{
    static readonly Regex Literal = new Regex("\"(?:\\\\.|[^\"\\\\])*\"", RegexOptions.Compiled);
    static readonly Regex Portuguese = new Regex(
        @"[À-ÿ]|\b(heroi|heróis|equipe|andar|construção|missão|invocar|preparar|ouro|gema|habilidade|nível|treino|voltar|sintese|síntese)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);
    static readonly string[] PlayerAreas = { "UI", "Tutorial", "Skill", "Mission", "Tower", "Floor",
        "Expedition", "Gacha", "ResultSlot", "Nexus" };
    readonly List<Candidate> candidates = new List<Candidate>();
    Vector2 scroll;

    sealed class Candidate
    {
        public string path, key, value, area;
        public int line;
    }

    [MenuItem("Infinite Gacha/Localization/Portuguese Literal Scanner")]
    static void Open()
    {
        V047LocalizationScanner window = GetWindow<V047LocalizationScanner>("Localization Scanner");
        window.Scan();
    }

    void OnGUI()
    {
        EditorGUILayout.LabelField("Portuguese C# literals", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Candidates include diagnostics and rule identifiers. Review before replacing with stable keys.", MessageType.Info);
        if (GUILayout.Button("Scan Assets/Scripts")) Scan();
        if (GUILayout.Button("Export Docs/Localization/CSharpStrings.csv")) Export();
        EditorGUILayout.LabelField("Candidates: " + candidates.Count);
        scroll = EditorGUILayout.BeginScrollView(scroll);
        foreach (Candidate candidate in candidates.Take(250))
            EditorGUILayout.LabelField(candidate.path + ":" + candidate.line + "  " + candidate.key + "  " + candidate.value);
        EditorGUILayout.EndScrollView();
    }

    void Scan()
    {
        candidates.Clear();
        string root = Path.GetFullPath(Path.Combine(Application.dataPath, "Scripts"));
        foreach (string file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories).OrderBy(path => path))
        {
            string relative = "Assets/Scripts/" + file.Substring(root.Length + 1).Replace('\\', '/');
            string[] lines = File.ReadAllLines(file);
            for (int index = 0; index < lines.Length; index++)
            {
                string line = lines[index];
                if (line.TrimStart().StartsWith("//", StringComparison.Ordinal)) continue;
                foreach (Match match in Literal.Matches(line))
                {
                    string value = match.Value.Substring(1, match.Length - 2).Replace("\\n", "\n");
                    if (!Portuguese.IsMatch(value)) continue;
                    string stem = Path.GetFileNameWithoutExtension(file).ToLowerInvariant().Replace('.', '-');
                    uint hash = 2166136261;
                    foreach (char character in value) hash = (hash ^ character) * 16777619;
                    candidates.Add(new Candidate { path = relative, line = index + 1, value = value,
                        key = "candidate." + stem + "." + hash.ToString("x8"),
                        area = PlayerAreas.Any(token => relative.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0)
                            ? "player-facing candidate" : "review" });
                }
            }
        }
        Repaint();
    }

    void Export()
    {
        Scan();
        string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        string destination = Path.Combine(root, "Docs/Localization/CSharpStrings.csv");
        Directory.CreateDirectory(Path.GetDirectoryName(destination));
        var output = new StringBuilder("path,line,suggested_key,area,pt_literal\n");
        foreach (Candidate candidate in candidates)
            output.Append(Csv(candidate.path)).Append(',').Append(candidate.line).Append(',')
                .Append(Csv(candidate.key)).Append(',').Append(Csv(candidate.area)).Append(',')
                .Append(Csv(candidate.value)).Append('\n');
        File.WriteAllText(destination, output.ToString(), new UTF8Encoding(false));
        Debug.Log("Localization scanner: " + candidates.Count + " candidates exported to " + destination);
    }

    static string Csv(string value) => "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";

    public static void ExportBatch() { CreateInstance<V047LocalizationScanner>().Export(); }
}
