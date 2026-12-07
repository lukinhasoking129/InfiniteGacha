Shader "InfiniteGacha/GameSelectionRing"
{
    Properties { _Color("Color",Color)=(.15,.9,1,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Color;
            CBUFFER_END
            struct A { float4 positionOS:POSITION; float2 uv:TEXCOORD0; };
            struct V { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; };
            V Vert(A i) { V o; o.positionCS=TransformObjectToHClip(i.positionOS.xyz); o.uv=i.uv; return o; }
            half4 Frag(V i):SV_Target
            {
                float distanceToEdge=abs(length((i.uv-.5)*2)-.85);
                float width=max(fwidth(distanceToEdge),.008);
                float alpha=1-smoothstep(.035-width,.035+width,distanceToEdge);
                return half4(_Color.rgb,_Color.a*alpha);
            }
            ENDHLSL
        }
    }
}
