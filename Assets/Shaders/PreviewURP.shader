Shader "InfiniteGacha/PreviewURP"
{
    Properties { _Color("Tint",Color)=(.2,1,.6,.5) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Name "Preview"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Color;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; };
            float4 Vert(Attributes input):SV_POSITION { return TransformObjectToHClip(input.positionOS.xyz); }
            half4 Frag():SV_Target { return half4(_Color); }
            ENDHLSL
        }
    }
}
