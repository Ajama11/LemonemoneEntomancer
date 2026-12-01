using BaseLib.Cards.Variables;
using BaseLib.Extensions;
using LemonemoneEntomancer.LemonemoneEntomancerCode.Cards.Status;
using LemonemoneEntomancer.LemonemoneEntomancerCode.CombatHistoryEntries;
using LemonemoneEntomancer.LemonemoneEntomancerCode.Extensions;
using LemonemoneEntomancer.LemonemoneEntomancerCode.Hooks;
using LemonemoneEntomancer.LemonemoneEntomancerCode.Powers;
using LemonemoneEntomancer.LemonemoneEntomancerCode.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;

namespace LemonemoneEntomancer.LemonemoneEntomancerCode.Powers;

public class BuzzedPower() : LemonemoneEntomancerPower, IAfterMonsterIntentChanged
{
    public override PowerType Type =>
        PowerType.Debuff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    private const string ShouldDisplay = "ShouldDisplay";
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DisplayVar<BuzzedPower>("Display", power => $"{power.GetInternalData<Data>().AmountToLose}"),
        new BoolVar(ShouldDisplay, false)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<Swarm>()
    ];

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        CalculateMonsterHits();
        return Task.CompletedTask;
    }

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if (power != this) return;
        
        if (amount < 0)
        {
            CombatManager.Instance.History.Add(CombatState,
                new BuzzedLostEntry(amount, Owner, CombatState.RoundNumber,
                    Owner.Side, CombatManager.Instance.History, CombatState.Players));

            await MyHooks.AfterBuzzedLost(choiceContext, this, amount);
        }
        
        if (applier?.Player == null) return;

        var data = GetInternalData<Data>();
        
        if (!data.Appliers.Contains(applier.Player))
            data.Appliers.Add(applier.Player);
    }

    public override Task BeforeAttack(AttackCommand command)
    {
        if (command.Attacker != Owner || !command.DamageProps.IsPoweredAttack())
            return Task.CompletedTask;
        
        Data data = GetInternalData<Data>();
        
        if (data.CommandToModify != null ||
            command.ModelSource != null &&
            command.ModelSource is not CardModel ||
            !command.DamageProps.IsPoweredAttack())
        {
            return Task.CompletedTask;
        }
        
        data.CommandToModify = command;
        
        return Task.CompletedTask;
    }
    
    public override decimal ModifyDamageAdditive(Creature? target, decimal amount,
        ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (Owner != dealer || !props.IsPoweredAttack()) return 0;
        
        Data data = GetInternalData<Data>();

        int numberOfHits = Math.Max(1, data.NumberOfHitsFromMonster);

        data.AmountToLose = Math.Max(0, amount * numberOfHits);
        DynamicVars[ShouldDisplay].BoolVal = data.AmountToLose > 0;
        
        return data.CommandToModify != null &&
               cardSource != null &&
               cardSource != data.CommandToModify.ModelSource ||
               data.CommandToModify != null &&
               data.CommandToModify.Attacker != dealer
            ? 0 : -Amount;
    }

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        Data data = GetInternalData<Data>();
        
        if (data.CommandToModify != command) return;

        await PowerCmd.ModifyAmount(choiceContext, this,
            -data.AmountToLose, null, null);

        if (data.AmountToLose > 0)
        {
            foreach (var player in data.Appliers)
            {
                await MyActions.CreateSwarm(1, player, CombatState);
            }
        }

        data.CommandToModify = null;
        data.AmountToLose = 0;
        DynamicVars[ShouldDisplay].BoolVal = false;
    }
    
    public void AfterMonsterIntentChanged(Creature creature, MoveState move)
    {
        if (creature != Owner) return;

        CalculateMonsterHits();
    }

    public void CalculateMonsterHits()
    {
        if (Owner.Monster == null) return;
        
        DynamicVars[ShouldDisplay].BoolVal = Owner.Monster.IntendsToAttack;

        var attackIntents = Owner.Monster.NextMove.Intents.OfType<AttackIntent>();

        int highestAmountOfHits = 0;
        foreach (var attackIntent in attackIntents)
        {
            if (highestAmountOfHits < attackIntent.Repeats)
                highestAmountOfHits = attackIntent.Repeats;
        }

        GetInternalData<Data>().NumberOfHitsFromMonster = highestAmountOfHits;
    }

    protected override object InitInternalData() => new Data();
    public class Data
    {
        public AttackCommand? CommandToModify;
        public decimal AmountToLose;
        public int NumberOfHitsFromMonster;
        public readonly List<Player> Appliers = [];
    }
}