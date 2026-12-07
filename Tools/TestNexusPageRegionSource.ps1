param([string]$Version='0.100.1')
$ErrorActionPreference='Stop'
$regionProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
# Execute production code against a bounded model of synchronous notifications.
# This is NOT Unity, a native PlayMode result, or a startup-time benchmark.
$regionSource=(Get-Content -LiteralPath (Join-Path $regionProject 'Assets/Scripts/NexusPageRegion.cs') -Raw)
$safeSource=(Get-Content -LiteralPath (Join-Path $regionProject 'Assets/Scripts/Input/SafeAreaInset.cs') -Raw)
$regionModel=@'
namespace UnityEngine {
 public sealed class DisallowMultipleComponent:System.Attribute {}
 public class MonoBehaviour {
  public Transform transform; public bool isActiveAndEnabled=true;
  public T GetComponentInParent<T>() where T:class {return transform.GetComponentInParent<T>();}
 }
 public class GameObject {
  public Transform transform;
  public readonly System.Collections.Generic.Dictionary<System.Type,object> components=new System.Collections.Generic.Dictionary<System.Type,object>();
  public T AddComponent<T>() where T:new() {
   var c=new T();components[typeof(T)]=c;
   var m=c as MonoBehaviour;if(m!=null)m.transform=transform;
   return c;
  }
  public T GetComponent<T>() where T:class {object c;return components.TryGetValue(typeof(T),out c)?c as T:null;}
 }
 public class Transform {
  public Transform parent; public GameObject gameObject;
  public T GetComponent<T>() where T:class {return gameObject.GetComponent<T>();}
  public T GetComponentInParent<T>() where T:class {
   for(Transform t=this;t!=null;t=t.parent){var c=t.GetComponent<T>();if(c!=null)return c;}return null;
  }
 }
 public class RectTransform:Transform {
  Vector2 min,max,amin,amax;
  public int writes,depth,maxDepth; public System.Action changed;
  void Notify(){writes++;depth++;maxDepth=System.Math.Max(maxDepth,depth);try{if(depth>32)throw new System.InvalidOperationException("Bounded recursion reproduced");if(changed!=null)changed();}finally{depth--;}}
  public Vector2 offsetMin {get{return min;}set{min=value;Notify();}}
  public Vector2 offsetMax {get{return max;}set{max=value;Notify();}}
  public Vector2 anchorMin {get{return amin;}set{amin=value;Notify();}}
  public Vector2 anchorMax {get{return amax;}set{amax=value;Notify();}}
 }
 public class Canvas {public Canvas rootCanvas {get{return this;}}public float scaleFactor=2;}
 public struct Vector2 {
  public float x,y;public Vector2(float x,float y){this.x=x;this.y=y;}
  public static Vector2 zero {get{return new Vector2(0,0);}}public static Vector2 one {get{return new Vector2(1,1);}}
  public float sqrMagnitude {get{return x*x+y*y;}}
  public static Vector2 operator -(Vector2 a,Vector2 b){return new Vector2(a.x-b.x,a.y-b.y);}
  public static bool operator ==(Vector2 a,Vector2 b){return a.x==b.x&&a.y==b.y;}
  public static bool operator !=(Vector2 a,Vector2 b){return !(a==b);}
  public override bool Equals(object o){return o is Vector2 && this==(Vector2)o;}
  public override int GetHashCode(){return x.GetHashCode()^y.GetHashCode();}
 }
 public struct Vector2Int {public int x,y;public Vector2Int(int x,int y){this.x=x;this.y=y;}}
 public struct Rect {
  public float xMin,yMin,xMax,yMax;
  public static bool operator ==(Rect a,Rect b){return a.xMin==b.xMin&&a.yMin==b.yMin&&a.xMax==b.xMax&&a.yMax==b.yMax;}
  public static bool operator !=(Rect a,Rect b){return !(a==b);}
  public override bool Equals(object o){return o is Rect && this==(Rect)o;}
  public override int GetHashCode(){return xMin.GetHashCode();}
 }
 public static class Screen {public static int width=1920,height=1080;public static Rect safeArea=new Rect{xMin=20,yMin=10,xMax=1900,yMax=1060};}
 public static class Mathf {public static float Abs(float f){return System.Math.Abs(f);}public static float Max(float a,float b){return System.Math.Max(a,b);}}
}
public static class RegionSourceChecks {
 static int checks;
 static void Check(bool ok,string name){checks++;if(!ok)throw new System.Exception(name);}
 static void Call(object instance,string method){instance.GetType().GetMethod(method,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(instance,null);}
 static UnityEngine.RectTransform Rect(UnityEngine.Transform parent=null){var r=new UnityEngine.RectTransform();r.parent=parent;r.gameObject=new UnityEngine.GameObject();r.gameObject.transform=r;return r;}
 public static int Run(){
  // Deliberately reproduce the old unguarded callback with a safe depth ceiling.
  var old=Rect();old.changed=()=>{old.offsetMin=new UnityEngine.Vector2(16,84);};
  bool reproduced=false;try{old.offsetMin=UnityEngine.Vector2.zero;}catch(System.InvalidOperationException){reproduced=true;}
  Check(reproduced&&old.maxDepth==33,"Old synchronous-write recursion not reproduced");
  var root=Rect();root.gameObject.AddComponent<UnityEngine.Canvas>();var r=Rect(root);
  NexusPageRegion.Bind(r);var region=r.GetComponent<NexusPageRegion>();
  r.changed=()=>Call(region,"OnRectTransformDimensionsChange");Call(region,"OnEnable");
  int before=r.writes;for(int i=0;i<1000;i++)region.Apply();Check(r.writes==before,"Unchanged geometry writes");
  for(int i=0;i<500;i++){
   before=r.writes;NexusPageRegion.SetInsets(78+i%2,84+i%3);
   Check(r.writes-before<=2&&r.maxDepth<=1,"Recursive corrected layout");
   Check(r.offsetMin==new UnityEngine.Vector2(26,NexusPageRegion.Bottom+5)&&r.offsetMax==new UnityEngine.Vector2(-26,-NexusPageRegion.Top-10),"Geometry changed");
  }
  Call(region,"OnDisable");before=r.writes;NexusPageRegion.SetInsets(101,99);Check(r.writes==before,"Disabled subscription");
  Call(region,"OnEnable");Check(r.offsetMin.y==104,"Reenable insets");
  var unparented=Rect();var safe=unparented.gameObject.AddComponent<SafeAreaInset>();
  Call(safe,"OnEnable");Check(unparented.anchorMin==new UnityEngine.Vector2(20f/1920,10f/1080),"Unparented creation failed");
  unparented.parent=r;Call(safe,"OnTransformParentChanged");
  Check(unparented.anchorMin==UnityEngine.Vector2.zero&&unparented.anchorMax==UnityEngine.Vector2.one,"Reparent ownership not applied");
  Check(unparented.offsetMin==UnityEngine.Vector2.zero&&unparented.offsetMax==UnityEngine.Vector2.zero,"Nested safe area doubled");
  unparented.parent=null;Call(safe,"OnTransformParentChanged");Check(unparented.anchorMin.x>0,"Detached area stale");
  int w=UnityEngine.Screen.width;UnityEngine.Screen.width=0;before=unparented.writes;safe.Apply();Check(before==unparented.writes,"Zero screen unsafe");UnityEngine.Screen.width=w;
  var orphan=Rect();NexusPageRegion.Bind(orphan);orphan.GetComponent<NexusPageRegion>().Apply();Check(orphan.writes==0,"Missing Canvas unsafe");
  Call(region,"OnDisable");return checks;
 }
}
'@
$regionProduction=[regex]::Replace(($regionSource+"`n"+$safeSource),'(?m)^using [^;]+;\s*','')
Add-Type -TypeDefinition ("using System;`nusing UnityEngine;`n"+$regionProduction+$regionModel)
$regionCount=[RegionSourceChecks]::Run()
Write-Output "PASS $regionCount assertions: actual production C#, modeled callbacks only. NOT native Unity/PlayMode/startup timing."
