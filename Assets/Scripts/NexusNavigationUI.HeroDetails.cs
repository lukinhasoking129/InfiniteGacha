// Thin command adapter: existing commands remain authoritative. No team switch
// or equipment mutation is performed while browsing the shared hero sheet.
public sealed partial class NexusNavigationUI
{
    public void ToggleFavoriteFromDetails(string id)
    {
        var save = GameSaveService.Current;
        if (save == null || GameSaveService.WriteProtected || save.activeMission != null || TeamPreparationProjection.Find(save, id) == null) return;
        ToggleFavorite(id);
    }
    public void SetDutyFromDetails(string id, HeroSquadDuty duty)
    {
        var save = GameSaveService.Current; int team = HeroRosterProjection.TeamIndex(save, id);
        if (!TeamPreparationProjection.Editable(save, team) || TeamPreparationProjection.Find(save, id) == null) return;
        party.SetDuty(id, duty, out _);
    }
    public void SetLeadershipFromDetails(string id)
    {
        var save = GameSaveService.Current; int team = HeroRosterProjection.TeamIndex(save, id);
        if (!TeamPreparationProjection.Editable(save, team) || TeamPreparationProjection.Find(save, id) == null) return;
        party.MakeLeader(id, out _);
    }
}
