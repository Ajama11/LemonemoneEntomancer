using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;

namespace LemonemoneEntomancer.LemonemoneEntomancerCode.Hooks;

public static class MyHooks
{
    public static Task OnBugsChanged(Player player, int delta, CardModel? card, List<Creature>? targets)
    {
        return HookUtils.DispatchWithContext<IOnBugsChanged>(player,
            (listener, context) => listener.OnBugsChanged(player, context, delta, card, targets));
    }
    
    public static Task OnBugsSpent(Player player, int amount, CardModel? card, List<Creature>? targets)
    {
        return HookUtils.DispatchWithContext<IOnBugsSpent>(player,
            (listener, context) => listener.OnBugsSpent(player, context, amount, card, targets));
    }
    
    public static Task OnBugAttackHit(Player player, Creature dealer, DamageResult result, ValueProp props,
        Creature target, CardModel? cardSource, int bugsSpent)
    {
        return HookUtils.DispatchWithContext<IOnBugAttackHit>(player,
            (listener, context) => listener.OnBugAttackHit(context, dealer, result, props, target, cardSource, bugsSpent));
    }

    public static Task AfterCardDiscardedAfterFlyCheck(Player player, CardModel card)
    {
        return HookUtils.DispatchWithContext<IAfterCardDiscardedAfterFlyCheck>(player,
            (listener, context) => listener.AfterCardDiscardedAfterFlyCheck(context, card));
    }

    public static int ModifyBugDamageAdditive(Creature? target, int startingAmount, Creature dealer)
    {
        return HookUtils.Aggregate<IModifyBugDamageAdditive, int>(dealer.CombatState!, startingAmount,
            (listener, current) =>
                current + listener.ModifyBugDamageAdditive(target, current, dealer));
    }
    
    public static Task AfterBuzzedLost(PlayerChoiceContext choiceContext, PowerModel buzzed, decimal amount)
    {
        return HookUtils.Dispatch<IAfterBuzzedLost>(buzzed.CombatState,
            choiceContext,
            listener => listener.AfterBuzzedLost(choiceContext, buzzed, amount));
    }

    public static void AfterMonsterIntentChanged(Creature creature, MoveState move)
    {
        if (creature.CombatState == null) return;
        
        foreach (var listener in creature.CombatState.IterateHookListeners().OfType<IAfterMonsterIntentChanged>())
        {
            listener.AfterMonsterIntentChanged(creature, move);
        }
    }
}