using FinishingTouch.Comps;
using HarmonyLib;
using JetBrains.Annotations;

namespace FinishingTouch.HarmonyPatches;

/// <summary>
/// Fallback for Replace Stuff in case it generates replace-frame defs after our static constructor.
/// Main.DefInjectionFrame already handles defs that exist at startup; the duplicate check keeps the two
/// from adding the comp twice. Uses only <c>__result</c>, so it does not depend on Replace Stuff's
/// parameter names, and any patching failure is logged instead of breaking mod startup.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
internal static class ReplaceStuff_Patch
{
    internal static void TryPatch(Harmony harmony)
    {
        var method = AccessTools.Method(AccessTools.TypeByName("Replace_Stuff.ThingDefGenerator_ReplaceFrame"), "NewReplaceFrameDef_Thing");
        if (method is null || method.ReturnType != typeof(ThingDef))
        {
            return;
        }
        try
        {
            harmony.Patch(method, postfix: new HarmonyMethod(typeof(ReplaceStuff_Patch), nameof(NewReplaceFrameDef_Thing_Postfix)));
        }
        catch (Exception e)
        {
            Log.Warning($"[FinishingTouch] Could not patch Replace Stuff frame generation: {e}");
        }
    }

    private static void NewReplaceFrameDef_Thing_Postfix(ThingDef? __result)
    {
        if (__result?.comps is null || __result.comps.Any(x => x is CompProperties_FinishingTouchFrame))
        {
            return;
        }
        __result.comps.Add(new CompProperties_FinishingTouchFrame
        {
            isFinishingTouchTarget = __result.entityDefToBuild is ThingDef builtDef && builtDef.HasComp(typeof(CompQuality)),
        });
    }
}
