using UnityEngine;

public class ChaseState : EnemyState
{
    public ChaseState(AdvancedEnemy _advancedEnemy, StateMachine _stateMachine)
        : base(_advancedEnemy, _stateMachine)
    {
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();

        float distance = Vector3.Distance(
        advancedEnemy.transform.position,
        advancedEnemy.player.transform.position
    );

        if (distance <= advancedEnemy.attackRadius)
        {
            stateMachine.ChangeState(advancedEnemy.attackState);
        }
        else if (distance > advancedEnemy.detectionRadius)
        {
            stateMachine.ChangeState(advancedEnemy.confussionState);
        }
        else
        {
            advancedEnemy.agent.SetDestination(advancedEnemy.player.transform.position);
        }
    }
}
