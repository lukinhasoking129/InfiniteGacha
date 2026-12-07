Shader "InfiniteGacha/ManhwaCharacterURP"
{
    Properties
    {
        _MainTex("Surface Atlas",2D)="white"{}
        _Skin("Skin",Color)=(.78,.55,.4,1)
        _Hair("Hair",Color)=(.08,.05,.03,1)
        _Cloth("Cloth",Color)=(.08,.2,.24,1)
        _Eyes("Eyes",Color)=(.2,.4,.5,1)
        _Rust("Rust",Range(0,1))=0
        _Glow("Glow",Range(0,1))=0
        _Outline("Outline",Float)=.0012
        _OutlinePixels("Outline Pixels",Range(0,3))=.7
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Name "Toon"
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "GameWorldLighting.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST, _Skin, _Hair, _Cloth, _Eyes;
            float _Rust, _Glow, _Outline, _OutlinePixels;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; float3 normalOS:NORMAL; float2 uv:TEXCOORD0; float4 color:COLOR; };
            struct Varyings { float4 positionCS:SV_POSITION; float3 normalWS:TEXCOORD0; float3 positionWS:TEXCOORD1; float2 uv:TEXCOORD2; float4 color:TEXCOORD3; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS=TransformObjectToHClip(input.positionOS.xyz);
                output.positionWS=TransformObjectToWorld(input.positionOS.xyz);
                output.normalWS=TransformObjectToWorldNormal(input.normalOS);
                output.uv=input.uv*_MainTex_ST.xy+_MainTex_ST.zw;
                output.color=input.color;
                return output;
            }
            half4 Frag(Varyings input):SV_Target
            {
                int category=(int)floor(input.color.r*16+.001);
                float3 color=_Skin.rgb;
                if(category==1)color=_Hair.rgb;
                else if(category==2)color=_Cloth.rgb;
                else if(category==3)color=float3(.045,.053,.083);
                else if(category==4)color=float3(.26,.115,.052);
                else if(category==5)color=lerp(float3(.47,.58,.72),float3(.32,.15,.065),_Rust);
                else if(category==6)color=float3(.52,.34,.14);
                else if(category==7)color=_Eyes.rgb;
                else if(category==8)color=float3(.81,.79,.70);
                else if(category==9)color=float3(.015,.014,.025);
                else if(category==10)color=float3(.44,.20,.17);
                else if(category==11)color=float3(.10,.66,.73);
                float2 quadrant=category==4?float2(.5,.5):category==5||category==6?float2(0,0):category==2?float2(.5,0):float2(0,.5);
                float atlas=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,quadrant+.015+frac(input.uv*3)*.47).r;
                if(category==2||category==3||category==8)color*=lerp(.88,1.04,atlas);
                if(category==4)color*=lerp(.72,1.12,atlas);
                float3 normal=normalize(input.normalWS);
                Light light=GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                float ndl=dot(normal,light.direction);
                float shade=lerp(.48,.98,smoothstep(-.08,.22,ndl))*lerp(.82,1,light.shadowAttenuation);
                float3 viewDir=GetWorldSpaceNormalizeViewDir(input.positionWS);
                float halfDot=saturate(dot(normal,normalize(light.direction+viewDir)));
                float rim=pow(1-saturate(dot(normal,viewDir)),3);
                if(category==0){color*=lerp(float3(.75,.61,.62),float3(1.04,1.01,.98),smoothstep(-.28,.35,ndl));color+=rim*float3(.04,.027,.024);}
                else if(category==5||category==6)
                {
                    float band=smoothstep(-.15,.11,reflect(-viewDir,normal).y)*.58+smoothstep(.65,.78,reflect(-viewDir,normal).y)*.2;
                    float polish=1-saturate(_Rust);
                    color=color*lerp(.38,1.1,band)*lerp(.8,1,atlas)+float3(.72,.83,1)*pow(halfDot,72)*1.2*polish;
                    color+=rim*float3(.32,.41,.54)*polish;
                    if(category==6)color*=float3(1.15,.91,.58);
                }
                else if(category==4)color=color*shade+pow(halfDot,12)*float3(.07,.044,.027)+rim*.016;
                else if(category==1)color=color*lerp(.58,1.12,smoothstep(-.1,.28,ndl))+pow(halfDot,18)*.07+rim*.021;
                else if(category==7){color*=lerp(.55,1.32,saturate(1-input.uv.y));color+=pow(halfDot,38)*.22;}
                else color=color*shade+rim*float3(.025,.037,.05);
                if(category==11)color+=_Glow*.25;
                // Material-specific painted response above remains intact, but
                // every category now participates in real color/intensity/shadow.
                float3 illumination=GameAmbient(normal)+light.color*lerp(.28,1,light.shadowAttenuation)*.73;
                illumination+=GameAdditional(normal,input.positionWS);
                color*=illumination;
                if(category==11)color+=_Glow*float3(.08,.65,.72);
                return half4(GameFog(max(0,color),input.positionWS),1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Outline"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Front
            HLSLPROGRAM
            #pragma vertex VertOutline
            #pragma fragment FragOutline
            #include "GameWorldLighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST, _Skin, _Hair, _Cloth, _Eyes;
            float _Rust, _Glow, _Outline, _OutlinePixels;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; float3 normalOS:NORMAL; float4 color:COLOR; };
            float4 VertOutline(Attributes input):SV_POSITION
            {
                int category=(int)floor(input.color.r*16+.001);
                float amount=category==7||category==9||category==10?0:category==0?.24:category==1?.62:1;
                return GameOutline(input.positionOS.xyz,input.normalOS,_OutlinePixels*amount);
            }
            half4 FragOutline():SV_Target { return half4(.023,.027,.045,1); }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0 Cull Off
            HLSLPROGRAM
            #pragma vertex GameShadowVertex
            #pragma fragment GameShadowFragment
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "GameShadowCaster.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST, _Skin, _Hair, _Cloth, _Eyes;
            float _Rust, _Glow, _Outline, _OutlinePixels;
            CBUFFER_END
            ENDHLSL
        }
    }
}
