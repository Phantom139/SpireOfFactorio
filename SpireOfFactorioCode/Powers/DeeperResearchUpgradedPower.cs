using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Saves.Runs;
using SpireOfFactorio.SpireOfFactorioCode.Extensions;

namespace SpireOfFactorio.SpireOfFactorioCode.Powers;

public sealed class DeeperResearchUpgradedPower : SpireOfFactorioPower
{
    public override string CustomPackedIconPath
    {
        get
        {
            var path = $"deeper_research_power.png".PowerImagePath();
            return ResourceLoader.Exists(path) ? path : "power.png".PowerImagePath();
        }
    }

    public override string CustomBigIconPath
    {
        get
        {
            var path = $"deeper_research_power.png".BigPowerImagePath();
            return ResourceLoader.Exists(path) ? path : "power.png".BigPowerImagePath();
        }
    }

    public override PowerType Type
    {
        get
        {
            return PowerType.Buff;
        }
    }

    public override PowerStackType StackType => PowerStackType.Single;

    private bool _otherPlayerTriggered = false;

    [SavedProperty]
    public bool OtherPlayerTriggered
    {
        get
        {
            return _otherPlayerTriggered;
        }
        set
        {
            AssertMutable();
            _otherPlayerTriggered = value;
            InvokeDisplayAmountChanged();
        }
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!base.Owner.IsPlayer)
        {
            return;
        }
        if (cardPlay.Card.Pool is ColorlessCardPool)
        {
            // Remove generated "colorless" cards (e.g., Shiv, Sovereign Blade, Soul) [Internally these are "token" rarity cards]
            if (cardPlay.Card.Rarity != CardRarity.Token)
            {
                if (cardPlay.Card.Owner != base.Owner.Player)
                {
                    if (OtherPlayerTriggered)
                    {
                        return;
                    }
                    OtherPlayerTriggered = true;
                }
                List<CardModel> cards = CardFactory.GetDistinctForCombat(base.Owner.Player, ModelDb.CardPool<ColorlessCardPool>().GetUnlockedCards(base.Owner.Player.UnlockState, base.Owner.Player.RunState.CardMultiplayerConstraint), 1, base.Owner.Player.RunState.Rng.CombatCardGeneration).ToList();
                foreach (CardModel card in cards)
                {
                    CardCmd.Upgrade(card);
                }
                await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, base.Owner.Player);
                Flash();
            }
        }
    }

    public override Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Player)
        {
            OtherPlayerTriggered = false;
        }
        return Task.CompletedTask;
    }

}
