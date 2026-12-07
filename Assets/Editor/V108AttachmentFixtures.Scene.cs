using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static partial class V108AttachmentFixtures
{
    public static void BuildReviewSceneBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            string path="Assets/Scenes/ModularAttachmentsV108.unity";
            if(File.Exists(path))throw new InvalidOperationException("Never overwrite the review scene");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var camera=new GameObject("ReviewCamera").AddComponent<Camera>();camera.orthographic=true;camera.orthographicSize=1.55f;
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.045f,.07f,.105f);camera.transform.position=new Vector3(0,1.3f,-5);
            camera.transform.LookAt(new Vector3(0,1.3f,0));
            var light=new GameObject("ReviewLight").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.2f;light.transform.rotation=Quaternion.Euler(35,-35,0);
            RenderSettings.ambientLight=new Color(.55f,.6f,.7f);
            for(int i=0;i<2;i++)
            {
                var actor=new GameObject(i==0?"DemoMale":"DemoFemale");actor.transform.position=new Vector3(i==0?-.7f:.7f,0,0);
                var demo=actor.AddComponent<ModularAttachmentsDemo>();demo.female=i==1;demo.bodyShape=i==0?2:1;
                demo.topPrefab=Resources.Load<GameObject>("ModularAttachmentsV108/TopShared"+(i==0?"Male":"Female"));
            }
            EditorSceneManager.SaveScene(scene,path);PlayerSettings.bundleVersion="0.108.0";AssetDatabase.SaveAssets();
            Debug.Log("V108_REVIEW_SCENE_PASS");EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
