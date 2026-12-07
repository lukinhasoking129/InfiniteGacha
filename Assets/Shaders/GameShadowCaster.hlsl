#ifndef INFINITE_GACHA_SHADOW_CASTER
#define INFINITE_GACHA_SHADOW_CASTER
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
float3 _LightDirection, _LightPosition;
struct ShadowAttributes { float4 positionOS:POSITION; float3 normalOS:NORMAL; };
float4 GameShadowVertex(ShadowAttributes input):SV_POSITION
{
    float3 world=TransformObjectToWorld(input.positionOS.xyz);
    float3 normal=TransformObjectToWorldNormal(input.normalOS);
    #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
    float3 direction=normalize(_LightPosition-world);
    #else
    float3 direction=_LightDirection;
    #endif
    float4 clip=TransformWorldToHClip(ApplyShadowBias(world,normal,direction));
    #if UNITY_REVERSED_Z
    clip.z=min(clip.z,UNITY_NEAR_CLIP_VALUE*clip.w);
    #else
    clip.z=max(clip.z,UNITY_NEAR_CLIP_VALUE*clip.w);
    #endif
    return clip;
}
half4 GameShadowFragment():SV_Target { return 0; }
#endif
