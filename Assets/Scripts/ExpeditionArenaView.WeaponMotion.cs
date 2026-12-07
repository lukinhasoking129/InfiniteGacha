public sealed partial class ExpeditionArenaView
{
    // Observe only after existing pose/IK/equipment presentation has completed.
    void SampleWeaponMotion(ModularCharacterView view,CombatUnit unit)
    {
        var fx=CombatPresentationController.Instance;
        if(fx!=null&&view!=null)fx.SampleWeaponMotion(view,unit,fx.TimeSource.Clock);
    }
}
