namespace FinishingTouch.Comps;

public class CompFinishingTouchFrame : ThingComp
{
    private bool finishing;
    public bool Finishing
    {
        get => finishing;
        set => finishing = ((CompProperties_FinishingTouchFrame)props).isFinishingTouchTarget && value;
    }
    /// <summary>
    /// The pawn the player ordered to build this frame; it may finish it even when it is not a best builder.
    /// Recorded only when a player-ordered job starts working. The pre-fix "forciblePawnID" key is not
    /// loaded: it was also set just by opening a right-click menu, so old values can't be trusted.
    /// </summary>
    public string orderedPawnID;

    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Values.Look(ref finishing, nameof(finishing), false);
        Scribe_Values.Look(ref orderedPawnID, nameof(orderedPawnID), null);
    }
}