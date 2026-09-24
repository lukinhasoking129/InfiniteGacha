Shader "InfiniteGacha/ArenaFlat"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Texture", 2D) = "white" {}
        _Brightness ("Brightness", Range(0.2,3.0)) = 1.0
        _TextureLift ("Texture Lift", Range(0.0,1.0)) = 0.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _Color;
            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _Brightness;
            float _TextureLift;
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct v2f { float4 vertex : SV_POSITION; float3 normal : TEXCOORD0; float2 uv : TEXCOORD1; };
            v2f vert(appdata v)
            { v2f o; o.vertex = UnityObjectToClipPos(v.vertex); o.normal = UnityObjectToWorldNormal(v.normal); o.uv = TRANSFORM_TEX(v.uv, _MainTex); return o; }
            fixed4 frag(v2f i) : SV_Target
            {
                float shade = 0.62 + 0.38 * saturate(dot(normalize(i.normal + 0.0001), normalize(float3(0.4,1,-0.5))));
                fixed4 tex = tex2D(_MainTex, i.uv);
                fixed3 lifted = lerp(saturate(tex.rgb), sqrt(saturate(tex.rgb)), _TextureLift);
                return fixed4(saturate(lifted * _Color.rgb * shade * _Brightness), 1);
            }
            ENDCG
        }
    }
}
