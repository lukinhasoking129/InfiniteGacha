using UnityEngine;

public sealed partial class ExpeditionArenaView
{
    MaterialPropertyBlock impactProperties;
    static readonly int ImpactGlow = Shader.PropertyToID("_Glow");
    public int PresentationLayer => worldLayer;
#if UNITY_EDITOR
    public ModularCharacterView PresentationActorForValidation(string id)
    {return actors.TryGetValue(id,out Actor actor)?actor.modular:null;}
#endif
    float PresentationDelta => CombatPresentationController.Instance == null ?
        Time.unscaledDeltaTime : CombatPresentationController.Instance.TimeSource.Delta;
    float PresentationClock => CombatPresentationController.Instance == null ?
        Time.unscaledTime : CombatPresentationController.Instance.TimeSource.Clock;
    public Vector3 PresentationPosition(CombatUnit unit)
    {
        if(unit!=null && actors.TryGetValue(unit.id,out Actor actor) && actor.root!=null)return actor.root.transform.position;
        return (world==null?Vector3.zero:world.transform.position)+(unit==null?Vector3.zero:new Vector3(unit.x,unit.elevation,unit.z));
    }
    public bool TryProtectedPosition(out Vector3 point)
    {
        point=Vector3.zero;
        if(current==null || !Visible || !current.objectiveInitialized)return false;
        bool protectedObjective=current.objectiveType==MissionObjectiveType.Defense || current.objectiveType==MissionObjectiveType.Escort ||
            current.objectiveType==MissionObjectiveType.ProtectStructure;
        if(!protectedObjective)return false;
        var unit=FindUnit(current,current.objectiveTargetId);
        if(unit!=null){point=PresentationPosition(unit);return true;}
        if(objectiveRoot==null)return false;point=objectiveRoot.position;return true;
    }
    void OwnActorPresentation(Actor actor)
    {
        // Suppress autonomous wall-clock sampling in combat; the owner calls Apply explicitly.
        if(actor.modular!=null)actor.modular.enabled=false;
        if(actor.motion!=null)actor.motion.enabled=false;
    }
    public void ShowImpactFlash(string id)
    { if(id!=null && actors.TryGetValue(id,out Actor actor))actor.flashUntil=PresentationClock+.11f; }
    void ApplyImpactFlash(Actor actor)
    {
        var fx=CombatPresentationController.Instance;
        bool flash=fx!=null && fx.EffectsEnabled && !fx.ReducedFlashes && PresentationClock<actor.flashUntil;
        if(!flash && !actor.wasFlashing)return;
        if(impactProperties==null)impactProperties=new MaterialPropertyBlock();
        if(actor.flashRenderers==null && actor.avatar!=null)
        {
            actor.flashRenderers=actor.avatar.GetComponentsInChildren<Renderer>(true);actor.baseGlow=new float[actor.flashRenderers.Length];
            for(int i=0;i<actor.flashRenderers.Length;i++){actor.flashRenderers[i].GetPropertyBlock(impactProperties);actor.baseGlow[i]=impactProperties.GetFloat(ImpactGlow);}
        }
        if(actor.flashRenderers!=null)for(int i=0;i<actor.flashRenderers.Length;i++)
        {
            var renderer=actor.flashRenderers[i];if(renderer==null || renderer.sharedMaterial==null || !renderer.sharedMaterial.HasProperty(ImpactGlow))continue;
            renderer.GetPropertyBlock(impactProperties);impactProperties.SetFloat(ImpactGlow,actor.baseGlow[i]+(flash?.28f:0));renderer.SetPropertyBlock(impactProperties);
        }
        actor.wasFlashing=flash;
    }
}
