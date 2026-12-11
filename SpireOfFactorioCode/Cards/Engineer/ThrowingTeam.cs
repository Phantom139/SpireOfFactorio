using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using SpireOfFactorio.SpireOfFactorioCode.Util;

namespace SpireOfFactorio.SpireOfFactorioCode.Cards.Engineer;

public sealed class ThrowingTeam : EngineerCard
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    public ThrowingTeam() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        CustomResources<Scrap>.SetCanonicalCost(this, 2);
    }

    private List<CardModel> CreateCardsForThrowingTeam(Player p)
    {
        if (p == null || p.Creature == null)
        {
            return [];
        }
        List<CardModel> outputCards = new List<CardModel>();

        outputCards.Add(p.Creature.CombatState.CreateCard(ModelDb.Card<GrenadeToss>(), p));
        outputCards.Add(p.Creature.CombatState.CreateCard(ModelDb.Card<FlashbangGrenade>(), p));
        outputCards.Add(p.Creature.CombatState.CreateCard(ModelDb.Card<SlowGrenade>(), p));
        outputCards.Add(p.Creature.CombatState.CreateCard(ModelDb.Card<ArcCharge>(), p));

        return outputCards;
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
        foreach (Player p in CombatState.Players)
        {
            List<CardModel> options = CreateCardsForThrowingTeam(p);
            foreach (CardModel card in options)
            {
                card.SetToFreeThisTurn();
                var ScrapCost = CustomResources<Scrap>.Cost(card);
                if (ScrapCost != null)
                {
                    ScrapCost.SetThisTurnOrUntilPlayed(0);
                }

                if (IsUpgraded)
                {
                    CardCmd.Upgrade(card);
                }

                if (!(p.Character is Characters.Engineer))
                {
                    card.AddKeyword(CardKeyword.Exhaust);
                    card.AddKeyword(CardKeyword.Ethereal);
                }
            }

            CardPile playerHand = PileType.Hand.GetPile(p);
            CardModel toGive = options.TakeRandom(1, p.PlayerRng.Rewards).First();
            await CardPileCmd.Add(toGive, playerHand, CardPilePosition.Top);
        }
    }

    protected override void OnUpgrade()
    {

    }

}