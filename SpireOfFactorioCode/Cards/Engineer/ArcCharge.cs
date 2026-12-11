using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using SpireOfFactorio.SpireOfFactorioCode.Powers;
using SpireOfFactorio.SpireOfFactorioCode.Util;

namespace SpireOfFactorio.SpireOfFactorioCode.Cards.Engineer;

public sealed class ArcCharge : EngineerCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10m, ValueProp.Move), new PowerVar<ShockPower>("Shock", 20m), new DynamicVar("PercentTransfer", 33m)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<ShockPower>()];

    public ArcCharge()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        CustomResources<Scrap>.SetCanonicalCost(this, 1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_lightning")
            .Execute(choiceContext);
        await PowerCmd.Apply<ShockPower>(choiceContext, cardPlay.Target, DynamicVars["Shock"].BaseValue, base.Owner.Creature, cardPlay.Card);
        foreach (Creature hittableEnemy in base.CombatState.HittableEnemies)
        {
            if (hittableEnemy != cardPlay.Target)
            {
                decimal damage = decimal.Ceiling(DynamicVars.Damage.BaseValue * (DynamicVars["PercentTransfer"].BaseValue / 100));
                decimal shock = decimal.Ceiling(DynamicVars.Damage.BaseValue * (DynamicVars["Shock"].BaseValue / 100));
                await DamageCmd.Attack(damage).FromCard(this, cardPlay).Targeting(hittableEnemy)
                    .WithHitFx("vfx/vfx_attack_lightning")
                    .Execute(choiceContext);
                await PowerCmd.Apply<ShockPower>(choiceContext, hittableEnemy, shock, base.Owner.Creature, cardPlay.Card);
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars["Shock"].UpgradeValueBy(5m);
        DynamicVars["PercentTransfer"].UpgradeValueBy(17m);
    }
}
