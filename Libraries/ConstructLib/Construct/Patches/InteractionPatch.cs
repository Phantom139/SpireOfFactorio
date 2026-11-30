using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using SpireOfFactorio.Libraries.ConstructLib.Commands;
using SpireOfFactorio.Libraries.ConstructLib.Layout;

namespace SpireOfFactorio.Libraries.ConstructLib.Construct.Patches;

[HarmonyPatch(typeof(NCombatRoom), nameof(NCombatRoom.AddCreature))]
public static class ConstructAddPatch
{
    [HarmonyPrefix]
    private static bool Prefix(NCombatRoom __instance, out IReadOnlyList<ConstructNodePosition> __state)
    {
        __state = ConstructLayoutManager.GetCurrentConstructPositions(__instance);
        return true;
    }

    [HarmonyPostfix]
    private static void Postfix(NCombatRoom __instance, Creature creature, IReadOnlyList<ConstructNodePosition> __state)
    {
        ConstructAnimCmd.InstantMove(__state);
        if (creature.PetOwner == null || creature.Monster is not ConstructModel)
        {
            return;
        }
        __instance.GetCreatureNode(creature)!.Position = __instance.GetCreatureNode(creature.PetOwner.Creature)!.Position;
    }
}

[HarmonyPatch(typeof(NCreature), nameof(NCreature.SetIsInteractableInternal))]
public static class ConstructInteractablePatch
{
    [HarmonyPrefix]
    private static void Prefix(NCreature __instance, ref bool on)
    {
        Creature construct = __instance.Entity;

        // Retain the original construct eligibility checks.
        if (!construct.IsAlive ||
            construct.Monster is not ConstructModel ||
            construct.PetOwner == null ||
            construct.CombatState is not ICombatState combatState)
        {
            return;
        }

        Player? localPlayer = LocalContext.GetMe(combatState);

        if (localPlayer == null)
            return;

        // Allow interaction if the local player and construct
        // belong to the same combat side.
        foreach (CombatSide side in Enum.GetValues<CombatSide>())
        {
            IReadOnlyList<Creature> creatures =
                combatState.GetCreaturesOnSide(side);

            if (creatures.Contains(localPlayer.Creature) &&
                creatures.Contains(construct))
            {
                on = true;
                return;
            }
        }
    }
}

/**
[HarmonyPatch(typeof(PlayerCmd), nameof(PlayerCmd.AddPet))]
public static class AddPetPatch
{
    [HarmonyPostfix]
    private static void Postfix(Task __instance, Creature pet, Player player)
    {

    }
}
**/