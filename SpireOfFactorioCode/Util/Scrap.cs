using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SpireOfFactorio.SpireOfFactorioCode.Characters;

namespace SpireOfFactorio.SpireOfFactorioCode.Util;

public sealed class Scrap : BasicCustomResource
{
    public Scrap() : base("SCRAP")
    {
    }

    public override string TexturePath =>
        "res://SpireOfFactorio/images/charui/big_scrap.png";

    // Only show the counter for the Engineer.
    // Unlike BasicCustomResource's default, this also shows it at zero.
    public override bool ShouldShowDisplay()
    {
        return Owner?.Character is Engineer;
    }

    // Preserve the existing custom tooltip and localization.
    public override HoverTip? MakeTip()
    {
        string ScrapIconSprite = "[img]res://SpireOfFactorio/images/charui/text_scrap.png[/img]";
        LocString title = new(
            "static_hover_tips",
            "SPIREOFFACTORIO-SCRAP_COUNT.title");

        LocString description = new(
            "static_hover_tips",
            "SPIREOFFACTORIO-SCRAP_COUNT.description");

        description.Add("singleScrapIcon", ScrapIconSprite);
        return new HoverTip(title, description);
    }
}

public class ScrapVar : DynamicVar
{
    public const string defaultName = "Scrap";

    public ScrapVar(int scrap)
        : this("Scrap", scrap)
    {
    }

    public ScrapVar(string name, int scrap)
        : base(name, scrap)
    {
    }
}