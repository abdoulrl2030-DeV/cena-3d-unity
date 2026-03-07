using UnityEngine;

/// <summary>
/// Inimigo com ataque à distância (projéteis)
/// </summary>
public class RangedEnemy : EnemyAI
{
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float projectileDamage = 5f;
    [SerializeField] private float projectileSpeed = 8f;
    [SerializeField] private Transform projectileSpawnPoint;
    [SerializeField] private GameObject projectilePrefab;

    private float attackTimer = 0f;
    private bool isCharging = false;

    protected override void Start()
    {
        base.Start();

        if (projectileSpawnPoint == null)
        {
            projectileSpawnPoint = transform;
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
                HandlePatrol();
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
    /// Patrulha
    /// </summary>
    private void HandlePatrol()
    {
        StopMovement();
    }

    /// <summary>
    /// Persegue até o alcance de ataque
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
    /// Ataca o jogador com projéteis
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
            ShootProjectile();
            attackTimer = attackCooldown;
        }
    }

    /// <summary>
    /// Dispara um projétil
    /// </summary>
    private void ShootProjectile()
    {
        if (projectilePrefab == null)
        {
            Debug.LogError("Prefab de projétil não atribuído!");
            return;
        }

        if (player == null)
            return;

        // Instancia o projétil
        GameObject projectile = Instantiate(projectilePrefab, projectileSpawnPoint.position, Quaternion.identity);

        // Calcula a direção
        Vector2 direction = (player.position - projectileSpawnPoint.position).normalized;

        // Configura o projétil
        Rigidbody2D projectileRb = projectile.GetComponent<Rigidbody2D>();
        if (projectileRb != null)
        {
            projectileRb.velocity = direction * projectileSpeed;
        }

        // Atira a animação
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
        yield return new WaitForSeconds(0.3f);
        if (animator != null)
        {
            animator.SetBool(Constants.ANIM_IS_ATTACKING, false);
        }
    }
}
