Shader "InfiniteGacha/BattlefieldGround"
{
    Properties
    {
        _MainTex ("Biome Artwork", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Tint ("Tint Compatibility", Color) = (1,1,1,1)
        _Brightness ("Brightness", Range(0.5,2.5)) = 1.18
        _TextureLift ("Shadow Lift", Range(0,1)) = 0.16
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry-8" }
        Pass
        {
            Cull Off
            ZWrite On
            ZTest LEqual
            CGPROGRAM
            #pragma target 2.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            fixed4 _Tint;
            float _Brightness;
            float _TextureLift;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata input)
            {
                v2f output;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                return output;
            }

            fixed4 frag(v2f input) : SV_Target
            {
                fixed3 sampled = saturate(tex2D(_MainTex, input.uv).rgb);
                fixed3 lifted = lerp(sampled, sqrt(sampled), _TextureLift);
                fixed3 tinted = lifted * _Color.rgb * _Tint.rgb * _Brightness;
                return fixed4(saturate(tinted), 1);
            }
            ENDCG
        }
    }
    Fallback "Unlit/Texture"
}
