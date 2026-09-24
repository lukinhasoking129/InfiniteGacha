using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
public static class UrpSliceProbe
{
 public static void Run()
 {
  try {
   var renderer=AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/ProbeRenderer.asset");
   if(renderer==null){renderer=ScriptableObject.CreateInstance<UniversalRendererData>();AssetDatabase.CreateAsset(renderer,"Assets/ProbeRenderer.asset");}
   var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/ProbeURP.asset");
   if(pipeline==null){pipeline=UniversalRenderPipelineAsset.Create(renderer);AssetDatabase.CreateAsset(pipeline,"Assets/ProbeURP.asset");}
   pipeline.msaaSampleCount=4;pipeline.supportsHDR=false;
   GraphicsSettings.renderPipelineAsset=pipeline;QualitySettings.renderPipeline=pipeline;
   ModularCharacterFactory.Definition.surface.shader=Shader.Find("InfiniteGacha/ManhwaURPProbe");
   EditorApplication.delayCall+=Capture;
  }catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
 }
 static void Capture()
 {
  try {
   Directory.CreateDirectory("Docs/Visual-v044/Captures");
   var light=new GameObject("ProbeKey").AddComponent<Light>();light.type=LightType.Directional;light.transform.rotation=Quaternion.LookRotation(-new Vector3(-.45f,.75f,-.65f));
   var hero=ModularCharacterChecks.ReviewHero(true);var go=ProceduralAvatarFactory.Build(hero,null,0);go.GetComponentInChildren<LODGroup>().ForceLOD(0);go.GetComponent<ModularCharacterView>().Sample("Idle",.45f);
   var camera=new GameObject("ProbeCamera").AddComponent<Camera>();camera.backgroundColor=new Color(.037f,.048f,.075f);camera.clearFlags=CameraClearFlags.SolidColor;
   camera.orthographic=true;camera.orthographicSize=1.37f;camera.transform.position=new Vector3(0,1.25f,-5);camera.transform.LookAt(new Vector3(0,1.18f,0));
   camera.gameObject.AddComponent<UniversalAdditionalCameraData>();
   ModularCharacterChecks.CaptureCamera(camera,"Female-front-URP",800,1000);
   File.WriteAllText("Docs/Visual-v044/urp-probe.txt","URP 14.0.12 isolated slice rendered. Production pipeline unchanged.\nGPU: "+SystemInfo.graphicsDeviceName+"\nFull-game UI / postprocessing migration not approved or applied.");
   Debug.Log("V044_URP_CAPTURE_OK");EditorApplication.Exit(0);
  }catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
 }
}
