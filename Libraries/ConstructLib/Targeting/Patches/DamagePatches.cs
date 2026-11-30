using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using SpireOfFactorio.Libraries.ConstructLib.Construct;
using SpireOfFactorio.SpireOfFactorioCode;
using System.Reflection;
using System.Reflection.Emit;

namespace SpireOfFactorio.Libraries.ConstructLib.Targeting.Patches;

[HarmonyPatch]
public static class CreatureCmdDamagePatch
{
    private static Creature GetBlockTarget(Creature originalTarget)
    {
        if (originalTarget.Monster is ConstructModel)
        {
            return originalTarget;
        }

        return originalTarget.PetOwner?.Creature ?? originalTarget;
    }

    private static MethodBase TargetMethod()
    {
        MethodInfo? method = AccessTools.GetDeclaredMethods(typeof(CreatureCmd))
            .SingleOrDefault(m =>
                m.Name == "GetDamageResults" &&
                m.GetParameters().Length == 8
            );

        return method ?? throw new Exception(
            "[CreatureCmdDamagePatch] Could not find GetDamageResults."
        );
    }

    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Transpiler(
        IEnumerable<CodeInstruction> instructions)
    {
        var codes = new List<CodeInstruction>(instructions);

        MethodInfo getBlockTarget = AccessTools.Method(
            typeof(CreatureCmdDamagePatch),
            nameof(GetBlockTarget)
        );

        MethodInfo petOwnerGetter = AccessTools.PropertyGetter(
            typeof(Creature),
            nameof(Creature.PetOwner)
        );

        if (getBlockTarget == null || petOwnerGetter == null)
        {
            MainFile.Logger.Error(
                "[CreatureCmdDamagePatch] Could not find required methods."
            );

            return codes;
        }

        MethodInfo? petOwnerCreatureGetter = AccessTools.PropertyGetter(
            petOwnerGetter.ReturnType,
            "Creature"
        );

        if (petOwnerCreatureGetter == null)
        {
            MainFile.Logger.Error(
                "[CreatureCmdDamagePatch] Could not find PetOwner.Creature getter."
            );

            return codes;
        }

        int matches = 0;

        for (int i = 0; i < codes.Count; i++)
        {
            if (!codes[i].Calls(petOwnerGetter))
                continue;

            // Locate PetOwner.Creature.
            int creatureGetterIndex = -1;

            for (int j = i + 1; j < Math.Min(i + 20, codes.Count); j++)
            {
                if (codes[j].Calls(petOwnerCreatureGetter))
                {
                    creatureGetterIndex = j;
                    break;
                }
            }

            if (creatureGetterIndex == -1)
                continue;

            // Locate the local-variable store following the expression.
            int storeIndex = -1;

            for (int j = creatureGetterIndex + 1;
                 j < Math.Min(creatureGetterIndex + 10, codes.Count);
                 j++)
            {
                if (codes[j].IsStloc())
                {
                    storeIndex = j;
                    break;
                }
            }

            if (storeIndex == -1)
                continue;

            MainFile.Logger.Info(
                $"[CreatureCmdDamagePatch] Found Block target expression at IL[{i}]."
            );

            /*
             * Original:
             *
             *   target.PetOwner?.Creature ?? target
             *
             * Replacement:
             *
             *   GetBlockTarget(target)
             *
             * The target Creature is already on the evaluation stack
             * before the PetOwner getter.
             */

            CodeInstruction replacement = new CodeInstruction(
                OpCodes.Call,
                getBlockTarget
            );

            // Preserve labels and exception markers from the replaced instructions.
            for (int j = i; j < storeIndex; j++)
            {
                replacement.labels.AddRange(codes[j].labels);
                replacement.blocks.AddRange(codes[j].blocks);
            }

            // Remove the original expression, keeping the local store.
            codes.RemoveRange(i, storeIndex - i);

            codes.Insert(i, replacement);

            matches++;
            break;
        }

        if (matches != 1)
        {
            MainFile.Logger.Error(
                $"[CreatureCmdDamagePatch] Expected exactly one target expression, found {matches}. " +
                "Leaving original damage behavior unchanged."
            );

            return codes;
        }

        MainFile.Logger.Info(
            "[CreatureCmdDamagePatch] Successfully patched GetDamageResults."
        );

        return codes;
    }

}