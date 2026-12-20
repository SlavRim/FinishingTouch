using FinishingTouch.Dialogs;
using FinishingTouch.Entities;
using FinishingTouch.Helpers;
using FinishingTouch.StaticResources;
using RimWorld.Planet;

namespace FinishingTouch.WorldComponents;

public enum ThresholdType
{
    Static,
    Dynamic,
}
public static class ThresholdTypeLabelGetter
{
    public static string Label(this ThresholdType thresholdType) => Translations.ThresholdTypeLabel(thresholdType);
}

public class DataContext : WorldComponent
{
    public static DataContext? current = null;

    public bool enabled = true;
    public int choiceBestPawnOptionPriority = 3;
    public bool notBuildInspireCheck;
    public int addLevelByInspire = 4;
    public int addLevelByRoleEffect = 2;
    public bool allowMultiBuilderMode;
    public ThresholdType thresholdType = ThresholdType.Static;
    public int staticSkillThresholdGE = 0;
    public int dynamicSkillNegativeCorrection = 0;

    [Unsaved]
    public int staticSkillThresholdMax = 20;
    [Unsaved]
    public int dynamicSkillNegativeCorrectionMax = 20;


    public SettingDialog settingDialog = new();
    public Dictionary<int, HashSet<PawnState>> bestPawnStatesMap = new();
    public Dictionary<int, int> bestPawnLastRefreshTicks = new();
    public Dictionary<int, HashSet<PawnState>> pawnStates = new();
    public DataContext(World world) : base(world)
    {
        current = this;
    }

    public static void UpdatePawnState(Pawn pawn, WorkTypeDef def)
    {
        if (def != WorkTypeDefOf.Construction) return;
        UpdatePawnState(pawn);
        current.RefreshPawnStates();
    }
    public static void UpdatePawnState(Pawn? pawn)
    {
        if (pawn is null || !CommonHelper.ValidPawn(pawn))
        {
            return;
        }
        var mapId = pawn.Map.uniqueID;
        if (!current.bestPawnStatesMap.TryGetValue(mapId, out var bestPawnStates))
        {
            current.bestPawnStatesMap[mapId] = bestPawnStates = [];
        }

        if (!current.pawnStates.TryGetValue(mapId, out var states))
        {
            current.pawnStates[mapId] = states = [];
        }
        int skill;
        var pawnState = states.FirstOrDefault(x => x.pawn == pawn);
        if (pawnState is null)
        {
            pawnState = new PawnState(pawn);
            states.Add(pawnState);
            skill = pawnState.skill;
        }
        else
        {
            skill = pawnState.RefreshSkill();
        }
        var pawnPriority = CommonHelper.GetSettingPriority(pawn);
        if (pawnPriority > 0 && pawnPriority <= current.choiceBestPawnOptionPriority)
        {
            if (current.allowMultiBuilderMode)
            {
                switch (current.thresholdType)
                {
                    case ThresholdType.Static:
                        if (skill >= current.staticSkillThresholdGE && !bestPawnStates.Contains(pawnState))
                        {
                            bestPawnStates.Add(pawnState);
                        }
                        break;
                    case ThresholdType.Dynamic:
                        if (!bestPawnStates.Contains(pawnState))
                        {
                            bestPawnStates.Add(pawnState);
                            var maxSkill = bestPawnStates.Max(x => x.skill);
                            bestPawnStates.RemoveWhere(x => x.skill < (maxSkill - current.dynamicSkillNegativeCorrection));
                        }
                        break;
                }
            }
            else
            {
                var bestPawnState = bestPawnStates.FirstOrDefault();
                if (bestPawnState is null || skill > bestPawnState.skill)
                {
                    bestPawnStates.Clear();
                    bestPawnStates.Add(pawnState);
                }
            }
        }
    }

    public void ValidateAndRefreshPawnStates()
    {
        foreach (var states in this.pawnStates)
        {
            var removables = new Queue<PawnState>(states.Value.Where(x => !CommonHelper.ValidPawn(x.pawn) || states.Key != x.pawn.Map.uniqueID));
            while (removables.Any())
            {
                var removable = removables.Dequeue();
                if (current.allowMultiBuilderMode)
                {
                    if (bestPawnStatesMap.TryGetValue(states.Key, out var pawnStates) && pawnStates != null)
                    {
                        pawnStates.RemoveWhere(x => x.pawn == removable.pawn);
                    }
                }
                else
                {
                    if (bestPawnStatesMap.TryGetValue(states.Key, out var pawnStates) && pawnStates != null)
                    {
                        var pawnState = pawnStates.FirstOrDefault();
                        if (pawnState != null && pawnState.pawn == removable.pawn)
                        {
                            bestPawnStatesMap[states.Key].Clear();
                        }
                    }
                }
                states.Value.Remove(removable);
            }
        }

        RefreshPawnStates();
    }

