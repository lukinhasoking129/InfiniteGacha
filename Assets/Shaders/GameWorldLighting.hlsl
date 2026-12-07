#ifndef INFINITE_GACHA_WORLD_LIGHTING
#define INFINITE_GACHA_WORLD_LIGHTING
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
float4 _GameAmbientSky, _GameAmbientGround, _GameFogColor, _GameLightingParameters;
float3 GameAmbient(float3 normal)
{
    if (_GameLightingParameters.x > .5)
        return lerp(_GameAmbientGround.rgb,_GameAmbientSky.rgb,saturate(normal.y*.5+.5));
    return max(SampleSH(normal),float3(.12,.14,.18));
}
float3 GameFog(float3 color, float3 position)
{
    float amount=saturate((distance(_WorldSpaceCameraPos,position)-_GameLightingParameters.y)/max(1,_GameLightingParameters.z-_GameLightingParameters.y));
    return lerp(color,_GameFogColor.rgb,amount*_GameLightingParameters.w*_GameLightingParameters.x);
}
float3 GameAdditional(float3 normal,float3 position)
{
    float3 result=0;
    #if defined(_ADDITIONAL_LIGHTS)
    uint count=GetAdditionalLightsCount();
    for(uint i=0;i<count;i++)
    { Light light=GetAdditionalLight(i,position); result+=light.color*saturate(dot(normal,light.direction))*light.distanceAttenuation*.6; }
    #endif
    return result;
}
float4 GameOutline(float3 positionOS,float3 normalOS,float pixels)
{
    float3 world=TransformObjectToWorld(positionOS);
    float4 clip=TransformWorldToHClip(world);
    float4 next=TransformWorldToHClip(world+TransformObjectToWorldNormal(normalOS));
    float2 direction=next.xy/max(.001,next.w)-clip.xy/max(.001,clip.w);
    direction=direction/max(.001,length(direction));
    clip.xy+=direction*pixels*2/_ScreenParams.xy*clip.w;
    return clip;
}
#endif
