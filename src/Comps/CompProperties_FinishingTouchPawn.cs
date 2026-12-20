namespace FinishingTouch.Comps;

public class CompProperties_FinishingTouchPawn : CompProperties
{
    public bool isFinishingTouchTarget;
    public CompProperties_FinishingTouchPawn()
    {
        compClass = typeof(CompFinishingTouchPawn);
    }
}