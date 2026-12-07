using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class V109ReviewScene
{
    public static void BuildBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            string path="Assets/Scenes/ModularWardrobeV109.unity";
            if(File.Exists(path))throw new InvalidOperationException("Never overwrite review scenes");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var camera=new GameObject("ReviewCamera").AddComponent<Camera>();camera.orthographic=true;camera.orthographicSize=1.55f;
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.045f,.07f,.105f);
            camera.transform.position=new Vector3(0,1.3f,-5);camera.transform.LookAt(new Vector3(0,1.3f,0));
            var light=new GameObject("ReviewLight").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.2f;light.transform.rotation=Quaternion.Euler(35,-35,0);
            RenderSettings.ambientLight=new Color(.55f,.6f,.7f);
            for(int i=0;i<2;i++)
            {
                var actor=new GameObject(i==0?"OriginalShirt":"TransferredShirt");actor.transform.position=new Vector3(i==0?-.7f:.7f,0,0);
                var demo=actor.AddComponent<ModularWardrobeDemo>();demo.topStyle=i==0?0:12;demo.bottomStyle=i==0?0:6;demo.bootsStyle=i==0?0:3;
            }
            EditorSceneManager.SaveScene(scene,path);PlayerSettings.bundleVersion="0.109.0";
            // Preserve the rejected derivative recoverably, outside Resources/player.
            string old=V109FaceFixtures.Root+"/Top12Transferred.fbx",archived="Assets/Editor/V109Rejected/Top12Transferred.fbx";
            if(File.Exists(old))
            {
                if(File.Exists(archived))throw new InvalidOperationException("Archive destination collision");
                Directory.CreateDirectory("Assets/Editor/V109Rejected");AssetDatabase.Refresh();
                string error=AssetDatabase.MoveAsset(old,archived);if(!string.IsNullOrEmpty(error))throw new InvalidOperationException(error);
            }
            AssetDatabase.SaveAssets();EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
