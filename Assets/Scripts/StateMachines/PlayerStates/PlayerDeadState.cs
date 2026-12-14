using UnityEngine;

public class PlayerDeadState : PlayerBaseState
{
    public PlayerDeadState(PlayerStateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void Enter()
    {
        playerControl.SetMoveSpeed(0f);
        playerControl.immuneToDamage = true;
        playerControl.attackEnabled = false;
        playerControl.ScheduleGameOver();
        playerControl.PlayAnimation("DieA");
    }

    public override void Tick(float deltaTime)
    {
    }

    public override void Exit()
    {
    }
}
