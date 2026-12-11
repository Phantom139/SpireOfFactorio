using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using SpireOfFactorio.Libraries.ConstructLib.BaseLib;
using SpireOfFactorio.Libraries.ConstructLib.Commands;
using SpireOfFactorio.Libraries.ConstructLib.Construct;
using SpireOfFactorio.Libraries.ConstructLib.Hooks;

namespace SpireOfFactorio.SpireOfFactorioCode.Characters.Constructs;

public sealed class Wall_Upgraded : CustomConstructModel
{
    public override int MinInitialHp => 35;
    public override int MaxInitialHp => 35;

    public static int spawnHP = 35;
    public static BlockVar block = new BlockVar(10m, ValueProp.Move);

    public override ConstructActionPhase ActionPhase => ConstructActionPhase.AfterPlayerTurn;

    public override string CustomVisualPath => "res://SpireOfFactorio/scenes/creature_visuals/wall.tscn";

    public static HoverTip GetHoverTip()
    {
        LocString title = new("static_hover_tips", "SPIREOFFACTORIO-WALL_UPGRADED.title");
        LocString description = new("static_hover_tips", "SPIREOFFACTORIO-WALL_UPGRADED.description");
        description.Add("Block", block.IntValue);

        return new HoverTip(title, description);
    }

    public override async Task OnConstructed(PlayerChoiceContext choiceContext, Creature construct, Player owner, ConstructCreationArgs args)
    {
        var self = Creature;
        if (args.MaxHp is decimal maxHp)
        {
            await CreatureCmd.SetMaxAndCurrentHp(self, maxHp);
        }
    }

    public override async Task PerformAction(PlayerChoiceContext choiceContext, Creature construct)
    {
        // Check if any enemies left, if none, ignore.
        if (base.CombatState.HittableEnemies.Count == 0)
        {
            return;
        }
        List<Creature> tList = await ConstructCmd.SelectTarget(construct, ConstructTargetSelectionType.AllPlayers);
        if (tList == null)
        {
            return;
        }

        ConstructEffectContext context = new ConstructEffectContext(construct)
        {
            BaseBlock = block.BaseValue,
            Props = ValueProp.Move
        };
        await ConstructHooks.ModifyConstructBlockAdditive(context);
        await ConstructHooks.ModifyConstructBlockMultiplicative(context);
        await ConstructHooks.ModifyConstructPowerList(context);

        foreach (Creature item in tList)
        {
            // We use Unblockable here as a "flag" for the GainBlock hook
            await CreatureCmd.GainBlock(item, context.FinalBlock, ValueProp.Unblockable, null, true);
            // Check for constructs
            foreach (Creature petItem in item.Pets)
            {
                if (petItem.Monster is ConstructModel constructItem)
                {
                    if (!(constructItem is Wall || constructItem is Wall_Upgraded))
                    {
                        // We use Unblockable here as a "flag" for the GainBlock hook
                        await CreatureCmd.GainBlock(petItem, context.FinalBlock, ValueProp.Unblockable, null, true);
                    }
                }
            }
        }
        await ConstructHooks.OnConstructPerformedTask(choiceContext, construct, construct.PetOwner);
    }
}
