using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;

namespace LemonemoneEntomancer.LemonemoneEntomancerCode.Hooks;

public interface IAfterMonsterIntentChanged
{
    public void AfterMonsterIntentChanged(Creature creature, MoveState move);
}