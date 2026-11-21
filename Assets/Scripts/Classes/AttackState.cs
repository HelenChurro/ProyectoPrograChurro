using UnityEngine;

public class AttackState : EnemyState
{
    private float attackTimer;
    public float damage = 5f;
    public float attackCooldown = 1.5f;

    public AttackState(AdvancedEnemy _advancedEnemy, StateMachine _stateMachine) : base(_advancedEnemy, _stateMachine)
    {
    }

    public override void EnterState()
    {
        base.EnterState();

        Debug.Log("El enemigo pumupm");

        advancedEnemy.agent.ResetPath();

        attackTimer = 0f;
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();

        float distance = Vector3.Distance(
            advancedEnemy.transform.position,
            advancedEnemy.player.transform.position
        );

        if (distance > advancedEnemy.attackRadius)
        {
            stateMachine.ChangeState(advancedEnemy.chaseState);
            return;
        }

        Vector3 direction = advancedEnemy.player.transform.position - advancedEnemy.transform.position;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            advancedEnemy.transform.rotation = Quaternion.LookRotation(direction);
        }

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0)
        {
            advancedEnemy.player.TakeDamage(Mathf.RoundToInt(damage));
            attackTimer = attackCooldown;
        }
    }

    public override void ExitState()
    {
        base.ExitState();
    }
}
