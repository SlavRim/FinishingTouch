using FinishingTouch.Helpers;
using FinishingTouch.StaticResources;
using FinishingTouch.WorldComponents;
using HarmonyLib;
using JetBrains.Annotations;
using RimWorld.Planet;

namespace FinishingTouch.HarmonyPatches;

[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(PlaySettings))]
internal class PlaySettings_Patch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(PlaySettings.DoPlaySettingsGlobalControls), [typeof(WidgetRow), typeof(bool)])]
    private static void DoPlaySettingsGlobalControls_Postfix(WidgetRow? row, bool worldView)
    {
        if (row is null || worldView || IsWorldRendered() || Find.CurrentMap is null)
        {
            return;
        }
        var dc = DataContext.current;
        if (dc is null)
        {
            return;
        }
        var mapId = Find.CurrentMap.uniqueID;
        if (!dc.bestPawnStatesMap.TryGetValue(mapId, out var bestPawns))
        {
            return;
        }
        var preToggle = dc.enabled;
        row.ToggleableIcon(ref preToggle, Images.TEX_ICON_TINY, Translations.IconTooltip);
        if (preToggle != dc.enabled)
        {
            preToggle = !preToggle;
            if (!dc.settingDialog.opened)
            {
                dc.bestPawnStatesMap[mapId] = bestPawns = bestPawns.OrderByDescending(x => x.skill).ThenBy(x => CommonHelper.GetSettingPriority(x.pawn)).ToHashSet();
                Find.WindowStack.Add(dc.settingDialog);
            }
        }
    }

#if RW_1_6_OR_GREATER
    private static bool IsWorldRendered() => WorldRendererUtility.WorldSelected;
#else
    private static bool IsWorldRendered() => WorldRendererUtility.WorldRenderedNow;
#endif
}

[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(Pawn))]
internal class Pawn_Patch
{
    // SpawnSetup returns early without spawning for dead pawns, pawns without defs and pawns in an
    // invalid state; Spawned is only true when the normal path ran to the end.
    [HarmonyPostfix]
    [HarmonyPatch(nameof(Pawn.SpawnSetup), [typeof(Map), typeof(bool)])]
    private static void SpawnSetup_Postfix(Pawn __instance)
    {
        if (!__instance.Spawned)
            return;
        
        if(DataContext.current is null)
            return;

        DataContext.UpdatePawnState(__instance);
    }
}

[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[StaticConstructorOnStartup]
[HarmonyPatch(typeof(Pawn_WorkSettings))]
internal class Pawn_WorkSettings_Patch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(Pawn_WorkSettings.SetPriority))]
    [HarmonyPatch([typeof(WorkTypeDef), typeof(int)])]
    public static void SetPriority_Postfix(WorkTypeDef w, Pawn ___pawn)
    {
        DataContext.UpdatePawnState(___pawn, w);
    }
}

[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(WorkGiver_ConstructFinishFrames))]
internal class WorkGiver_ConstructFinishFrames_Patch
{
    // Runs where the old transpiler injected its check: after the faction and frame-type checks
    // and before every other vanilla condition. Refusing returns null like vanilla's own rejections.
    [HarmonyPrefix]
    [HarmonyPatch(nameof(WorkGiver_ConstructFinishFrames.JobOnThing), [typeof(Pawn), typeof(Thing), typeof(bool)])]
    private static bool JobOnThing_Prefix(Pawn pawn, Thing t, bool forced, ref Job __result)
    {
        if (t.Faction != pawn.Faction || t is not Frame frame)
        {
            return true;
        }
        if (CommonHelper.CanFinishFrameWithBestPawn(frame, pawn, forced, false))
        {
            return true;
        }
        __result = null;
        return false;
    }
}

[HarmonyPatch(typeof(Frame))]
class Frame_Patch
{
    // Safety net for any path that completes a frame without going through the replicated job driver
    // (another mod's driver, a patch that replaces ours, ...). The driver's own gate runs first, so for
    // vanilla jobs this check simply passes again.
    [HarmonyPrefix]
    [HarmonyPatch(nameof(Frame.CompleteConstruction), [typeof(Pawn)])]
    static bool CompleteConstruction_Prefix(Frame __instance, Pawn? worker)
    {
        // The replicated driver has already run the same check for vanilla finish jobs.
        if (worker is null || worker.jobs?.curDriver is JobDriver_ConstructFinishFrame)
        {
            return true;
        }
        CommonHelper.FinishingFrame(__instance);
        return CommonHelper.CanFinishFrameWithBestPawn(__instance, worker, worker.CurJob?.playerForced ?? false, true);
    }
}

[HarmonyPatch(typeof(InspirationHandler))]
internal class InspirationHandler_Patch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(InspirationHandler.TryStartInspiration), [typeof(InspirationDef), typeof(string), typeof(bool)
    ])]
    private static void TryStartInspiration_Postfix(InspirationHandler __instance, InspirationDef def)
    {
        if (def == InspirationDefOf.Inspired_Creativity && __instance.CurStateDef == InspirationDefOf.Inspired_Creativity)
        {
            DataContext.current.ValidateAndRefreshPawnStates();
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(InspirationHandler.EndInspiration), [typeof(Inspiration)])]
    private static void EndInspiration_Postfix(InspirationHandler __instance, Inspiration inspiration)
    {
        if (inspiration.def == InspirationDefOf.Inspired_Creativity && __instance.CurStateDef is null)
        {
            DataContext.current.ValidateAndRefreshPawnStates();
        }
    }
}