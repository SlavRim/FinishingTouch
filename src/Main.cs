using FinishingTouch.Comps;
using HarmonyLib;

namespace FinishingTouch;

[StaticConstructorOnStartup]
public static class Main
{
    static Main()
    {
        MainProcesses.DefInjection();
        MainProcesses.HarmonyPatch();
    }

    private static class MainProcesses
    {
        public static void DefInjection()
        {
            DefInjectionPawn();
            DefInjectionFrame();
        }

        private static void DefInjectionPawn()
        {
            foreach (var raceDef in DefDatabase<ThingDef>.AllDefs.Where(x => x.race?.Humanlike ?? false))
            {
                var prop = new CompProperties_FinishingTouchPawn();
                prop.isFinishingTouchTarget = raceDef.race?.Humanlike ?? false;

                raceDef.comps.Add(prop);
            }
        }
        // Covers vanilla frames and any mod frame def (e.g. Replace Stuff's replace frames), since
        // all defs, generated ones included, exist by the time static constructors run.
        private static void DefInjectionFrame()
        {
            foreach (var frameDef in DefDatabase<ThingDef>.AllDefs)
            {
                if (!IsFrameDef(frameDef) || frameDef.comps.Any(x => x is CompProperties_FinishingTouchFrame))
                {
                    continue;
                }
                frameDef.comps.Add(new CompProperties_FinishingTouchFrame
                {
                    isFinishingTouchTarget = frameDef.entityDefToBuild is ThingDef builtDef && builtDef.HasComp(typeof(CompQuality)),
                });
            }
        }

        private static bool IsFrameDef(ThingDef def) =>
            def.IsFrame || (def.thingClass != null && typeof(Frame).IsAssignableFrom(def.thingClass));

        public static void HarmonyPatch()
        {
            var harmony = new Harmony("miyamiya.FinishingTouch");
            HarmonyPatch_Automatic(harmony);
            HarmonyPatches.ReplaceStuff_Patch.TryPatch(harmony);
        }

        private static void HarmonyPatch_Automatic(Harmony harmony)
        {
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }
    }
}