Shader "InfiniteGacha/ManhwaCharacter"
{
 Properties {
  _MainTex ("Surface atlas", 2D) = "white" {}
  _Skin("Skin",Color)=(.78,.55,.4,1) _Hair("Hair",Color)=(.08,.05,.03,1)
  _Cloth("Cloth",Color)=(.08,.2,.24,1) _Eyes("Eyes",Color)=(.2,.4,.5,1)
  _Rust("Rust",Range(0,1))=0 _Glow("Glow",Range(0,1))=0
  _Outline("Outline width",Float)=.0012
 }
 SubShader {
  Tags {"RenderType"="Opaque" "Queue"="Geometry"}
  Pass {
   Name "Outline" Cull Front
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   float _Outline;
   float4 vert(appdata_full v):SV_POSITION {
    int category=(int)floor(v.color.r*16+.001);
    // Facial feature geometry already defines its contour. Extruding tiny
    // lips/irises made them look like stickers with a thick black frame.
    float amount=category==7||category==9||category==10?0:category==0?.24:category==1?.62:1;
    v.vertex.xyz+=v.normal*_Outline*amount;return UnityObjectToClipPos(v.vertex);
   }
   fixed4 frag():SV_Target {return fixed4(.023,.027,.045,1);}
   ENDCG
  }
  Pass {
   Name "Toon" Tags {"LightMode"="ForwardBase"} Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_fwdbase
   #pragma target 3.0
   #include "UnityCG.cginc"
   #include "AutoLight.cginc"
   struct input {float4 vertex:POSITION;float3 normal:NORMAL;float2 uv:TEXCOORD0;float4 color:COLOR;};
   struct output {float4 pos:SV_POSITION;float3 n:TEXCOORD0;float3 world:TEXCOORD1;float2 uv:TEXCOORD2;float4 color:COLOR;SHADOW_COORDS(3)};
   sampler2D _MainTex;float4 _Skin,_Hair,_Cloth,_Eyes;float _Rust,_Glow;
   output vert(input v){output o;o.pos=UnityObjectToClipPos(v.vertex);o.n=UnityObjectToWorldNormal(v.normal);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;o.uv=v.uv;o.color=v.color;TRANSFER_SHADOW(o);return o;}
   fixed4 frag(output i):SV_Target {
    int category=(int)floor(i.color.r*16+.001);float3 c=_Skin.rgb;
    if(category==1)c=_Hair.rgb;else if(category==2)c=_Cloth.rgb;else if(category==3)c=float3(.045,.053,.083);
    else if(category==4)c=float3(.26,.115,.052);else if(category==5)c=lerp(float3(.47,.58,.72),float3(.32,.15,.065),_Rust);
    else if(category==6)c=float3(.52,.34,.14);else if(category==7)c=_Eyes.rgb;else if(category==8)c=float3(.81,.79,.70);
    else if(category==9)c=float3(.015,.014,.025);else if(category==10)c=float3(.44,.20,.17);else if(category==11)c=float3(.10,.66,.73);
    float2 quadrant=category==4?float2(.5,.5):category==5||category==6?float2(0,0):category==2?float2(.5,0):float2(0,.5);
    float tex=tex2D(_MainTex,quadrant+.015+frac(i.uv*3)*.47).r;
    if(category==2||category==3||category==8)c*=lerp(.91,1.02,tex);
    if(category==4)c*=lerp(.72,1.12,tex);
    float3 n=normalize(i.n);float3 lightDir=normalize(float3(-.45,.75,-.65));
    float ndl=dot(n,lightDir);float shade=lerp(.48,.98,smoothstep(-.08,.22,ndl));
    shade*=lerp(.82,1,SHADOW_ATTENUATION(i));
    float3 viewDir=normalize(_WorldSpaceCameraPos-i.world);
    float halfDot=saturate(dot(n,normalize(lightDir+viewDir)));
    float rim=pow(1-saturate(dot(n,viewDir)),3);
    if(category==0) {
      // Warm facial shadow and stable midtones; no shiny plastic skin.
      c*=lerp(float3(.75,.61,.62),float3(1.04,1.01,.98),smoothstep(-.28,.35,ndl));
      c+=rim*float3(.04,.027,.024);
    } else if(category==5||category==6) {
      // Stylized studio/environment band plus a tight moving specular lobe.
      // Metal reads through value/reflection changes, not only a gray tint.
      float reflectedUp=reflect(-viewDir,n).y;
      float band=smoothstep(-.15,.11,reflectedUp)*.58+smoothstep(.65,.78,reflectedUp)*.2;
      float highlight=smoothstep(.86,.98,halfDot)*.65;
      float polish=1-saturate(_Rust);
      c=c*lerp(.38,1.1,band)*lerp(.8,1.0,tex)+float3(.72,.83,1)*highlight*polish;
      c+=rim*float3(.32,.41,.54)*polish;
      if(category==6)c*=float3(1.15,.91,.58);
    } else if(category==4) {
      // Leather: warm diffuse grain, broad low gloss, almost no rim.
      c=c*shade+pow(halfDot,12)*float3(.07,.044,.027)+rim*.016;
    } else if(category==1) {
      // Broad stepped lock highlight, with readable dark midtones. No wet,
      // spherical specular dots on every separate hair patch.
      float ribbon=smoothstep(.70,.82,halfDot)*(1-smoothstep(.96,1,halfDot))*.065;
      c=max(c,float3(.014,.015,.023));
      c=c*lerp(.58,1.12,smoothstep(-.10,.28,ndl))+ribbon*lerp(float3(.24,.30,.43),c,.55)+rim*.021;
    } else if(category==7) {
      c*=lerp(.55,1.32,saturate(1-i.uv.y));c+=pow(halfDot,38)*.22;
    } else {
      c=c*shade+rim*float3(.025,.037,.05);
    }
    if(category==11)c+=_Glow*.25;
    return fixed4(c,1);
   }
   ENDCG
  }
  UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
}
