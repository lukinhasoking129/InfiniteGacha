Shader "InfiniteGacha/BattlefieldGroundURP"
{
    Properties
    {
        _MainTex("Biome Artwork", 2D) = "white" {}
        _Color("Tint", Color) = (1,1,1,1)
        _Tint("Tint Compatibility", Color) = (1,1,1,1)
        _Brightness("Brightness", Range(.5,2.5)) = 1.18
        _TextureLift("Shadow Lift", Range(0,1)) = .16
        _MacroVariation("Macro Variation", Range(0,1)) = .42
        [Toggle] _StochasticTiling("Stochastic Tiling", Float) = 1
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
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #include "GameWorldLighting.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST, _Color, _Tint;
            float _Brightness, _TextureLift, _MacroVariation, _StochasticTiling;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; float3 normalOS:NORMAL; float2 uv:TEXCOORD0; };
            struct Varyings { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; float2 localXZ:TEXCOORD1; float3 positionWS:TEXCOORD2; float3 normalWS:TEXCOORD3; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS=TransformObjectToHClip(input.positionOS.xyz);
                output.uv=input.uv*_MainTex_ST.xy+_MainTex_ST.zw;
                output.localXZ=input.positionOS.xz;
                output.positionWS=TransformObjectToWorld(input.positionOS.xyz);
                output.normalWS=TransformObjectToWorldNormal(input.normalOS);
                return output;
            }
            float2 TileOffset(float2 cell)
            {
                return frac(sin(float2(dot(cell,float2(127.1,311.7)),
                    dot(cell,float2(269.5,183.3))))*43758.5453);
            }
            float3 SampleWithoutGrid(float2 uv)
            {
                float2 cell=floor(uv);
                float2 phase=frac(uv);
                float2 blend=smoothstep(float2(0.08,0.08),float2(0.92,0.92),phase);
                float3 a=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv+TileOffset(cell)).rgb;
                float3 b=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv+TileOffset(cell+float2(1,0))).rgb;
                float3 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv+TileOffset(cell+float2(0,1))).rgb;
                float3 d=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv+TileOffset(cell+float2(1,1))).rgb;
                return lerp(lerp(a,b,blend.x),lerp(c,d,blend.x),blend.y);
            }
            half4 Frag(Varyings input):SV_Target
            {
                // Stochastic four-cell blending keeps mismatched source edges
                // invisible and prevents one painted patch repeating as a grid.
                float2 macro=input.localXZ*0.067;
                float broad=sin(macro.x*1.37+sin(macro.y*0.83))*sin(macro.y*1.11+cos(macro.x*0.79));
                float3 sampled;
                [branch] if (_StochasticTiling > .5) sampled=saturate(SampleWithoutGrid(input.uv));
                else sampled=saturate(SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,input.uv).rgb);
                sampled*=1.0+_MacroVariation*broad*0.13;
                float3 lifted=lerp(sampled,sqrt(sampled),_TextureLift);
                float3 normal=normalize(input.normalWS);
                Light light=GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                float diffuse=lerp(.48,1,smoothstep(-.1,.6,dot(normal,light.direction)));
                float3 illumination=GameAmbient(normal)+light.color*diffuse*lerp(.24,1,light.shadowAttenuation)*.7;
                illumination+=GameAdditional(normal,input.positionWS);
                return half4(GameFog(max(0,lifted*_Color.rgb*_Tint.rgb*_Brightness*illumination),input.positionWS),1);
            }
            ENDHLSL
        }
    }
}
