Shader "Hidden/InfiniteGacha/AnimePost"
{
    Properties
    {
        _MainTex ("Source", 2D) = "white" {}
        _ShadowTint ("Shadow Tint", Color) = (0.12,0.16,0.30,1)
        _HighlightTint ("Highlight Tint", Color) = (0.95,0.90,1,1)
        _Saturation ("Saturation", Range(0,2)) = 1.12
        _Contrast ("Contrast", Range(0.5,1.8)) = 1.08
        _Vignette ("Vignette", Range(0,0.8)) = 0.18
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            fixed4 _ShadowTint;
            fixed4 _HighlightTint;
            float _Saturation;
            float _Contrast;
            float _Vignette;

            fixed4 frag(v2f_img i) : SV_Target
            {
                fixed4 source = tex2D(_MainTex, i.uv);
                float luminance = dot(source.rgb, float3(0.2126, 0.7152, 0.0722));
                float3 color = lerp(luminance.xxx, source.rgb, _Saturation);
                color = (color - 0.5) * _Contrast + 0.5;
                float shadowWeight = saturate((0.48 - luminance) * 1.45);
                float highlightWeight = saturate((luminance - 0.56) * 1.20);
                color = lerp(color, color * _ShadowTint.rgb * 1.55, shadowWeight * 0.24);
                color = lerp(color, color * _HighlightTint.rgb * 1.08, highlightWeight * 0.18);
                float2 centered = i.uv * 2.0 - 1.0;
                float edge = smoothstep(0.30, 1.28, dot(centered, centered));
                color *= 1.0 - edge * _Vignette;
                return fixed4(saturate(color), source.a);
            }
            ENDCG
        }
    }
    Fallback Off
}
