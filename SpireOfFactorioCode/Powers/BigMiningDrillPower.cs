using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using SpireOfFactorio.SpireOfFactorioCode.Util;

namespace SpireOfFactorio.SpireOfFactorioCode.Powers;

public sealed class BigMiningDrillPower : SpireOfFactorioPower
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Scrap", 1m), new EnergyVar(1)];

    public override PowerType Type
    {
        get
        {
            return PowerType.Buff;
        }
    }

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != base.Owner.Player)
        {
            return;
        }
        CardModel extra = await CardPileCmd.Draw(choiceContext, player);
        if (extra != null)
        {
            // Scan the energy and scrap cost on the extra card
            Decimal nEnergyCost;
            Decimal nScrapCost;
            bool same_or_x = false;

            CardEnergyCost energyCost = extra.EnergyCost;
            var scrapCost = CustomResources<Scrap>.Cost(extra);
            if (energyCost == null)
            {
                MainFile.Logger.Warn($"[BigMiningDrillPower] Drawn card {extra.Id.ToString()} does not appear to have an attached EnergyCost object.");
                return;
            }
            if (scrapCost == null)
            {
                nScrapCost = 0;
            }
            else
            {
                if (scrapCost.CostsX)
                {
                    same_or_x = true;
                }
                nScrapCost = scrapCost.GetWithModifiers(CostModifiers.All);
            }
            // Ignore if X
            if (energyCost.CostsX)
            {
                same_or_x = true;
            }
            nEnergyCost = energyCost.GetWithModifiers(CostModifiers.All);
            // If both are equal, we skip
            if (nEnergyCost == nScrapCost)
            {
                same_or_x = true;
            }
            Flash();
            if (same_or_x)
            {
                var scrap = CustomResources<Scrap>.Get(
                    Owner.Player.PlayerCombatState!);
                scrap.ModifyAmount(1);
                await PlayerCmd.GainEnergy(1, Owner.Player);
            }
            else
            {
                if (nEnergyCost > nScrapCost)
                {
                    // Energy > Scrap, Gain Scrap
                    var scrap = CustomResources<Scrap>.Get(
                        Owner.Player.PlayerCombatState!);
                    scrap.ModifyAmount(1);
                }
                else
                {
                    // Scrap > Energy, Gain Energy
                    await PlayerCmd.GainEnergy(1, Owner.Player);
                }
            }

        }

    }

}
