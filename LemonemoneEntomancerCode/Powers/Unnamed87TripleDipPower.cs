using BaseLib.Abstracts;
using BaseLib.Cards.Variables;
using BaseLib.Extensions;
using LemonemoneEntomancer.LemonemoneEntomancerCode.BundledHoverTips;
using LemonemoneEntomancer.LemonemoneEntomancerCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace LemonemoneEntomancer.LemonemoneEntomancerCode.Powers;

public class Unnamed87TripleDipPower() : LemonemoneEntomancerPower, IHasSecondAmount
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DisplayVar<Unnamed87TripleDipPower>("Display", power => $"{power.Amount * 2}")
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ..new BuzzedBundle().HoverTips,
        HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.Static(StaticHoverTip.Block)
    ];

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if (power == this) this.InvokeSecondAmountChanged();
        
        if (applier != Owner) return;
        if (power is not BuzzedPower) return;
        if (!power.Owner.IsEnemy) return;
        if (amount <= 0) return;

        await PowerCmd.Apply<WeakPower>(choiceContext,
            power.Owner, Amount,
            Owner, null);

        await CreatureCmd.GainBlock(Owner, Amount * 2, BlockProps.nonCardUnpowered, null, true);
    }

    public string GetSecondAmount()
    {
        return $"{Amount * 2}";
    }
}