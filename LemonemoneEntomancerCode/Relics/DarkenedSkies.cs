using BaseLib.Extensions;
using LemonemoneEntomancer.LemonemoneEntomancerCode.DynamicVars;
using LemonemoneEntomancer.LemonemoneEntomancerCode.Powers;
using LemonemoneEntomancer.LemonemoneEntomancerCode.Relics;
using LemonemoneEntomancer.LemonemoneEntomancerCode.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Rooms;

namespace LemonemoneEntomancer.LemonemoneEntomancerCode.Relics;

public class DarkenedSkies() : LemonemoneEntomancerRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Starter;

    private const string Combat = "Combat";
    private const string Turn = "Turn";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BugsVar(Combat, 3),
        new PowerVar<BugStrengthPower>(1),
        new BugsVar(Turn, 1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(MyEnums.Bugs),
        HoverTipFactory.FromPower<BugStrengthPower>()
    ];

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room is not CombatRoom) return;

        await MyActions.GainBugs(Owner, DynamicVars[Combat].IntValue + DynamicVars[Turn].IntValue, false);

        await PowerCmd.Apply<BugStrengthPower>(new ThrowingPlayerChoiceContext(),
            Owner.Creature, DynamicVars.Power<BugStrengthPower>().BaseValue,
            Owner.Creature, null);
    }

    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner || player.PlayerCombatState!.TurnNumber == 1) return;
        
        await MyActions.GainBugs(Owner, DynamicVars[Turn].IntValue);
    }
}