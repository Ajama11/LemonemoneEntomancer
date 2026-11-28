using LemonemoneEntomancer.LemonemoneEntomancerCode.Powers;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace LemonemoneEntomancer.LemonemoneEntomancerCode.Powers;

public class Unnamed86WarcryPower() : LemonemoneEntomancerPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override decimal ModifyHandDraw(Player player, decimal count)
    {
        return player == Owner.Player ? count + Amount : count;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player) return;

        CardSelectorPrefs prefs = new (SelectionScreenPrompt, Amount);

        List<CardModel> cards = (await CardSelectCmd.FromHand(choiceContext, player, prefs, null, this))
            .ToList();

        await CardPileCmd.Add(cards, PileType.Draw, CardPilePosition.Random);
    }
}