using UnityEngine;
using UnityEngine.AI;

public class PatrolState : EnemyState
{
    private Vector3 targetPosition;
    public PatrolState(AdvancedEnemy _advancedEnemy, StateMachine _stateMachine) : base(_advancedEnemy, _stateMachine)
    {
    }

    public override void EnterState()
    {
        base.EnterState();

        GetRandomPosition();
        advancedEnemy.agent.SetDestination(targetPosition);
    }

    public override void ExitState()
    {
        base.ExitState();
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
            Debug.Log("Jugador snifsnif");
            stateMachine.ChangeState(advancedEnemy.chaseState);
            return;
        }

        if (!advancedEnemy.agent.pathPending &&
            advancedEnemy.agent.remainingDistance <= advancedEnemy.agent.stoppingDistance + 0.1f)
        {
            GetRandomPosition();
            advancedEnemy.agent.SetDestination(targetPosition);
        }
    }


    public void GetRandomPosition()
    {
        Vector3 position = advancedEnemy.transform.position +
            Random.insideUnitSphere * advancedEnemy.randomMovementRange;

        position.y = advancedEnemy.transform.position.y;

        if (NavMesh.SamplePosition(position, out NavMeshHit hit,
            advancedEnemy.randomMovementRange, NavMesh.AllAreas))
        {
            targetPosition = hit.position;
        }
        else
        {
            targetPosition = advancedEnemy.transform.position;
        }
    }
}

