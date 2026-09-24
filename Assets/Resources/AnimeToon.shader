Shader "InfiniteGacha/AnimeToon"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Texture", 2D) = "white" {}
        _Brightness ("Brightness", Range(0.2,3.0)) = 1.0
        _TextureLift ("Texture Lift", Range(0.0,1.0)) = 0.0
        _ShadowColor ("Shadow Tint", Color) = (0.20,0.25,0.36,1)
        _RimColor ("Rim Color", Color) = (0.35,0.85,1,1)
        _RimStrength ("Rim Strength", Range(0.0,1.5)) = 0.22
        _EmissionColor ("Emission Color", Color) = (0,0,0,1)
        _Emission ("Emission", Range(0.0,3.0)) = 0.0
        _OutlineColor ("Outline Color", Color) = (0.025,0.035,0.065,1)
        _OutlineWidth ("Outline Width", Range(0.0,0.05)) = 0.008
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 180

        Pass
        {
            Name "OUTLINE"
            Cull Front
            ZWrite On
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _OutlineWidth;
            fixed4 _OutlineColor;
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
            struct v2f { float4 vertex : SV_POSITION; };
            v2f vert(appdata v)
            {
                v2f o;
                v.vertex.xyz += normalize(v.normal) * _OutlineWidth;
                o.vertex = UnityObjectToClipPos(v.vertex);
                return o;
            }
            fixed4 frag(v2f i) : SV_Target { return fixed4(_OutlineColor.rgb, 1); }
            ENDCG
        }

        Pass
        {
            Name "TOON"
            Cull Back
            ZWrite On
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _Color;
            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _Brightness;
            float _TextureLift;
            fixed4 _ShadowColor;
            fixed4 _RimColor;
            float _RimStrength;
            fixed4 _EmissionColor;
            float _Emission;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };
            struct v2f
            {
                float4 vertex : SV_POSITION;
                float3 normal : TEXCOORD0;
                float3 viewDir : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };
            v2f vert(appdata v)
            {
                v2f o;
                float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.viewDir = _WorldSpaceCameraPos.xyz - worldPos;
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float3 n = normalize(i.normal + 0.0001);
                float3 lightDir = normalize(float3(-0.42, 0.82, -0.38));
                float ndl = saturate(dot(n, lightDir));
                float band = 0.48 + step(0.34, ndl) * 0.22 + step(0.68, ndl) * 0.24;
                fixed4 tex = tex2D(_MainTex, i.uv);
                fixed3 lifted = lerp(saturate(tex.rgb), sqrt(saturate(tex.rgb)), _TextureLift);
                fixed3 baseColor = lifted * _Color.rgb;
                fixed3 shaded = lerp(baseColor * _ShadowColor.rgb, baseColor, band);
                float rim = pow(1.0 - saturate(dot(n, normalize(i.viewDir))), 3.0) * _RimStrength;
                fixed3 finalColor = shaded * _Brightness + _RimColor.rgb * rim + _EmissionColor.rgb * _Emission;
                return fixed4(saturate(finalColor), 1);
            }
            ENDCG
        }
    }
    Fallback "Unlit/Texture"
}
