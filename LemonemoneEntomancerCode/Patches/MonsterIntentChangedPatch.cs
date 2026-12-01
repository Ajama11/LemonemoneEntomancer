using HarmonyLib;
using LemonemoneEntomancer.LemonemoneEntomancerCode.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;

namespace LemonemoneEntomancer.LemonemoneEntomancerCode.Patches;

[HarmonyPatch(typeof(MonsterModel))]
public static class MonsterIntentChangedPatch
{
    [HarmonyPatch(nameof(MonsterModel.SetMoveImmediate))]
    [HarmonyPostfix]
    public static void SetMoveImmediatePostfix(MonsterModel __instance)
    {
        MyHooks.AfterMonsterIntentChanged(__instance.Creature, __instance.NextMove);
    }
    
    [HarmonyPatch(nameof(MonsterModel.RollMove))]
    [HarmonyPostfix]
    public static void RollMovePostfix(MonsterModel __instance)
    {
        MyHooks.AfterMonsterIntentChanged(__instance.Creature, __instance.NextMove);
    }
}