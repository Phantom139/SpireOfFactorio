using BaseLib.Patches.Features;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.ValueProps;
using SpireOfFactorio.Libraries.ConstructLib.BaseLib;
using SpireOfFactorio.Libraries.ConstructLib.Commands;
using SpireOfFactorio.Libraries.ConstructLib.Construct;
using SpireOfFactorio.Libraries.ConstructLib.Hooks;
using SpireOfFactorio.SpireOfFactorioCode.Cards.Engineer;

namespace SpireOfFactorio.SpireOfFactorioCode.Characters.Constructs;

public sealed class QualityGunTurret : CustomConstructModel
{
    public override int MinInitialHp => 27;
    public override int MaxInitialHp => 27;

    public const int BaseHp = 27;
    public const int HpPerUpgrade = 5;

    public const int BaseDamage = 7;
    public const int DamagePerUpgrade = 3;

    // Stored separately for each construct instance.
    private int UpgradeLevel { get; set; } = 0;

    private int Damage =>
        BaseDamage + (UpgradeLevel * DamagePerUpgrade);

    public override ConstructActionPhase ActionPhase =>
        ConstructActionPhase.AfterPlayerTurn;

    public override string CustomVisualPath =>
        "res://SpireOfFactorio/scenes/creature_visuals/gun_turret.tscn";

    public static HoverTip GetHoverTip()
    {
        LocString title = new(
            "static_hover_tips",
            "SPIREOFFACTORIO-QUALITY_GUN_TURRET.title");

        LocString description = new(
            "static_hover_tips",
            "SPIREOFFACTORIO-QUALITY_GUN_TURRET.description");

        description.Add("Damage", BaseDamage);

        return new HoverTip(title, description);
    }

    public override async Task OnConstructed(
        PlayerChoiceContext choiceContext,
        Creature construct,
        Player owner,
        ConstructCreationArgs args)
    {
        if (args.Source is not DefensivePerimeter sourceCard)
        {
            MainFile.Logger.Warn(
                "[QualityGunTurret] OnConstructed: Source Defensive Perimeter card was not passed.");

            await CreatureCmd.Kill(construct);
            return;
        }

        // Capture the card's upgrade level.
        UpgradeLevel = sourceCard.CurrentUpgradeLevel;

        // Calculate the construct's upgraded health.
        int maxHp = BaseHp + (UpgradeLevel * HpPerUpgrade);

        await CreatureCmd.SetMaxAndCurrentHp(construct, maxHp);

        MainFile.Logger.Info(
            $"[QualityGunTurret] Constructed with upgrade level {UpgradeLevel}, " +
            $"HP: {maxHp}, Damage: {Damage}");
    }

    public override async Task PerformAction(
        PlayerChoiceContext choiceContext,
        Creature construct)
    {
        if (base.CombatState.HittableEnemies.Count == 0)
            return;

        List<Creature> tList = await ConstructCmd.SelectTarget(construct, ConstructTargetSelectionType.AllEnemies);

        if (tList == null)
        {
            return;
        }

        ConstructEffectContext context = new ConstructEffectContext(construct)
        {
            BaseDamage = Damage,
            Props = ValueProp.Move
        };

        await ConstructHooks.ModifyConstructDamageAdditive(context);
        await ConstructHooks.ModifyConstructDamageMultiplicative(context);
        await ConstructHooks.ModifyConstructPowerList(context);

        await DamageCmd.Attack(context.FinalDamage)
            .FromMonster(construct.Monster)
            .TargetingFiltered(tList)
            .WithHitFx("vfx/vfx_attack_blunt")
            .Execute(choiceContext);

        await ConstructHooks.OnConstructPerformedTask(
            choiceContext,
            construct,
            construct.PetOwner);
    }
}
