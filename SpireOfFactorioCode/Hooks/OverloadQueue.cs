using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpireOfFactorio.SpireOfFactorioCode.Characters;
using SpireOfFactorio.SpireOfFactorioCode.Powers;

namespace SpireOfFactorio.SpireOfFactorioCode.Hooks;

public sealed class OverloadQueue : CustomSingletonModel
{
    public OverloadQueue()
        : base(HookType.Combat)
    {
    }

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side != CombatSide.Player)
            return;

        foreach (Creature creature in combatState.GetCreaturesOnSide(CombatSide.Player))
        {
            if (!creature.IsPlayer)
                continue;

            PlayerCombatState? playerCombatState =
                creature.Player.PlayerCombatState;

            if (playerCombatState == null)
                continue;

            int pending =
                EngineerCombatState.PendingOverload[playerCombatState];

            if (pending <= 0)
                continue;

            await PowerCmd.Apply<OverloadPower>(
                choiceContext,
                creature,
                pending,
                null,
                null);

            EngineerCombatState.PendingOverload[playerCombatState] = 0;
        }
    }
}
