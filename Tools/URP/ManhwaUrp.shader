Shader "InfiniteGacha/ManhwaURPProbe" {
 Properties {
 _MainTex("Atlas",2D)="white"{} _Skin("Skin",Color)=(.8,.6,.4,1) _Hair("Hair",Color)=(.1,.05,.04,1)
 _Cloth("Cloth",Color)=(.15,.24,.3,1) _Eyes("Eyes",Color)=(.1,.3,.5,1) _Rust("Rust",Float)=0 _Glow("Glow",Float)=0
 }
 SubShader {
 Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
  Tags{"LightMode"="UniversalForward"} Cull Off
  HLSLPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
  #pragma multi_compile _ _ADDITIONAL_LIGHTS
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
  TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
  CBUFFER_START(UnityPerMaterial)
  float4 _Skin,_Hair,_Cloth,_Eyes;float _Rust,_Glow;
  CBUFFER_END
  struct A{float4 positionOS:POSITION;float3 normalOS:NORMAL;float2 uv:TEXCOORD0;float4 color:COLOR;};
  struct V{float4 pos:SV_POSITION;float3 n:TEXCOORD0;float3 world:TEXCOORD1;float2 uv:TEXCOORD2;float4 color:COLOR;};
  V vert(A v){V o;o.pos=TransformObjectToHClip(v.positionOS.xyz);o.world=TransformObjectToWorld(v.positionOS.xyz);o.n=TransformObjectToWorldNormal(v.normalOS);o.uv=v.uv;o.color=v.color;return o;}
  half4 frag(V i):SV_Target {
   int k=(int)floor(i.color.r*16+.001);float3 c=_Skin.rgb;
   if(k==1)c=_Hair.rgb;else if(k==2)c=_Cloth.rgb;else if(k==3)c=float3(.045,.053,.083);else if(k==4)c=float3(.26,.115,.052);
   else if(k==5)c=lerp(float3(.47,.58,.72),float3(.32,.15,.065),_Rust);else if(k==6)c=float3(.52,.34,.14);else if(k==7)c=_Eyes.rgb;
   else if(k==8)c=float3(.81,.79,.70);else if(k==9)c=float3(.015,.014,.025);else if(k==10)c=float3(.44,.20,.17);else if(k==11)c=float3(.10,.66,.73);
   float2 q=k==4?float2(.5,.5):k==5||k==6?float2(0,0):k==2?float2(.5,0):float2(0,.5);
   float tex=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,q+.015+frac(i.uv*3)*.47).r;
   if(k==2||k==3||k==8)c*=lerp(.83,1.04,tex);
   if(k==4)c*=lerp(.68,1.14,tex);
   Light main=GetMainLight(TransformWorldToShadowCoord(i.world));float3 n=normalize(i.n);float ndl=dot(n,main.direction);
   float shade=lerp(.48,.98,smoothstep(-.08,.22,ndl))*lerp(.82,1,main.shadowAttenuation);
   float3 viewDir=GetWorldSpaceNormalizeViewDir(i.world);float halfDot=saturate(dot(n,normalize(main.direction+viewDir)));
   float rim=pow(1-saturate(dot(n,viewDir)),3);
   if(k==0){c*=lerp(float3(.75,.61,.62),float3(1.04,1.01,.98),smoothstep(-.28,.35,ndl));c+=rim*float3(.04,.027,.024);}
   else if(k==5||k==6){
    float reflectedUp=reflect(-viewDir,n).y;
    float band=smoothstep(-.15,.11,reflectedUp)*.58+smoothstep(.65,.78,reflectedUp)*.2;
    float polish=1-saturate(_Rust);
    c=c*lerp(.38,1.1,band)*lerp(.8,1.0,tex)+float3(.72,.83,1)*pow(halfDot,72)*1.2*polish;
    c+=rim*float3(.32,.41,.54)*polish;if(k==6)c*=float3(1.15,.91,.58);
   }
   else if(k==4)c=c*shade+pow(halfDot,9)*float3(.055,.035,.021)+rim*.018;
   else if(k==1)c=c*lerp(.65,1.14,saturate(ndl*.5+.5))+pow(halfDot,18)*.11*lerp(float3(.25,.32,.45),c,.6)+rim*.026;
   else if(k==7){c*=lerp(.55,1.32,saturate(1-i.uv.y));c+=pow(halfDot,38)*.22;}
   else c=c*shade+rim*float3(.025,.037,.05);
   #ifdef _ADDITIONAL_LIGHTS
   for(uint x=0;x<GetAdditionalLightsCount();x++){Light l=GetAdditionalLight(x,i.world);c+=l.color*saturate(dot(n,l.direction))*l.distanceAttenuation*.12;}
   #endif
   if(k==11)c+=_Glow*.25;return half4(c,1);
  }
  ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 }
}
