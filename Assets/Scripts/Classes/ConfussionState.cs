using UnityEngine;

public class ConfussionState : EnemyState
{
    private float timer;

    public ConfussionState(AdvancedEnemy _advancedEnemy, StateMachine _stateMachine)
        : base(_advancedEnemy, _stateMachine) { }

    public override void EnterState()
    {
        base.EnterState();
        advancedEnemy.questionMark.SetActive(true);

        Debug.Log("Jugadorr???");
        timer = 3f;

        advancedEnemy.agent.ResetPath();
    }
    public override void ExitState()
    {
        base.ExitState();
        advancedEnemy.questionMark.SetActive(false);
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();

        float distance = Vector3.Distance(
            advancedEnemy.transform.position,
            advancedEnemy.player.transform.position
        );

        if (distance <= advancedEnemy.detectionRadius)
        {
            stateMachine.ChangeState(advancedEnemy.chaseState);
            return;
        }

        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            stateMachine.ChangeState(advancedEnemy.patrolState);
        }
    }

}
