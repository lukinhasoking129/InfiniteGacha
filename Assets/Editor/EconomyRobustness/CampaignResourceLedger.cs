/// Non-mutating accounting of every boundary in the campaign bot.
public sealed class CampaignResourceLedger
{
    readonly SimulationCsv csv;
    readonly int seed, mode;
    int gold, gems, materials, supplies, essence;
    public CampaignResourceLedger(SimulationCsv csv, int seed, int mode, GameSaveData save)
    {
        this.csv = csv; this.seed = seed; this.mode = mode;
        Snapshot(save);
        csv.Row(seed, mode, 0, "initial_balance", gold, gems, materials, supplies, essence);
    }
    public void Record(GameSaveData save, int floor, string operation)
    {
        csv.Row(seed, mode, floor, operation, save.gold - gold, save.gems - gems, save.nexusMaterials - materials,
            save.trainingSupplies - supplies, save.heroEssence - essence);
        Snapshot(save);
    }
    void Snapshot(GameSaveData save)
    {
        gold = save.gold; gems = save.gems; materials = save.nexusMaterials;
        supplies = save.trainingSupplies; essence = save.heroEssence;
    }
    public void VerifyClosing(GameSaveData save, SimulationAssertions test)
    {
        test.Require(gold == save.gold && gems == save.gems && materials == save.nexusMaterials &&
            supplies == save.trainingSupplies && essence == save.heroEssence, "Campaign resources changed outside ledger boundaries");
    }
}
