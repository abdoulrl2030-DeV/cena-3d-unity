using UnityEngine;

/// <summary>
/// Inimigo que voa em volta do jogador
/// </summary>
public class FlyingEnemy : EnemyAI
{
    [SerializeField] private float orbitDistance = 3f;
    [SerializeField] private float orbitSpeed = 2f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float attackDamage = 8f;
    [SerializeField] private float knockbackForce = 2f;

    private float attackTimer = 0f;
    private float orbitAngle = 0f;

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
    /// Patrulha em padrão circular
    /// </summary>
    private void HandlePatrol()
    {
        orbitAngle += orbitSpeed * Time.deltaTime;
        Vector3 orbitPosition = new Vector3(
            Mathf.Cos(orbitAngle) * 2f,
            Mathf.Sin(orbitAngle) * 2f,
            0f
        );

        MoveTowards(transform.position + orbitPosition);
    }

    /// <summary>
    /// Orbita ao redor do jogador
    /// </summary>
    private void HandleChase()
    {
        if (player == null)
        {
            currentState = AIState.Patrol;
            return;
        }

        orbitAngle += orbitSpeed * Time.deltaTime;
        Vector3 orbitPosition = new Vector3(
            Mathf.Cos(orbitAngle) * orbitDistance,
            Mathf.Sin(orbitAngle) * orbitDistance,
            0f
        );

        MoveTowards(player.position + orbitPosition);
    }

    /// <summary>
    /// Ataca o jogador enquanto orbita
    /// </summary>
    private void HandleAttack()
    {
        if (player == null)
        {
            currentState = AIState.Patrol;
            return;
        }

        // Ancora-se ao redor do jogador
        orbitAngle += orbitSpeed * Time.deltaTime;
        Vector3 orbitPosition = new Vector3(
            Mathf.Cos(orbitAngle) * (orbitDistance * 0.5f),
            Mathf.Sin(orbitAngle) * (orbitDistance * 0.5f),
            0f
        );

        MoveTowards(player.position + orbitPosition);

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
}
