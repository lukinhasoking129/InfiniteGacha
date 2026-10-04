public static class ComposedEventText
{
    // No cache/order dependence, locale-independent seed. Does not rewrite stored logs/replays.
    public static string Wrap(int seed,string core,bool source=false)
    {
        var rng=ComposedIdentityRules.Channel(seed,"event");var d=CompositionContent.Data;
        return CompositionContent.Text("event",source,GameText.Arg("core",core),
            GameText.Arg("subject",CompositionContent.Text("subject."+rng.Pick(d.eventSubjects),source)),
            GameText.Arg("verb",CompositionContent.Text("verb."+rng.Pick(d.eventVerbs),source)),
            GameText.Arg("manner",CompositionContent.Text("manner."+rng.Pick(d.eventManners),source)));
    }
    public static string Present(GameSaveData save,MissionRun run,string persisted,string display)
    {
        // Existing worlds keep their historical prose. Combat log remains brief/unadorned.
        if(save?.worldIdentity?.generatorVersion!=2||run!=null||string.IsNullOrEmpty(display))return display;
        return Wrap(unchecked(save.worldSeed^WorldIdentityRules.Hash(persisted)),display);
    }
}
