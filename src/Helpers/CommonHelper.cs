using FinishingTouch.Comps;
using FinishingTouch.WorldComponents;

namespace FinishingTouch.Helpers;

internal static class CommonHelper
{
    internal const int TICK_INTERVAL_COMP = GenDate.TicksPerHour / 2;
    internal const int TICK_INTERVAL_CONTEXT = GenDate.TicksPerHour;

    internal static void FinishingFrame(Frame frame)
    {
        var comp = frame.TryGetComp<CompFinishingTouchFrame>();
        if (comp != null)
        {
            comp.Finishing = true;
        }
    }

    internal static void MarkOrderedPawn(Frame frame, Pawn pawn)
    {
        var comp = frame.TryGetComp<CompFinishingTouchFrame>();
        if (comp != null)
        {
            comp.orderedPawnID = pawn.ThingID;
        }
    }

    /// <param name="forced">The player ordered this job. Has no side effects: right-click menus call
    /// <c>JobOnThing(forced: true)</c> for every selected pawn just to list options.</param>
    /// <param name="jobDriver">Called at the moment of completion: a refusal ends the pawn's job and holds the
    /// frame just short of completion, and the decision is logged in Dev Mode.</param>
    internal static bool CanFinishFrameWithBestPawn(Frame frame, Pawn pawn, bool forced, bool jobDriver)
    {
        var allowed = Decide(frame, pawn, forced, out var reason);
        if (jobDriver)
        {
            if (Prefs.DevMode)
            {
                Log.Message($"[FinishingTouch] {pawn.LabelShort} finishing {frame.LabelCap}: {(allowed ? "ALLOWED" : "REFUSED")} ({reason})");
            }
            if (!allowed)
            {
                pawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
                frame.workDone = frame.WorkToBuild - 1f;
            }
        }
        return allowed;
    }

    static bool Decide(Frame frame, Pawn pawn, bool forced, out string reason)
    {
        var dc = DataContext.current;
        if (forced)
        {
            reason = "player-ordered job, or prioritized work the player ordered at this spot";
            return true;
        }
        if (dc is null || !dc.enabled)
        {
            reason = "mod disabled in this save";
            return true;
        }
        if (frame.Faction != Faction.OfPlayer)
        {
            reason = "frame not owned by the player";
            return true;
        }
        var comp = frame.TryGetComp<CompFinishingTouchFrame>();
        if (comp is null)
        {
            reason = "frame has no Finishing Touch comp";
            return true;
        }
        if (!comp.Finishing)
        {
            reason = "building has no quality";
            return true;
        }
        HashSet<Entities.PawnState> bestPawns = null;
        var isBestPawn = pawn.Map != null
            && dc.bestPawnStatesMap.TryGetValue(pawn.Map.uniqueID, out bestPawns)
            && bestPawns != null
            && bestPawns.Any(x => x.pawn == pawn);
        if (isBestPawn)
        {
            reason = "best builder";
            return true;
        }
        if (comp.orderedPawnID != null && pawn.ThingID == comp.orderedPawnID)
        {
            reason = "earlier ordered to build this frame";
            return true;
        }
        var bestNames = bestPawns is null || bestPawns.Count == 0 ? "none" : string.Join(", ", bestPawns.Select(x => x.pawn?.LabelShort));
        reason = $"not a best builder; best: {bestNames}";
        return false;
    }

    internal static bool ValidPawn(Pawn pawn)
    {
        var mapId = pawn.Map?.uniqueID ?? -1;
        if (mapId < 0)
        {
            return false;
        }
        return !pawn.Dead && PawnUtility.InValidState(pawn) && pawn.IsColonistPlayerControlled;
    }

    internal static bool TryGetSkillWhenWorkSettingEnabled(Pawn pawn, out int skill)
    {
        skill = GetSkillWhenSkillEnabled(pawn);
        if (skill < 0 || !SettingEnabled(pawn))
        {
            skill = -1;
            return false;
        }
        var dc = DataContext.current;
        if (dc.addLevelByInspire > 0 && Inspired(pawn))
        {
            skill += dc.addLevelByInspire;
        }
        if (dc.addLevelByRoleEffect > 0 && HasRoleEffect(pawn))
        {
            skill += dc.addLevelByRoleEffect;
        }
        return true;

    }
    internal static bool HasRoleEffect(Pawn pawn)
    {
        if (ModsConfig.IdeologyActive && pawn.Ideo != null)
        {
            var role = pawn.Ideo.GetRole(pawn);
            if (role?.def.roleEffects != null)
            {
                return role.def.roleEffects.Any(x => x is RoleEffect_ProductionQualityOffset);
            }
        }
        return false;
    }
    internal static bool Inspired(Pawn pawn) => pawn.InspirationDef == InspirationDefOf.Inspired_Creativity;
    internal static bool SettingEnabled(Pawn pawn) => pawn.workSettings != null && pawn.workSettings.WorkIsActive(WorkTypeDefOf.Construction) && pawn.workSettings.GetPriority(WorkTypeDefOf.Construction) > 0;
    internal static int GetSettingPriority(Pawn pawn) => pawn.workSettings?.GetPriority(WorkTypeDefOf.Construction) ?? 0;
    internal static int GetSkillWhenSkillEnabled(Pawn? pawn)
    {
#if DEBUG
            if (pawn is null)
            {
                Log.Warning($"FinishingTouches DEBUG: {pawn}({pawn.def.defName}) is null!!");
                return -1;
            }
            else if (pawn.skills is null)
            {
                Log.Warning($"FinishingTouches DEBUG: {pawn}({pawn.def.defName}) SkillTracker is null!!");
                return -1;
            }
            else if (pawn.skills.skills is null)
            {
                Log.Warning($"FinishingTouches DEBUG: {pawn}({pawn.def.defName}) SkillRecords is null!!");
                return -1;
            }
#endif
        if (pawn is null)
        {
            return -1;
        }
        else if (pawn.skills is null)
        {
            return -1;
        }
        else if (pawn.skills.skills is null)
        {
            return -1;
        }
        else
        {
            var skillRecord = pawn.skills.skills.FirstOrDefault(x => x.def == SkillDefOf.Construction);
            if (skillRecord is null || skillRecord.TotallyDisabled)
            {
                return -1;
            }
            else
            {
                return skillRecord.Level;
            }
        }
    }
}