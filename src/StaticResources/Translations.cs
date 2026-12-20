using FinishingTouch.WorldComponents;

namespace FinishingTouch.StaticResources;

/// <summary>
/// Every translation key the mod uses, so keys live in one place instead of as string literals.
/// Keys are in <c>Assets/Languages/&lt;Language&gt;/Keyed/FT_CodeBase.xml</c>.
/// </summary>
internal static class Translations
{
    // Vanilla keys
    internal static TaggedString Priority => "Priority".Translate();
    internal static TaggedString Skills => "Skills".Translate();

    internal static TaggedString IconTooltip => "FT_IconTooltip".Translate();

    internal static TaggedString EnableState(string state) => "FT_EnableState".Translate(state);
    internal static TaggedString EnableStateEnable => "FT_EnableState_Enable".Translate();
    internal static TaggedString EnableStateDisable => "FT_EnableState_Disable".Translate();

    internal static TaggedString BestPawnLabel => "FT_BestPawnLabel".Translate();
    internal static TaggedString BestPawnNotFound => "FT_BestPawnNotFound".Translate();

    internal static TaggedString ChoiceBestPawnOptionLabel => "FT_ChoiceBestPawnOptionLabel".Translate();
    internal static TaggedString ChoiceBestPawnOptionPriorityLabel => "FT_ChoiceBestPawnOptionPriorityLabel".Translate();
    internal static TaggedString ChoiceBestPawnOptionPriorityValue(int priority) => "FT_ChoiceBestPawnOptionPriorityValue".Translate(priority);
    internal static TaggedString ChoiceBestPawnOptionPriorityTips(int priority) => "FT_ChoiceBestPawnOptionPriorityTips".Translate(priority);

    internal static TaggedString AddLevelLabel => "FT_AddLevelLabel".Translate();
    internal static TaggedString AddLevelByInspireLabel => "FT_AddLevelByInspireLabel".Translate();
    internal static TaggedString NotBuildInspireLabel => "FT_NotBuildInspireLabel".Translate();
    internal static TaggedString AddLevelByInspireValue(int level) => "FT_AddLevelByInspireValue".Translate(level);
    internal static TaggedString AddLevelByInspireOnTips(int level) => "FT_AddLevelByInspireOnTips".Translate(level);
    internal static TaggedString AddLevelByInspireOffTips => "FT_AddLevelByInspireOffTips".Translate();

    internal static TaggedString AddLevelByRoleEffectLabel => "FT_AddLevelByRoleEffectLabel".Translate();
    internal static TaggedString AddLevelByRoleEffectValue(int level) => "FT_AddLevelByRoleEffectValue".Translate(level);
    internal static TaggedString AddLevelByRoleEffectOnTips(int level) => "FT_AddLevelByRoleEffectOnTips".Translate(level);
    internal static TaggedString AddLevelByRoleEffectOffTips => "FT_AddLevelByRoleEffectOffTips".Translate();

    internal static TaggedString AllowMultiBuilder => "FT_AllowMultiBuilder".Translate();
    internal static TaggedString ThresholdTypeStaticLabel => "FT_ThresholdTypeStaticLabel".Translate();
    internal static TaggedString ThresholdTypeDynamicLabel => "FT_ThresholdTypeDynamicLabel".Translate();
    internal static TaggedString StaticSkillThresholdGEValue(int skill) => "FT_StaticSkillThresholdGEValue".Translate(skill);
    internal static TaggedString StaticSkillThresholdGETips(int skill) => "FT_StaticSkillThresholdGETips".Translate(skill);
    internal static TaggedString DynamicSkillNegativeCorrectionValue(int correction) => "FT_DynamicSkillNegativeCorrectionValue".Translate(correction);
    internal static TaggedString DynamicSkillNegativeCorrectionTips(int correction) => "FT_DynamicSkillNegativeCorrectionTips".Translate(correction);
    internal static TaggedString AndNumOthers(int count) => "FT_AndNumOthers".Translate(count);

    internal static TaggedString ThresholdTypeLabel(ThresholdType thresholdType) => thresholdType switch
    {
        ThresholdType.Static => ThresholdTypeStaticLabel,
        ThresholdType.Dynamic => ThresholdTypeDynamicLabel,
        _ => thresholdType.ToString(),
    };
}
