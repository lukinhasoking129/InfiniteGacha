Shader "InfiniteGacha/AnimeToonURPLite"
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
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        UsePass "InfiniteGacha/AnimeToonURP/Toon"
    }
}
