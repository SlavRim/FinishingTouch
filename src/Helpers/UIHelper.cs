namespace FinishingTouch.Helpers;

[StaticConstructorOnStartup]
internal static class UIHelper
{
    public const float MARGIN_TOP = 5f;
    public const float MARGIN_LEFT = 5f;
    public const float SIZE_BUTTON = 30f;

    public const float HEIGHT_ROW = 30f;
    public const float HEIGHT_SECTION_TITLE = 30f;
    public const float WIDTH_CHECKBOX = 30f;


    public static float WriteFixedSectionTitleBox(Rect inRect, string title, Rect innerRect, Func<Rect, float> innerAction, GameFont orgFont, GameFont newFont = GameFont.Medium, bool titleBg = true)
    {
        if (titleBg)
        {
            Widgets.DrawTitleBG(inRect);
        }
        var buttonRect = new Rect(inRect.x, inRect.y, SIZE_BUTTON, inRect.height);
        var labelRect = new Rect(inRect.x + buttonRect.width + MARGIN_LEFT, inRect.y, inRect.width - (buttonRect.width + MARGIN_LEFT), inRect.height);
        Widgets.DrawTextureFitted(buttonRect, TexButton.Collapse, 1f);
        Text.Font = newFont;
        Widgets.Label(labelRect, title);
        Text.Font = orgFont;
        float innerHeight = 0;
        innerHeight = innerAction(innerRect);
        var boxRect = new Rect(inRect.x, inRect.y + inRect.height, inRect.width, innerHeight);
        Widgets.DrawBox(boxRect);
        return HEIGHT_SECTION_TITLE + innerHeight;
    }

    private static bool SingleCheckBox(float x, float y, ref bool checkOn, ref bool valueChanged, float imageSize, Texture2D texChecked, Texture2D texUnchecked)
    {
        var bk = checkOn;

        var checkVec = new Vector2(x, y);
        Widgets.Checkbox(checkVec, ref checkOn);

        valueChanged |= bk != checkOn;
        return bk != checkOn;
    }

    public static bool SingleCheckBox(Rect inRect, ref bool checkOn, ref bool valueChanged, float imageSize, Texture2D texChecked, Texture2D texUnchecked)
    {
        var x = inRect.x + ((WIDTH_CHECKBOX - Widgets.CheckboxSize) * 0.5f);
        var y = inRect.y + ((HEIGHT_ROW - Widgets.CheckboxSize) * 0.5f);
        return SingleCheckBox(x, y, ref checkOn, ref valueChanged, imageSize, texChecked, texUnchecked);
    }

    public static bool LabeledCheckBoxLeft(Rect inRect, string text, ref bool checkOn, ref bool valueChanged, float imageSize = Widgets.CheckboxSize, Texture2D texChecked = null, Texture2D texUnchecked = null)
    {
        var nowChanged = SingleCheckBox(inRect, ref checkOn, ref valueChanged, imageSize, texChecked, texUnchecked);
        var labelRect = new Rect(inRect.x + WIDTH_CHECKBOX, inRect.y, inRect.width - WIDTH_CHECKBOX, inRect.height);
        Widgets.Label(labelRect, text);
        return nowChanged;
    }
}