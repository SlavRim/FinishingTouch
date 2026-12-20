using FinishingTouch.Helpers;
using HarmonyLib;
using JetBrains.Annotations;

namespace FinishingTouch.HarmonyPatches;

/// <summary>
/// Replaces <see cref="JobDriver_ConstructFinishFrame.MakeNewToils"/> with a source-level replica of the
/// vanilla toils for the game version being compiled, plus the Finishing Touch gate right before the
/// frame is completed. No IL is touched, so the patch does not depend on compiler-generated closure
/// names (<c>&lt;&gt;c__DisplayClassN_0</c>) or on the exact instruction layout of each game build.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(JobDriver_ConstructFinishFrame), "MakeNewToils")]
internal static class JobDriver_ConstructFinishFrame_Patch
{
    private const TargetIndex BuildingInd = TargetIndex.A;
    private const int JobEndInterval = 5000;

    [HarmonyPrefix]
    private static bool Prefix(JobDriver_ConstructFinishFrame __instance, ref IEnumerable<Toil> __result)
    {
        __result = MakeNewToils(__instance);
        return false;
    }

    private static Frame GetFrame(JobDriver driver) => (Frame)driver.job.GetTarget(BuildingInd).Thing;

#if RW_1_5_OR_GREATER
    private static bool IsBuildingAttachment(JobDriver driver) =>
        (GenConstruct.BuiltDefOf(GetFrame(driver).def) as ThingDef)?.building?.isAttachment ?? false;
#endif

    private static IEnumerable<Toil> MakeNewToils(JobDriver_ConstructFinishFrame driver)
    {
#if RW_1_6_OR_GREATER
        if (IsBuildingAttachment(driver))
        {
            yield return Toils_Goto.GotoThing(BuildingInd, PathEndMode.OnCell).FailOnDespawnedNullOrForbidden(BuildingInd);
        }
        else
        {
            yield return Toils_Goto.GotoBuild(BuildingInd).FailOnDespawnedNullOrForbidden(BuildingInd);
        }
#elif RW_1_5_OR_GREATER
        yield return Toils_Goto.GotoThing(BuildingInd, IsBuildingAttachment(driver) ? PathEndMode.OnCell : PathEndMode.Touch)
            .FailOnDespawnedNullOrForbidden(BuildingInd);
#else
        yield return Toils_Goto.GotoThing(BuildingInd, PathEndMode.Touch).FailOnDespawnedNullOrForbidden(BuildingInd);
#endif

#if RW_1_4_OR_GREATER
        var build = ToilMaker.MakeToil(nameof(MakeNewToils));
#else
        var build = new Toil();
#endif
        build.initAction = () =>
        {
            GenClamor.DoClamor(build.actor, 15f, ClamorDefOf.Construction);
            // Finishing Touch: a pawn the player ordered to build this frame may finish it later too.
            if (driver.job.playerForced)
            {
                CommonHelper.MarkOrderedPawn(GetFrame(driver), build.actor);
            }
        };
#if RW_1_6_OR_GREATER
        build.tickIntervalAction = delta => BuildTick(driver, build, delta);
#else
        build.tickAction = () => BuildTick(driver, build, 1);
#endif
        build.WithEffect(() => ((Frame)build.actor.jobs.curJob.GetTarget(BuildingInd).Thing).ConstructionEffect, BuildingInd);
        build.FailOnDespawnedNullOrForbidden(BuildingInd);
        build.FailOn(() => !GenConstruct.CanConstruct(GetFrame(driver), driver.pawn));
#if !RW_1_5_OR_GREATER
        build.FailOnCannotTouch(BuildingInd, PathEndMode.Touch);
#endif
        build.defaultCompleteMode = ToilCompleteMode.Delay;
        build.defaultDuration = JobEndInterval;
        build.activeSkill = () => SkillDefOf.Construction;
#if RW_1_5_OR_GREATER
        build.handlingFacing = true;
#endif
        yield return build;
    }

    private static void BuildTick(JobDriver driver, Toil build, int delta)
    {
        var actor = build.actor;
        var frame = GetFrame(driver);
        if (frame.resourceContainer.Count > 0 && actor.skills != null)
        {
            actor.skills.Learn(SkillDefOf.Construction, 0.25f * delta);
        }
#if RW_1_5_OR_GREATER
        actor.rotationTracker.FaceTarget(IsBuildingAttachment(driver) ? GenConstruct.GetWallAttachedTo(frame) : frame);
#endif
        var work = actor.GetStatValue(StatDefOf.ConstructionSpeed) * 1.7f * delta;
        if (frame.Stuff != null)
        {
            work *= frame.Stuff.GetStatValueAbstract(StatDefOf.ConstructionSpeedFactor);
        }
        var workToBuild = frame.WorkToBuild;
        if (actor.Faction == Faction.OfPlayer)
        {
            var successChance = actor.GetStatValue(StatDefOf.ConstructSuccessChance);
            if (!TutorSystem.TutorialMode && RimRandom.Value < 1f - Mathf.Pow(successChance, work / workToBuild))
            {
                frame.FailConstruction(actor);
                driver.ReadyForNextToil();
                return;
            }
        }
        if (frame.def.entityDefToBuild is TerrainDef)
        {
            driver.Map.snowGrid.SetDepth(frame.Position, 0f);
#if RW_1_6_OR_GREATER
            driver.Map.sandGrid?.SetDepth(frame.Position, 0f);
#endif
        }
        frame.workDone += work;
        if (!(frame.workDone >= workToBuild)) 
            return;

        // Finishing Touch: the next tick of work completes the building, so only the selected
        // best builders (or the pawn that was ordered to build it) may do it. When refused, the
        // helper ends the job and holds the frame just short of completion.
        CommonHelper.FinishingFrame(frame);
        if (!CommonHelper.CanFinishFrameWithBestPawn(frame, actor, driver.job.playerForced, true))
        {
            return;
        }
        frame.CompleteConstruction(actor);
        driver.ReadyForNextToil();
    }
}
