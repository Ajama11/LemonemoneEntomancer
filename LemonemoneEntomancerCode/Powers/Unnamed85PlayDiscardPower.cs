using LemonemoneEntomancer.LemonemoneEntomancerCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace LemonemoneEntomancer.LemonemoneEntomancerCode.Powers;

public class Unnamed85PlayDiscardPower()
    : LemonemoneEntomancerPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override async Task AfterCardDiscarded(PlayerChoiceContext choiceContext, CardModel card)
    {
        if (card.Owner.Creature != Owner || card.Keywords.Contains(CardKeyword.Unplayable))
            return;

        List<CardDiscardedEntry> entries = CombatManager.Instance.History.Entries
            .OfType<CardDiscardedEntry>()
            .Where(ShouldCount)
            .ToList();
        
        if (entries.Count > Amount) return;
        
        Flash();

        CardModel cardToPlay = entries[^1].Card;
        
        await CardCmd.AutoPlay(new BlockingPlayerChoiceContext(), cardToPlay, null);
    }
     
    private bool ShouldCount(CardDiscardedEntry e)
    {
        return e.HappenedThisTurn(CombatState) && 
               e.Actor == Owner &&
               !e.Card.Keywords.Contains(CardKeyword.Unplayable);
    }
}