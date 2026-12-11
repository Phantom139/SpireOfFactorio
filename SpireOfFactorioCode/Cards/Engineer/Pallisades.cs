using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SpireOfFactorio.SpireOfFactorioCode.Powers;
using SpireOfFactorio.SpireOfFactorioCode.Util;

namespace SpireOfFactorio.SpireOfFactorioCode.Cards.Engineer;

public sealed class Pallisades : EngineerCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<TitaniumPower>("Titanium", 1m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<TitaniumPower>()];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    //public override bool GainsBlock => true;

    public Pallisades()
        : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.None)
    {
        CustomResources<Scrap>.SetXCost(this);

        var cost = CustomResources<Scrap>.Cost(this);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var scrapCost = CustomResources<Scrap>.Cost(this);
        if (scrapCost == null)
        {
            MainFile.Logger.Warn($"[Pallisades]: Something went wrong, could not find the CustomResource<Scrap> object that is supposed to be tied to this card.");
            return;
        }
        int xValue = scrapCost.ResolveXValue();
        decimal blockGained = xValue * DynamicVars.Block.BaseValue;
        await PowerCmd.Apply<TitaniumPower>(choiceContext, base.Owner.Creature, blockGained, base.Owner.Creature, cardPlay.Card);
        //decimal blockNextTurn = decimal.Ceiling(blockGained / 2);
        //await CreatureCmd.GainBlock(base.Owner.Creature, blockGained, ValueProp.Move, cardPlay);
        //await PowerCmd.Apply<BlockNextTurnPower>(choiceContext, base.Owner.Creature, blockNextTurn, base.Owner.Creature, cardPlay.Card);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
        //DynamicVars.Block.UpgradeValueBy(3m);
    }
}