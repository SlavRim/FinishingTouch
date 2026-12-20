using FinishingTouch.Helpers;
using FinishingTouch.WorldComponents;

namespace FinishingTouch.Comps;

public class CompFinishingTouchPawn : ThingComp
{
    public override void CompTick()
    {
        base.CompTick();

        if (!parent.IsHashIntervalTick(CommonHelper.TICK_INTERVAL_COMP)) 
            return;

        DataContext.UpdatePawnState(parent as Pawn);
    }
}