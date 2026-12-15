using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;

namespace SpireOfFactorio.SpireOfFactorioCode.Powers;

public sealed class LandminesPower : SpireOfFactorioPower
{
    public override PowerType Type
    {
        get
        {
            return PowerType.Buff;
        }
    }

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (dealer == null)
        {
            return;
        }
        if (target == Owner && dealer != Owner)
        {
            if (result.BlockedDamage > 0 || result.UnblockedDamage > 0 || result.TotalDamage > 0)
            {
                Flash();
                NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NFireSmokePuffVfx.Create(dealer));
                await CreatureCmd.Damage(choiceContext, dealer, base.Amount, ValueProp.Unpowered | ValueProp.SkipHurtAnim, base.Owner, null, null);
                //await PowerCmd.Remove(this);
                if (Amount <= 1)
                {
                    await PowerCmd.Remove(this);
                }
                else
                {
                    decimal offset = -decimal.Floor(Amount * 0.5m);
                    await PowerCmd.ModifyAmount(choiceContext, this, offset, Owner, null);
                }
            }
        }
    }


}
