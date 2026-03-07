using UnityEngine;

/// <summary>
/// Base para IA de inimigos
/// </summary>
public class EnemyAI : MonoBehaviour
{
    [SerializeField] protected float detectionRange = 10f;
    [SerializeField] protected float attackRange = 1.5f;
    [SerializeField] protected float moveSpeed = 3f;
    [SerializeField] protected float patrolWaitTime = 2f;

    protected Rigidbody2D rigidbody;
    protected Animator animator;
    protected Health health;
    protected Transform player;

    protected Vector2 lastDirection = Vector2.down;
    protected float attackTimer = 0f;

    public enum AIState { Idle, Patrol, Chase, Attack, Dead }
    protected AIState currentState = AIState.Idle;

    protected virtual void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        health = GetComponent<Health>();

        player = GameObject.FindGameObjectWithTag(Constants.PLAYER_TAG)?.transform;
    }

    protected virtual void Start()
    {
        if (health != null)
        {
            health.OnDeath += OnDeath;
        }
    }

    protected virtual void Update()
    {
        if (health == null || !health.IsAlive)
        {
            currentState = AIState.Dead;
            return;
        }

        UpdateState();
    }

    /// <summary>
    /// Atualiza o estado da IA
    /// </summary>
    protected virtual void UpdateState()
    {
        if (player == null)
        {
            currentState = AIState.Patrol;
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRange)
        {
            currentState = AIState.Attack;
        }
        else if (distanceToPlayer <= detectionRange)
        {
            currentState = AIState.Chase;
        }
        else
        {
            currentState = AIState.Patrol;
        }
    }

    /// <summary>
    /// Move o inimigo em direção a um alvo
    /// </summary>
    protected void MoveTowards(Vector3 targetPosition)
    {
        Vector2 direction = (targetPosition - transform.position).normalized;
        lastDirection = direction;

        rigidbody.velocity = direction * moveSpeed;
        UpdateAnimation();
    }

    /// <summary>
    /// Para o movimento
    /// </summary>
    protected void StopMovement()
    {
        rigidbody.velocity = Vector2.zero;
        UpdateAnimation();
    }

    /// <summary>
    /// Atualiza animações
    /// </summary>
    protected void UpdateAnimation()
    {
        if (animator == null)
            return;

        animator.SetFloat(Constants.ANIM_DIRECTION_X, lastDirection.x);
        animator.SetFloat(Constants.ANIM_DIRECTION_Y, lastDirection.y);
        animator.SetFloat(Constants.ANIM_SPEED, rigidbody.velocity.magnitude);
    }

    /// <summary>
    /// Callback quando o inimigo morre
    /// </summary>
    protected virtual void OnDeath()
    {
        currentState = AIState.Dead;
        rigidbody.velocity = Vector2.zero;
        gameObject.layer = LayerMask.NameToLayer("Default");
    }

    protected virtual void OnDestroy()
    {
        if (health != null)
        {
            health.OnDeath -= OnDeath;
        }
    }
}
