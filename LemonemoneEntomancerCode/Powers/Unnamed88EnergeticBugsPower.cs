using LemonemoneEntomancer.LemonemoneEntomancerCode.CombatHistoryEntries;
using LemonemoneEntomancer.LemonemoneEntomancerCode.Hooks;
using LemonemoneEntomancer.LemonemoneEntomancerCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace LemonemoneEntomancer.LemonemoneEntomancerCode.Powers;

public class Unnamed88EnergeticBugsPower()
    : LemonemoneEntomancerPower, IOnBugsSpent
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    private const string Threshold = "Threshold";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new (Threshold, 2)
    ];

    public async Task OnBugsSpent(Player player, PlayerChoiceContext choiceContext, int amount, CardModel? card, List<Creature>? targets)
    {
        if (player != Owner.Player) return;
        
        List<BugsSpentEntry> entries = CombatManager.Instance.History.Entries
            .OfType<BugsSpentEntry>()
            .Where(ShouldCount)
            .ToList();
        
        if (entries.Count > Amount) return;
        
        Flash();

        decimal energyToGain = entries[^1].Amount / DynamicVars[Threshold].BaseValue;
        if (energyToGain < 1) return;

        await PlayerCmd.GainEnergy(energyToGain, player);
    }
    
    private bool ShouldCount(BugsSpentEntry e)
    {
        return e.HappenedThisTurn(CombatState) && e.Actor == Owner;
    }
}