using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.Entities.Players;

namespace CompetitiveSpire.Duel;

public class DuelDummyMonster : MonsterModel
{
    // Set from outside before combat starts
    public int DuelHp { get; set; }
    public int PendingAttack { get; set; } = 0;

    // The player this dummy is targeting
    public Player? TargetPlayer { get; set; }

    public override int MinInitialHp => DuelHp;
    public override int MaxInitialHp => DuelHp;
    public override bool IsHealthBarVisible => false;

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        List<MonsterState> list = new List<MonsterState>();

        MoveState attackMove = new MoveState(
            "DUMMY_ATTACK",
            PerformDummyAttack,
            new SingleAttackIntent(() => PendingAttack)
        );
        attackMove.FollowUpState = attackMove;
        list.Add(attackMove);

        return new MonsterMoveStateMachine(list, attackMove);
    }

    private async Task PerformDummyAttack(IReadOnlyList<Creature> targets)
    {
        if (PendingAttack > 0 && TargetPlayer != null)
        {
            await DamageCmd.Attack(PendingAttack)
            .FromMonster(this)
            .Execute(null);
        }
        // Reset after attacking
        PendingAttack = 0;
    }

    public DuelDummyMonster() { }
    
    public DuelDummyMonster(int hp)
    {
        DuelHp = hp;
    }
}