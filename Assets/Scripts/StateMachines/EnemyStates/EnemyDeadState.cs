using UnityEngine;

public class EnemyDeadState : EnemyBaseState
{
    public EnemyDeadState(EnemyStateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void Enter()
    {
        enemyControl.enemyAnimator.CrossFade("dead_02", 0.1f);
        enemyControl.agent.isStopped = true;
        enemyControl.GetComponent<QuestEnemyContext>()?.ReportDeath();
        enemyControl.dropper?.DropLoot();
    }

    public override void Tick(float deltaTime)
    {

    }

    public override void Exit()
    {

    }
}
