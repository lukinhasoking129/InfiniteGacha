using System;

/// Additive UI state, deliberately absent from simulation/replay inputs.
[Serializable]
public sealed class SummonPresentationPreferences
{
    public int schemaVersion=1;
    public bool equipment, quick, skip, list, rarityOrder, hideSecondary;
    public int altar, size=1;
    public void Normalize()
    {
        if(schemaVersion!=1){Restore();schemaVersion=1;}
        altar=Math.Max(0,Math.Min(2,altar));size=Math.Max(0,Math.Min(2,size));
    }
    public void Restore(){equipment=quick=skip=list=rarityOrder=hideSecondary=false;altar=0;size=1;}
    public static SummonPresentationPreferences Read(GameSaveData save)
    {var p=save?.summonPresentation??new SummonPresentationPreferences();p.Normalize();return p;}
}
