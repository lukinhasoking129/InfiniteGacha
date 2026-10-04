using UnityEditor;
using UnityEngine;

public sealed class WorldInspectorWindow : EditorWindow
{
    int seed=55017; bool composition=true; Vector2 scroll; GameSaveData preview; string error;
    [MenuItem("Infinite Gacha/Worlds/Seed inspector")]
    static void Open() => GetWindow<WorldInspectorWindow>("Worlds / P17");
    void OnGUI()
    {
        EditorGUILayout.HelpBox("Preview only. Does not replace the player's save. Original IP track B.",MessageType.Info);
        seed=EditorGUILayout.IntField("Seed",seed);
        composition=EditorGUILayout.Toggle("Composição v074 (novo mundo)",composition);
        if(GUILayout.Button("Validate + generate world")) {
            try { WorldContentValidator.ValidateAll(); V074ContentValidation.Validate(); preview=new GameSaveData{worldSeed=seed}; WorldIdentityRules.InitializeNew(preview,composition); error=null; }
            catch(System.Exception e) { error=e.Message; }
        }
        if(error != null) EditorGUILayout.HelpBox(error,MessageType.Error);
        if(preview==null) return;
        scroll=EditorGUILayout.BeginScrollView(scroll);
        EditorGUILayout.SelectableLabel(JsonUtility.ToJson(preview.worldIdentity,true),EditorStyles.textArea,GUILayout.MinHeight(480));
        foreach(var role in WorldContent.Named.roles) {
            var hero=WorldNamedHeroRules.Resolve(preview,role);
            EditorGUILayout.LabelField(role.id+" / "+hero.displayName+" / ★"+hero.starGrade+" / "+WorldIdentityRules.RaceLabel(hero),EditorStyles.boldLabel);
            EditorGUILayout.LabelField(hero.background,EditorStyles.wordWrappedLabel);
        }
        EditorGUILayout.EndScrollView();
    }
}
