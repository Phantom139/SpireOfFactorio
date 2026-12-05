using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpireOfFactorio.SpireOfFactorioCode.Characters;

namespace SpireOfFactorio.SpireOfFactorioCode.Powers;

public sealed class EfficientPoweringNetworkPower : SpireOfFactorioPower
{
    public override PowerType Type
    {
        get
        {
            return PowerType.Buff;
        }
    }

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side == Owner.Side)
        {
            int available_reduction = Amount;
            // 
            if (EngineerCombatState.PendingOverload[Owner.Player.PlayerCombatState] > 0)
            {
                // If we're pending more overload, deduct it from the available amount.
                EngineerCombatState.PendingOverload[Owner.Player.PlayerCombatState] -= available_reduction;
                if (EngineerCombatState.PendingOverload[Owner.Player.PlayerCombatState] < 0)
                {
                    available_reduction = -EngineerCombatState.PendingOverload[Owner.Player.PlayerCombatState];
                    EngineerCombatState.PendingOverload[Owner.Player.PlayerCombatState] = 0;
                }
            }
            // If there is still any overload left, strike it from the avaiable quota
            if (Owner.HasPower<OverloadPower>())
            {
                await PowerCmd.ModifyAmount(new ThrowingPlayerChoiceContext(), Owner.GetPower<OverloadPower>(), -available_reduction, null, null);
                Flash();
            }
        }
    }

}
