using UnityEngine;
using UnityEngine.AI;

public class AdvancedEnemy : MonoBehaviour, IDanable
{
    [field: SerializeField] public int Health { get; set; }
    [field: SerializeField] public LayerMask HitBy { get; set; }

    public StateMachine stateMachine;
    public PatrolState patrolState;
    public ChaseState chaseState;
    public ConfussionState confussionState;
    public AttackState attackState;

    public GameObject questionMark;

    public NavMeshAgent agent;

    [Header("Patrol Variables")]
    public float randomMovementRange = 5f;

    [Header("Chase Variables")]
    public float detectionRadius;
    public LayerMask playerMask;
    public PlayerController player;

    [Header("Confussion Varibales")]
    

    [Header("Attack Variables")]
    public float attackRadius;

    private void Awake()
    {
        stateMachine = new StateMachine();

        patrolState = new PatrolState(this, stateMachine);
        chaseState = new ChaseState(this, stateMachine);
        attackState = new AttackState(this, stateMachine);
        confussionState = new ConfussionState(this, stateMachine);

        player = FindAnyObjectByType<PlayerController>();

        stateMachine.Initialize(patrolState);
    }
    private void Update()
    {
        stateMachine.currentState.FrameUpdate();
    }
    private bool isDead = false;

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        Health = Mathf.Max(0, Health - damage);
        Debug.Log("Vida del enemigo: " + Health);

        if (Health <= 0)
        {
            isDead = true;
            Debug.Log("Enemigo derrotado");
            Destroy(gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, randomMovementRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}
