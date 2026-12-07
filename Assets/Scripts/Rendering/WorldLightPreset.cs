using UnityEngine;

/// <summary>Read-only presentation projection of existing biome/weather/time data.</summary>
public struct WorldLightPreset
{
    public Color key, sky, ground, fog;
    public float intensity, fogStart, fogEnd, fogStrength;
    public Vector3 rotation;
    public static WorldLightPreset Base => new WorldLightPreset {
        key = new Color(1,.88f,.74f), sky = new Color(.24f,.32f,.43f), ground = new Color(.13f,.16f,.13f),
        fog = new Color(.12f,.21f,.30f), intensity = 1.15f, rotation = new Vector3(48,-32,0),
        fogStart = 32, fogEnd = 90, fogStrength = .16f };
    public static WorldLightPreset Preview => new WorldLightPreset {
        key = new Color(1,.93f,.85f), sky = new Color(.34f,.40f,.50f), ground = new Color(.19f,.20f,.23f),
        fog = Color.black, intensity = 1.05f, rotation = new Vector3(35,-25,0), fogStart = 80, fogEnd = 100 };
    public static WorldLightPreset Mission(MissionRun run)
    {
        var p = Base;
        if (run == null) return p;
        p.fogStart = 27; p.fogEnd = 95;
        switch (run.battlefield)
        {
            case BattlefieldType.Forest: p.fog = new Color(.12f,.22f,.19f); break;
            case BattlefieldType.Cavern: p.key = new Color(.70f,.84f,1); p.fog = new Color(.10f,.16f,.23f); p.intensity = .9f; break;
            case BattlefieldType.Swamp: p.fog = new Color(.15f,.23f,.20f); p.fogStrength = .23f; break;
            case BattlefieldType.BurningVillage: p.key = new Color(1,.73f,.53f); p.fog = new Color(.24f,.16f,.13f); break;
            case BattlefieldType.FrozenPass: p.key = new Color(.89f,.95f,1); p.fog = new Color(.47f,.61f,.70f); break;
        }
        switch (run.timeOfDay)
        {
            case MissionTimeOfDay.Night:
                p.key = new Color(.55f,.69f,1); p.sky = new Color(.14f,.20f,.33f); p.ground = new Color(.07f,.10f,.16f);
                p.intensity = .8f; p.fog *= .55f; break;
            case MissionTimeOfDay.Dawn: p.key = new Color(1,.79f,.62f); p.rotation = new Vector3(28,-55,0); break;
            case MissionTimeOfDay.Dusk: p.key = new Color(1,.74f,.67f); p.sky = new Color(.27f,.25f,.36f); p.rotation = new Vector3(28,40,0); break;
        }
        if (run.weather == MissionWeather.Rain || run.weather == MissionWeather.Storm)
        { p.intensity *= .82f; p.fogStrength = Mathf.Max(p.fogStrength,.24f); p.key = Color.Lerp(p.key,new Color(.72f,.81f,.91f),.3f); }
        else if(run.weather==MissionWeather.Fog)
        { p.fogStart=16; p.fogEnd=75; p.fogStrength=.42f; }
        return p;
    }
}
