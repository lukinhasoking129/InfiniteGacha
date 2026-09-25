Shader "InfiniteGacha/BattlefieldGroundURP"
{
    Properties
    {
        _MainTex("Biome Artwork", 2D) = "white" {}
        _Color("Tint", Color) = (1,1,1,1)
        _Tint("Tint Compatibility", Color) = (1,1,1,1)
        _Brightness("Brightness", Range(.5,2.5)) = 1.18
        _TextureLift("Shadow Lift", Range(0,1)) = .16
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Name "Ground"
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST, _Color, _Tint;
            float _Brightness, _TextureLift;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; float2 uv:TEXCOORD0; };
            struct Varyings { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS=TransformObjectToHClip(input.positionOS.xyz);
                output.uv=input.uv*_MainTex_ST.xy+_MainTex_ST.zw;
                return output;
            }
            half4 Frag(Varyings input):SV_Target
            {
                float3 sampled=saturate(SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,input.uv).rgb);
                float3 lifted=lerp(sampled,sqrt(sampled),_TextureLift);
                return half4(saturate(lifted*_Color.rgb*_Tint.rgb*_Brightness),1);
            }
            ENDHLSL
        }
    }
}
