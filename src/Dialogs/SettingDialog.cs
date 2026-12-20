using System.Text;
using FinishingTouch.Entities;
using FinishingTouch.Helpers;
using FinishingTouch.StaticResources;
using FinishingTouch.WorldComponents;

namespace FinishingTouch.Dialogs;

public class SettingDialog : Window
{
    public bool opened = false;

    public override float Margin => 0f;

    public override void DoWindowContents(Rect inRect)
    {
        var dc = DataContext.current;
        var mapId = Find.CurrentMap.uniqueID;
        var tick = Find.TickManager.TicksGame;
        if (!dc.bestPawnStatesMap.TryGetValue(mapId, out var pawnStates))
        {
            dc.bestPawnStatesMap[mapId] = pawnStates = [];
        }
        var pawnState = pawnStates.FirstOrDefault();
        var bestPawn = pawnState?.pawn;
        if (!dc.bestPawnLastRefreshTicks.TryGetValue(mapId, out var lastRefreshTick))
        {
            dc.bestPawnLastRefreshTicks[mapId] = 0;
            lastRefreshTick = 0;
        }

        var textWordWrapBk = Text.WordWrap;
        var textAnchorBk = Text.Anchor;
        var fontOriginBk = Text.Font;
        const GameFont fontBk = GameFont.Small;
        var colorBk = GUI.color;
        Text.Anchor = TextAnchor.MiddleLeft;

        var valueChanged = false;
        var heightSum = 0f;
        var boxWidth = InitialSize.x - (UIHelper.MARGIN_LEFT * 2f);
        var innerWidth = boxWidth - (UIHelper.MARGIN_LEFT * 2f);

        //TitleBar position fixed
        float titleX = inRect.x, titleY = inRect.y, titleWidth = inRect.width;
        heightSum += UIHelper.HEIGHT_ROW + UIHelper.MARGIN_TOP;

        //pawnSection
        Text.Font = GameFont.Medium;
        var pawnSection = new Rect(inRect.x + UIHelper.MARGIN_LEFT, inRect.y + heightSum, boxWidth, UIHelper.HEIGHT_SECTION_TITLE);
        heightSum += UIHelper.WriteFixedSectionTitleBox(pawnSection, Translations.BestPawnLabel, new Rect(pawnSection.x + UIHelper.MARGIN_LEFT, pawnSection.y + pawnSection.height, pawnSection.width - (UIHelper.MARGIN_LEFT * 2f), 0f), innerRect =>
        {
            var innerHeightSum = 0f;
            Text.Font = fontBk;
            var leftMarginInRow = 0f;
            if (bestPawn != null)
            {
                var pawnImage = new Rect(innerRect.x + leftMarginInRow, innerRect.y + innerHeightSum, 64f, 64f);
                var texPawn = PortraitsCache.Get(bestPawn, new Vector2(64f, 64f), Rot4.South);
                Widgets.DrawTextureFitted(pawnImage, texPawn, 1f);
                leftMarginInRow += 64f + UIHelper.MARGIN_LEFT;

                var pawnName = bestPawn.Name.ToStringFull;
                var pawnTips = $"{SkillDefOf.Construction.LabelCap}{pawnState.skill} {Translations.Priority}{bestPawn.workSettings.GetPriority(WorkTypeDefOf.Construction)}";
                var pawnNameWidth = new[] { Text.CalcSize(pawnName).x, Text.CalcSize(pawnTips).x }.Max();
                var pawnNameLabel = new Rect(innerRect.x + leftMarginInRow, innerRect.y + innerHeightSum, pawnNameWidth, 32f);
                Widgets.Label(pawnNameLabel, pawnName);
                var pawnTipsLabel = pawnNameLabel;
                pawnTipsLabel.y += 32f;
                Widgets.Label(pawnTipsLabel, pawnTips);
                var sb = new StringBuilder();
                sb.AppendLine($"{SkillDefOf.Construction.LabelCap}{Translations.Skills}: {CommonHelper.GetSkillWhenSkillEnabled(bestPawn)}");
                sb.AppendLine($"{Translations.AddLevelByInspireLabel}: {(CommonHelper.Inspired(bestPawn)? $"+{dc.addLevelByInspire}" : "-")}");
                if (ModsConfig.IdeologyActive)
                {
                    sb.AppendLine($"{Translations.AddLevelByRoleEffectLabel}: {(CommonHelper.HasRoleEffect(bestPawn) ? $"+{dc.addLevelByRoleEffect}" : "-")}");
                }
                TooltipHandler.TipRegion(pawnTipsLabel, sb.ToString());

                leftMarginInRow += pawnNameWidth + UIHelper.MARGIN_LEFT;
            }
            else
            {
                Text.Font = GameFont.Medium;
                string notFoundMessage = Translations.BestPawnNotFound;
                var labelWidth = Text.CalcSize(notFoundMessage).x;
                var notFoundLabel = new Rect(innerRect.x + leftMarginInRow, innerRect.y + innerHeightSum, labelWidth, 64f);
                Widgets.Label(notFoundLabel, notFoundMessage);
                Text.Font = fontBk;
                leftMarginInRow += labelWidth + UIHelper.MARGIN_LEFT;
            }
            if (dc.allowMultiBuilderMode && pawnStates.Count >= 2)
            {
                var plusRect = new Rect(innerRect.x + leftMarginInRow, innerRect.y + innerHeightSum, 32f, 64f);
                Widgets.DrawTextureFitted(plusRect, TexButton.Add, 1f);
                leftMarginInRow += 34f;

                Text.Font = GameFont.Medium;
                var numberOfOtherMemberText = (pawnStates.Count - 1).ToString();
                var numberRectWidth = Text.CalcSize(numberOfOtherMemberText).x;
                var numberRect = new Rect(innerRect.x + leftMarginInRow, innerRect.y + innerHeightSum, numberRectWidth, 64f);
                Widgets.Label(numberRect, numberOfOtherMemberText);
                leftMarginInRow += numberRectWidth + 2f;
                Text.Font = fontBk;

                var memberRect = new Rect(innerRect.x + leftMarginInRow, innerRect.y + innerHeightSum, 32f, 64f);
                Widgets.DrawTextureFitted(memberRect, TexCommand.GatherSpotActive, 1f);
                leftMarginInRow += 32f + UIHelper.MARGIN_LEFT;

                var sb2 = new StringBuilder();
                for (var i = 1; i < pawnStates.Count; i++)
                {
                    if (i > 1)
                    {
                        sb2.AppendLine("----------");
                    }
                    if (i == 10)
                    {
                        sb2.AppendLine(Translations.AndNumOthers(pawnStates.Count - 10));
                        break;
                    }
                    var state = pawnStates.ElementAt(i);
                    sb2.AppendLine($"{state.pawn.Name.ToStringFull}({SkillDefOf.Construction.LabelCap}{state.skill},{Translations.Priority}{state.pawn.workSettings.GetPriority(WorkTypeDefOf.Construction)})");
                }
                TooltipHandler.TipRegion(memberRect, sb2.ToString());
            }
            var refreshRect = new Rect(innerRect.x + leftMarginInRow, innerRect.y + innerHeightSum, 32f, 64f);
            if (tick <= lastRefreshTick)
            {
                Widgets.DrawTextureFitted(refreshRect, Images.TEX_ICON_RELOAD_OFF, 1f);
            }
            else
            {
                if (Widgets.ButtonImageFitted(refreshRect, Images.TEX_ICON_RELOAD_ON))
                {
                    dc.bestPawnLastRefreshTicks[mapId] = tick;
                    dc.ValidateAndRefreshPawnStates();
                    dc.bestPawnStatesMap[mapId] = pawnStates = pawnStates.OrderByDescending(x => x.skill).ThenBy(x => CommonHelper.GetSettingPriority(x.pawn)).ToHashSet();
                }
            }
            innerHeightSum += 64f + UIHelper.MARGIN_TOP;
            return innerHeightSum;
        }, fontBk);

        //choice option section
        heightSum += UIHelper.MARGIN_TOP;
        var choiseOptionSection = new Rect(inRect.x + UIHelper.MARGIN_LEFT, inRect.y + heightSum, boxWidth, UIHelper.HEIGHT_SECTION_TITLE);
        heightSum += UIHelper.WriteFixedSectionTitleBox(choiseOptionSection, Translations.ChoiceBestPawnOptionLabel, new Rect(choiseOptionSection.x + UIHelper.MARGIN_LEFT, choiseOptionSection.y + choiseOptionSection.height, choiseOptionSection.width - (UIHelper.MARGIN_LEFT * 2f), 0f), innerRect =>
        {
            var innerHeightSum = 0f;

            var choiceBestPawnOptionPriorityBk = dc.choiceBestPawnOptionPriority;
            var allowMultiBuilderModeBk = dc.allowMultiBuilderMode;
            var thresholdTypeBk = dc.thresholdType;
            var staticSkillThresholdGEBk = dc.staticSkillThresholdGE;
            var dynamicSkillNegativeCorrectionBk = dc.dynamicSkillNegativeCorrection;

            Text.Font = GameFont.Medium;
            var choiseBestPawnOptionPriorityLabel = new Rect(innerRect.x, innerRect.y + innerHeightSum, innerWidth, UIHelper.HEIGHT_ROW);
            Widgets.Label(choiseBestPawnOptionPriorityLabel, Translations.ChoiceBestPawnOptionPriorityLabel);
            Text.Font = fontBk;
            innerHeightSum += UIHelper.HEIGHT_ROW + UIHelper.MARGIN_TOP;

            var choiseBestPawnOptionPriorityInput = new Rect(innerRect.x, innerRect.y + innerHeightSum, innerWidth, UIHelper.HEIGHT_ROW);
            dc.choiceBestPawnOptionPriority = (int)Widgets.HorizontalSlider(choiseBestPawnOptionPriorityInput, dc.choiceBestPawnOptionPriority, 1, 9, true, Translations.ChoiceBestPawnOptionPriorityValue(dc.choiceBestPawnOptionPriority), "1", "9");
            innerHeightSum += UIHelper.HEIGHT_ROW;

            var choiseBestPawnOptionPriorityTips = new Rect(innerRect.x, innerRect.y + innerHeightSum, innerWidth, UIHelper.HEIGHT_ROW);
            Text.Anchor = TextAnchor.MiddleCenter;
            Widgets.Label(choiseBestPawnOptionPriorityTips, Translations.ChoiceBestPawnOptionPriorityTips(dc.choiceBestPawnOptionPriority));
            Text.Anchor = textAnchorBk;
            innerHeightSum += UIHelper.HEIGHT_ROW + UIHelper.MARGIN_TOP;

            //@@@
            var horizontalLine = new Rect(new Rect(innerRect.x, innerRect.y + innerHeightSum, innerWidth, 0.5f));
            Widgets.DrawBoxSolid(horizontalLine, Color.grey);

            Text.Font = GameFont.Medium;
            var allowMultiBuilderModeCheck = new Rect(innerRect.x, innerRect.y + innerHeightSum, innerWidth, UIHelper.HEIGHT_ROW);
            UIHelper.LabeledCheckBoxLeft(allowMultiBuilderModeCheck, Translations.AllowMultiBuilder, ref dc.allowMultiBuilderMode, ref valueChanged);
            Text.Font = fontBk;
            innerHeightSum += UIHelper.HEIGHT_ROW + UIHelper.MARGIN_TOP;

            if (dc.allowMultiBuilderMode)
            {
                var selectThresholdTypeButton = new Rect(innerRect.x, innerRect.y + innerHeightSum, 120f, UIHelper.HEIGHT_ROW);
                if (Widgets.ButtonText(selectThresholdTypeButton, dc.thresholdType.Label()))
                {
                    FloatMenuUtility.MakeMenu((ThresholdType[])Enum.GetValues(typeof(ThresholdType)), x => x.Label(), x => () => { 
                        dc.thresholdType = x;
                        dc.bestPawnLastRefreshTicks[mapId] = tick;
                        dc.ValidateAndRefreshPawnStates();
                        dc.bestPawnStatesMap[mapId] = pawnStates = pawnStates.OrderByDescending(y => y.skill).ThenBy(y => CommonHelper.GetSettingPriority(y.pawn)).ToHashSet();
                    });
                }
                var multiBuilderSliderAndDesc = new Rect(innerRect.x + 120f + UIHelper.MARGIN_LEFT, innerRect.y + innerHeightSum, innerWidth - (120f + (UIHelper.MARGIN_LEFT * 2f)), UIHelper.HEIGHT_ROW);
                switch (dc.thresholdType)
                {
                    case ThresholdType.Static:
                        dc.staticSkillThresholdGE = (int)Widgets.HorizontalSlider(multiBuilderSliderAndDesc, dc.staticSkillThresholdGE, 0, dc.staticSkillThresholdMax, true, Translations.StaticSkillThresholdGEValue(dc.staticSkillThresholdGE), "0", dc.staticSkillThresholdMax.ToString());
                        innerHeightSum += UIHelper.HEIGHT_ROW + UIHelper.MARGIN_TOP;
                        multiBuilderSliderAndDesc.y += UIHelper.HEIGHT_ROW;
                        Text.Anchor = TextAnchor.MiddleCenter;
                        Widgets.Label(multiBuilderSliderAndDesc, Translations.StaticSkillThresholdGETips(dc.staticSkillThresholdGE));
                        Text.Anchor = textAnchorBk;
                        break;
                    case ThresholdType.Dynamic:
                        dc.dynamicSkillNegativeCorrection = (int)Widgets.HorizontalSlider(multiBuilderSliderAndDesc, dc.dynamicSkillNegativeCorrection, 0, dc.dynamicSkillNegativeCorrectionMax, true, Translations.DynamicSkillNegativeCorrectionValue(dc.dynamicSkillNegativeCorrection), "0", dc.dynamicSkillNegativeCorrectionMax.ToString());
                        innerHeightSum += UIHelper.HEIGHT_ROW + UIHelper.MARGIN_TOP;
                        multiBuilderSliderAndDesc.y += UIHelper.HEIGHT_ROW;
                        Text.Anchor = TextAnchor.MiddleCenter;
                        Widgets.Label(multiBuilderSliderAndDesc, Translations.DynamicSkillNegativeCorrectionTips(dc.dynamicSkillNegativeCorrection));
                        Text.Anchor = textAnchorBk;
                        break;
                }
                innerHeightSum += UIHelper.HEIGHT_ROW + UIHelper.MARGIN_TOP;
            }
            //@@@

            if (choiceBestPawnOptionPriorityBk != dc.choiceBestPawnOptionPriority ||
                allowMultiBuilderModeBk != dc.allowMultiBuilderMode ||
                thresholdTypeBk != dc.thresholdType || 
                staticSkillThresholdGEBk != dc.staticSkillThresholdGE ||
                dynamicSkillNegativeCorrectionBk != dc.dynamicSkillNegativeCorrection)
            {
                dc.bestPawnLastRefreshTicks[mapId] = tick;
                dc.ValidateAndRefreshPawnStates();
                dc.bestPawnStatesMap[mapId] = pawnStates = pawnStates.OrderByDescending(x => x.skill).ThenBy(x => CommonHelper.GetSettingPriority(x.pawn)).ToHashSet();
            }

            return innerHeightSum;
        }, fontBk);

        //add level section
        heightSum += UIHelper.MARGIN_TOP;
        var addLevelSection = new Rect(inRect.x + UIHelper.MARGIN_LEFT, inRect.y + heightSum, boxWidth, UIHelper.HEIGHT_SECTION_TITLE);
        heightSum += UIHelper.WriteFixedSectionTitleBox(addLevelSection, Translations.AddLevelLabel, new Rect(addLevelSection.x + UIHelper.MARGIN_LEFT, addLevelSection.y + addLevelSection.height, addLevelSection.width - (UIHelper.MARGIN_LEFT * 2f), 0f), innerRect =>
        {
            var innerHeightSum = 0f;

            var notBuildInspireCheckBk = dc.notBuildInspireCheck;
            var addLevelByInspireBk = dc.addLevelByInspire;
            var addLevelByRoleEffectBk = dc.addLevelByRoleEffect;

            Text.Font = GameFont.Medium;
            var addLevelByInspireLabel = new Rect(innerRect.x, innerRect.y + innerHeightSum, innerWidth, UIHelper.HEIGHT_ROW);
            Widgets.Label(addLevelByInspireLabel, Translations.AddLevelByInspireLabel);
            Text.Font = fontBk;
            innerHeightSum += UIHelper.HEIGHT_ROW + UIHelper.MARGIN_TOP;

            var notBuildInspireCheck = new Rect(innerRect.x, innerRect.y + innerHeightSum, innerWidth, UIHelper.HEIGHT_ROW);
            UIHelper.LabeledCheckBoxLeft(notBuildInspireCheck, Translations.NotBuildInspireLabel, ref dc.notBuildInspireCheck, ref valueChanged);
            innerHeightSum += UIHelper.HEIGHT_ROW + UIHelper.MARGIN_TOP;

            if (!dc.notBuildInspireCheck)
            {
                var addLevelByInspireInput = new Rect(innerRect.x, innerRect.y + innerHeightSum, innerWidth, UIHelper.HEIGHT_ROW);
                dc.addLevelByInspire = (int)Widgets.HorizontalSlider(addLevelByInspireInput, dc.addLevelByInspire, 0, 20, true, Translations.AddLevelByInspireValue(dc.addLevelByInspire), "0", "20");
                innerHeightSum += UIHelper.HEIGHT_ROW;

                var addLevelByInspireTips = new Rect(innerRect.x, innerRect.y + innerHeightSum, innerWidth, UIHelper.HEIGHT_ROW);
                Text.Anchor = TextAnchor.MiddleCenter;
                if (dc.addLevelByInspire > 0)
                {
                    Widgets.Label(addLevelByInspireTips, Translations.AddLevelByInspireOnTips(dc.addLevelByInspire));
                }
                else
                {
                    Widgets.Label(addLevelByInspireTips, Translations.AddLevelByInspireOffTips);
                }
                Text.Anchor = textAnchorBk;
                innerHeightSum += UIHelper.HEIGHT_ROW + UIHelper.MARGIN_TOP;
            }

            if (ModsConfig.IdeologyActive)
            {
                var horizontalLine = new Rect(new Rect(innerRect.x, innerRect.y + innerHeightSum, innerWidth, 0.5f));
                Widgets.DrawBoxSolid(horizontalLine, Color.grey);

                Text.Font = GameFont.Medium;
                var addLevelByRoleEffectLabel = new Rect(innerRect.x, innerRect.y + innerHeightSum, innerWidth, UIHelper.HEIGHT_ROW);
                Widgets.Label(addLevelByRoleEffectLabel, Translations.AddLevelByRoleEffectLabel);
                Text.Font = fontBk;
                innerHeightSum += UIHelper.HEIGHT_ROW + UIHelper.MARGIN_TOP;

                var addLevelByRoleEffectInput = new Rect(innerRect.x, innerRect.y + innerHeightSum, innerWidth, UIHelper.HEIGHT_ROW);
                dc.addLevelByRoleEffect = (int)Widgets.HorizontalSlider(addLevelByRoleEffectInput, dc.addLevelByRoleEffect, 0, 20, true, Translations.AddLevelByRoleEffectValue(dc.addLevelByRoleEffect), "0", "20");
                innerHeightSum += UIHelper.HEIGHT_ROW;

                var addLevelByRoleEffectTips = new Rect(innerRect.x, innerRect.y + innerHeightSum, innerWidth, UIHelper.HEIGHT_ROW);
                Text.Anchor = TextAnchor.MiddleCenter;
                if (dc.addLevelByRoleEffect > 0)
                {
                    Widgets.Label(addLevelByRoleEffectTips, Translations.AddLevelByRoleEffectOnTips(dc.addLevelByRoleEffect));
                }
                else
                {
                    Widgets.Label(addLevelByRoleEffectTips, Translations.AddLevelByRoleEffectOffTips);
                }
                Text.Anchor = textAnchorBk;
                innerHeightSum += UIHelper.HEIGHT_ROW + UIHelper.MARGIN_TOP;
            }

            if (notBuildInspireCheckBk != dc.notBuildInspireCheck ||
                addLevelByInspireBk != dc.addLevelByInspire ||
                addLevelByRoleEffectBk != dc.addLevelByRoleEffect)
            {
                dc.bestPawnLastRefreshTicks[mapId] = tick;
                dc.ValidateAndRefreshPawnStates();
                dc.bestPawnStatesMap[mapId] = pawnStates = pawnStates.OrderByDescending(x => x.skill).ThenBy(x => CommonHelper.GetSettingPriority(x.pawn)).ToHashSet();
            }

            return innerHeightSum;
        }, fontBk);

        //TitleBar
        Text.Font = GameFont.Medium;
        var titleBar = new Rect(titleX, titleY, titleWidth, UIHelper.HEIGHT_ROW);
        GUI.DrawTexture(titleBar, ActiveTip.TooltipBGAtlas);

        string enableState = dc.enabled ? Translations.EnableStateEnable : Translations.EnableStateDisable;
        string enabledCheckBoxLabel = Translations.EnableState(enableState);
        var enabledCheckBox = new Rect(titleX, titleY, 500f, UIHelper.HEIGHT_ROW);
        UIHelper.LabeledCheckBoxLeft(enabledCheckBox, enabledCheckBoxLabel, ref dc.enabled, ref valueChanged);

        //TitlePanel Buttons
        var titleButtonBG = new Rect(titleX + titleWidth - 29f, titleY + 1f, 28f, 28f);
        Widgets.DrawTextureFitted(titleButtonBG, Images.TEX_BG_ICON, 1f);
        var titleButtonClose = new Rect(titleX + titleWidth - 26f, titleY + 5f, 22f, 22f);
        if (Widgets.ButtonImageFitted(titleButtonClose, TexButton.CloseXSmall))
        {
            Close();
        }

        windowRect.height = heightSum + UIHelper.MARGIN_TOP;

        Text.WordWrap = textWordWrapBk;
        Text.Anchor = textAnchorBk;
        Text.Font = fontOriginBk;
        GUI.color = colorBk;
    }

    public SettingDialog()
    {
        closeOnClickedOutside = true;
        doCloseButton = false;
        resizeable = false;
        absorbInputAroundWindow = true;
        forcePause = true;
        doWindowBackground = true;
        draggable = true;
    }

    public override void PostOpen()
    {
        opened = true;
    }

    public override void PreClose()
    {
        opened = false;
    }

    public override Vector2 InitialSize => new(500f, 500f);
}