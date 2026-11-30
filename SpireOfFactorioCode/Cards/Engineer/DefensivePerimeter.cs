using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using SpireOfFactorio.Libraries.ConstructLib.Construct;
using SpireOfFactorio.SpireOfFactorioCode.Characters;
using SpireOfFactorio.SpireOfFactorioCode.Characters.Constructs;
using SpireOfFactorio.SpireOfFactorioCode.Util;

namespace SpireOfFactorio.SpireOfFactorioCode.Cards.Engineer;

public sealed class DefensivePerimeter : EngineerCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            return [SpireOfFactorio.SpireOfFactorioCode.Characters.Constructs.QualityGunTurret.GetHoverTip()];
        }
    }

    public override int MaxUpgradeLevel => 999999999;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [EngineerKeyWords.Construct];

    public DefensivePerimeter() : base(1, CardType.Skill, CardRarity.Ancient, TargetType.Self)
    {
        CustomResources<Scrap>.SetCanonicalCost(this, 1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await EngineerCmd.AddConstruct<Characters.Constructs.QualityGunTurret>(choiceContext, Owner, cardPlay, new ConstructCreationArgs(QualityGunTurret.BaseHp, Source: this, Position: ConstructPosition.Front));
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }


}
