using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[InitializeOnLoad]
public static partial class V077PlayModeChecks
{
    const string Flag="V077.Active",Graphics="V077.Graphics",Touch="V077.Touch";
    static bool started,finished,autoExisted; static int checks,code,previousAuto; static double deadline; static string failure;
    static IDisposable store;static GameObject host;
    static V077PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunHeadlessBatch()=>Begin(false,false);
    public static void RunTouchBatch()=>Begin(false,true);
    public static void RunBatch()=>Begin(true,false);
    static void Begin(bool graphics,bool touch)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation isolation required");
        SessionState.SetBool(Flag,true);SessionState.SetBool(Graphics,graphics);SessionState.SetBool(Touch,touch);
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=finished=false;checks=0;failure=null;deadline=EditorApplication.timeSinceStartup+240;
        GameInput.ForceTouchForTests=SessionState.GetBool(Touch,false);
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string text,string trace,LogType type){if(!finished&&(type==LogType.Error||type==LogType.Exception))failure=text;}
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    static void Tick()
    {
        if(finished&&!EditorApplication.isPlaying){SessionState.EraseBool(Flag);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(code);return;}
        if(failure!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,failure??"Timeout");return;}
        if(started||!EditorApplication.isPlaying)return;var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();if(ui?.StartupUI==null)return;
        started=true;host=new GameObject("PrologueFreshBot");UnityEngine.Object.DontDestroyOnLoad(host);
        host.AddComponent<V067CoroutineHost>().StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while(!finished)
        {
            bool more;object next=null;
            try{more=run.MoveNext();if(more)next=run.Current;}catch(Exception e){Finish(false,e.ToString());yield break;}
            if(!more){Finish(true,"Default New Game -> opening -> real prologue -> starter ceremony; explicit skip and Tower archive confirmation.");yield break;}
            yield return next;
        }
    }
    static GameObject Find(string name,string parent=null)=>UnityEngine.Object.FindObjectsOfType<Transform>().FirstOrDefault(t=>t.name==name&&t.gameObject.activeInHierarchy&&(parent==null||HasParent(t,parent)))?.gameObject;
    static bool HasParent(Transform t,string parent){for(;t!=null;t=t.parent)if(t.name.Contains(parent))return true;return false;}
    static void Click(string name,string parent=null)
    {
        var b=Find(name,parent)?.GetComponent<Button>();Check(b!=null&&b.interactable,"Unavailable "+name+" / "+parent);
        var data=new PointerEventData(EventSystem.current){pointerId=GameInput.TouchMode?0:-1,button=PointerEventData.InputButton.Left};
        if(SessionState.GetBool(Graphics,false))
        {
            Canvas.ForceUpdateCanvases();var c=b.GetComponentInParent<Canvas>().rootCanvas;
            data.position=RectTransformUtility.WorldToScreenPoint(c.renderMode==RenderMode.ScreenSpaceOverlay?null:c.worldCamera,b.transform.TransformPoint(((RectTransform)b.transform).rect.center));
            var hits=new System.Collections.Generic.List<RaycastResult>();EventSystem.current.RaycastAll(data,hits);
            Check(hits.Count>0&&ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject)==b.gameObject,"Occluded "+name+": "+(hits.Count==0?"none":hits[0].gameObject.name));
        }
        ExecuteEvents.Execute(b.gameObject,data,ExecuteEvents.pointerClickHandler);
    }
    static void Finish(bool success,string reason)
    {
        if(finished)return;finished=true;code=success?0:1;Directory.CreateDirectory("Docs/0.77.0");
        string suffix=SessionState.GetBool(Graphics,false)?"ui":SessionState.GetBool(Touch,false)?"touch":"playmode";
        File.WriteAllText("Docs/0.77.0/"+suffix+"-result.txt",(success?"PASS ":"FAIL ")+checks+"\n"+reason);
        store?.Dispose();store=null;
        if(autoExisted)PlayerPrefs.SetInt("InfiniteGacha_AutoEnter",previousAuto);else PlayerPrefs.DeleteKey("InfiniteGacha_AutoEnter");
        PlayerPrefs.Save();GameInput.ForceTouchForTests=false;
        Debug.Log("V077_PLAY_"+(success?"PASS ":"FAIL ")+checks+" "+reason);if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}