    private void RefreshPawnStates()
    {
        var dc = current;
        foreach (var states in pawnStates)
        {
            var mapId = states.Key;
            if (!bestPawnStatesMap.TryGetValue(mapId, out var bestPawns))
            {
                bestPawnStatesMap[mapId] = bestPawns = new HashSet<PawnState>();
            }
            if (current.allowMultiBuilderMode)
            {
                bestPawns.Clear();
                foreach (var state in states.Value.Where(x => {
                             if (notBuildInspireCheck && CommonHelper.Inspired(x.pawn))
                             {
                                 return false;
                             }
                             var pawnPriority = CommonHelper.GetSettingPriority(x.pawn);
                             if (pawnPriority < 1 || pawnPriority > dc.choiceBestPawnOptionPriority)
                             {
                                 return false;
                             }
                             return true;
                         }))
                {
                    state.RefreshSkill();
                    bestPawns.Add(state);
                }
                switch (dc.thresholdType)
                {
                    case ThresholdType.Static:
                        bestPawns.RemoveWhere(x => x.skill < dc.staticSkillThresholdGE);
                        break;
                    case ThresholdType.Dynamic:
                        var thresholdSkill = bestPawns.Any() ? bestPawns.Max(x => x.skill) - dc.dynamicSkillNegativeCorrection : 0;
                        bestPawns.RemoveWhere(x => x.skill < thresholdSkill);
                        break;
                }
            }
            else
            {
                var bestPawn = bestPawns.FirstOrDefault();
                int bestPawnLevel = -1, bestPawnPriority = int.MaxValue;
                if (bestPawn?.pawn != null && (!notBuildInspireCheck || !CommonHelper.Inspired(bestPawn.pawn)))
                {
                    bestPawnPriority = CommonHelper.GetSettingPriority(bestPawn.pawn);
                    if (bestPawnPriority <= dc.choiceBestPawnOptionPriority)
                    {
                        bestPawnLevel = bestPawn.RefreshSkill();
                    }
                    else
                    {
                        bestPawnPriority = int.MaxValue;
                    }
                }
                foreach (var state in states.Value)
                {
                    if (bestPawnLevel >= 0 && state == bestPawn)
                    {
                        continue;
                    }
                    int pawnSkill = -1, pawnPriority = int.MaxValue;
                    if (state?.pawn is null || (notBuildInspireCheck && CommonHelper.Inspired(state.pawn)))
                    {
                        continue;
                    }
                    pawnPriority = CommonHelper.GetSettingPriority(state.pawn);
                    if (pawnPriority > dc.choiceBestPawnOptionPriority)
                    {
                        continue;
                    }
                    pawnSkill = state.RefreshSkill();
                    if (pawnSkill > bestPawnLevel)
                    {
                        bestPawnLevel = pawnSkill;
                        bestPawn = state;
                    }
                    else if (pawnSkill == bestPawnLevel && pawnPriority < bestPawnPriority)
                    {
                        bestPawnLevel = pawnSkill;
                        bestPawn = state;
                    }
                }
                bestPawns.Clear();
                if (bestPawnLevel >= 0)
                {
                    bestPawns.Add(bestPawn);
                }
            }
        }
    }

    public override void WorldComponentTick()
    {
        base.WorldComponentTick();
        if (Find.TickManager.TicksGame % CommonHelper.TICK_INTERVAL_CONTEXT == 0)
        {
            ValidateAndRefreshPawnStates();
        }
    }

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref enabled, nameof(enabled), false);
        Scribe_Values.Look(ref choiceBestPawnOptionPriority, nameof(choiceBestPawnOptionPriority), 3);
        Scribe_Values.Look(ref notBuildInspireCheck, nameof(notBuildInspireCheck), false);
        Scribe_Values.Look(ref addLevelByInspire, nameof(addLevelByInspire), 4);
        Scribe_Values.Look(ref addLevelByRoleEffect, nameof(addLevelByRoleEffect), 2);

        Scribe_Values.Look(ref allowMultiBuilderMode, nameof(allowMultiBuilderMode), false);
        Scribe_Values.Look(ref thresholdType, nameof(thresholdType), ThresholdType.Static);
        Scribe_Values.Look(ref staticSkillThresholdGE, nameof(staticSkillThresholdGE), 0);
        Scribe_Values.Look(ref dynamicSkillNegativeCorrection, nameof(dynamicSkillNegativeCorrection), 0);

        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            var onLoadDucksInsaneSkills = ModsConfig.ActiveModsInLoadOrder.Any(x => x.PackageId.ToLower() == "ducks.insaneskills");
            staticSkillThresholdMax = onLoadDucksInsaneSkills ? 100 : 20;
            dynamicSkillNegativeCorrectionMax = onLoadDucksInsaneSkills ? 100 : 20;
            staticSkillThresholdGE = Math.Min(staticSkillThresholdGE, staticSkillThresholdMax);
            dynamicSkillNegativeCorrection = Math.Min(dynamicSkillNegativeCorrection, dynamicSkillNegativeCorrectionMax);
        }
    }
}