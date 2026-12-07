Shader "InfiniteGacha/AnimeToonURP"
{
    Properties
    {
        _Color("Color", Color) = (1,1,1,1)
        _MainTex("Texture", 2D) = "white" {}
        _Brightness("Brightness", Range(0.2,3)) = 1
        _TextureLift("Texture Lift", Range(0,1)) = 0
        _ShadowColor("Shadow Tint", Color) = (.2,.25,.36,1)
        _RimColor("Rim Color", Color) = (.35,.85,1,1)
        _RimStrength("Rim Strength", Range(0,1.5)) = .22
        _EmissionColor("Emission Color", Color) = (0,0,0,1)
        _Emission("Emission", Range(0,3)) = 0
        _OutlineColor("Outline Color", Color) = (.025,.035,.065,1)
        _OutlineWidth("Outline Width", Range(0,.05)) = .008
        _OutlinePixels("Outline Pixels", Range(0,3)) = .8
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Name "Toon"
            Tags { "LightMode"="UniversalForward" }
            Cull Back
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
            float4 _Color, _MainTex_ST, _ShadowColor, _RimColor, _EmissionColor, _OutlineColor;
            float _Brightness, _TextureLift, _RimStrength, _Emission, _OutlineWidth, _OutlinePixels;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; float3 normalOS:NORMAL; float2 uv:TEXCOORD0; };
            struct Varyings { float4 positionCS:SV_POSITION; float3 normalWS:TEXCOORD0; float3 positionWS:TEXCOORD1; float2 uv:TEXCOORD2; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS=TransformObjectToHClip(input.positionOS.xyz);
                output.positionWS=TransformObjectToWorld(input.positionOS.xyz);
                output.normalWS=TransformObjectToWorldNormal(input.normalOS);
                output.uv=input.uv*_MainTex_ST.xy+_MainTex_ST.zw;
                return output;
            }
            half4 Frag(Varyings input):SV_Target
            {
                float3 normal=normalize(input.normalWS+0.0001);
                Light light=GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                float lit=saturate(dot(normal,light.direction));
                float band=.48+step(.34,lit)*.22+step(.68,lit)*.24;
                float3 sampled=saturate(SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,input.uv).rgb);
                float3 lifted=lerp(sampled,sqrt(sampled),_TextureLift);
                float3 baseColor=lifted*_Color.rgb;
                float shadow=lerp(.26,1,light.shadowAttenuation);
                float3 tint=lerp(_ShadowColor.rgb,float3(1,1,1),band);
                float3 shaded=baseColor*(GameAmbient(normal)+tint*light.color*shadow*.78+GameAdditional(normal,input.positionWS));
                float rim=pow(1-saturate(dot(normal,GetWorldSpaceNormalizeViewDir(input.positionWS))),3)*_RimStrength;
                return half4(GameFog(max(0,shaded*_Brightness+_RimColor.rgb*rim*.6+_EmissionColor.rgb*_Emission),input.positionWS),1);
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
            float4 _Color, _MainTex_ST, _ShadowColor, _RimColor, _EmissionColor, _OutlineColor;
            float _Brightness, _TextureLift, _RimStrength, _Emission, _OutlineWidth, _OutlinePixels;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; float3 normalOS:NORMAL; };
            float4 VertOutline(Attributes input):SV_POSITION
            { return GameOutline(input.positionOS.xyz,input.normalOS,_OutlineWidth>.00001?_OutlinePixels:0); }
            half4 FragOutline():SV_Target { return half4(_OutlineColor.rgb,1); }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0 Cull Back
            HLSLPROGRAM
            #pragma vertex GameShadowVertex
            #pragma fragment GameShadowFragment
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "GameShadowCaster.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Color, _MainTex_ST, _ShadowColor, _RimColor, _EmissionColor, _OutlineColor;
            float _Brightness, _TextureLift, _RimStrength, _Emission, _OutlineWidth, _OutlinePixels;
            CBUFFER_END
            ENDHLSL
        }
    }
}
