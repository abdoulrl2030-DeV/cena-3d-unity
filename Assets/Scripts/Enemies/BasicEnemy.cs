using UnityEngine;

/// <summary>
/// Inimigo básico com patrulha e perseguição
/// </summary>
public class BasicEnemy : EnemyAI
{
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float knockbackForce = 3f;
    [SerializeField] private Transform[] patrolPoints;

    private int currentPatrolPoint = 0;
    private float patrolTimer = 0f;

    protected override void Start()
    {
        base.Start();
        
        // Se não houver pontos de patrulha, usa a posição atual
        if (patrolPoints.Length == 0)
        {
            patrolPoints = new Transform[] { transform };
        }
    }

    protected override void Update()
    {
        base.Update();

        if (currentState == AIState.Dead)
            return;

        UpdateAttackCooldown();

        switch (currentState)
        {
            case AIState.Patrol:
                HandlePatiol();
                break;
            case AIState.Chase:
                HandleChase();
                break;
            case AIState.Attack:
                HandleAttack();
                break;
        }
    }

    /// <summary>
    /// Patrulha entre pontos
    /// </summary>
    private void HandlePatiol()
    {
        if (patrolPoints.Length == 0)
            return;

        Transform targetPoint = patrolPoints[currentPatrolPoint];
        float distanceToPoint = Vector2.Distance(transform.position, targetPoint.position);

        if (distanceToPoint < 0.5f)
        {
            patrolTimer += Time.deltaTime;

            if (patrolTimer >= patrolWaitTime)
            {
                currentPatrolPoint = (currentPatrolPoint + 1) % patrolPoints.Length;
                patrolTimer = 0f;
            }

            StopMovement();
        }
        else
        {
            MoveTowards(targetPoint.position);
        }
    }

    /// <summary>
    /// Persegue o jogador
    /// </summary>
    private void HandleChase()
    {
        if (player == null)
        {
            currentState = AIState.Patrol;
            return;
        }

        MoveTowards(player.position);
    }

    /// <summary>
    /// Ataca o jogador
    /// </summary>
    private void HandleAttack()
    {
        if (player == null)
        {
            currentState = AIState.Patrol;
            return;
        }

        StopMovement();

        if (attackTimer <= 0f)
        {
            PerformAttack();
        }
    }

    /// <summary>
    /// Executa um ataque
    /// </summary>
    private void PerformAttack()
    {
        Health playerHealth = player.GetComponent<Health>();
        if (playerHealth != null)
        {
            Vector3 knockbackDir = (player.position - transform.position).normalized;
            playerHealth.TakeDamage(attackDamage, knockbackDir, knockbackForce);
        }

        attackTimer = attackCooldown;

        if (animator != null)
        {
            animator.SetBool(Constants.ANIM_IS_ATTACKING, true);
            StartCoroutine(ResetAttackAnimation());
        }
    }

    /// <summary>
    /// Atualiza o cooldown de ataque
    /// </summary>
    private void UpdateAttackCooldown()
    {
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
        }
    }

    /// <summary>
    /// Reseta a animação de ataque
    /// </summary>
    private System.Collections.IEnumerator ResetAttackAnimation()
    {
        yield return new WaitForSeconds(0.2f);
        if (animator != null)
        {
            animator.SetBool(Constants.ANIM_IS_ATTACKING, false);
        }
    }

    /// <summary>
    /// Define os pontos de patrulha
    /// </summary>
    public void SetPatrolPoints(Transform[] points)
    {
        patrolPoints = points;
        currentPatrolPoint = 0;
    }

    protected override void OnDeath()
    {
        base.OnDeath();
        
        // Pode adicionar loot aqui
        // DropLoot();
    }
}
