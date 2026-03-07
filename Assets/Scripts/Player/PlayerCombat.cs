using UnityEngine;

/// <summary>
/// Sistema de combate do jogador
/// </summary>
public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private float attackCooldown = 0.5f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackRange = 1f;
    [SerializeField] private float knockbackForce = 5f;
    [SerializeField] private Transform attackOrigin;

    private Animator animator;
    private Health health;
    private PlayerMovement movement;
    private float attackTimer = 0f;
    private bool canAttack = true;

    public float AttackCooldown => attackCooldown;
    public float AttackTimer => attackTimer;
    public bool CanAttack => canAttack && attackTimer <= 0f;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        health = GetComponent<Health>();
        movement = GetComponent<PlayerMovement>();

        if (animator == null)
            Debug.LogError("PlayerCombat precisa de um Animator!");
    }

    private void Start()
    {
        if (health != null)
        {
            health.OnDeath += OnDeath;
        }

        if (attackOrigin == null)
        {
            attackOrigin = transform;
        }
    }

    private void Update()
    {
        if (!canAttack || health == null || !health.IsAlive)
            return;

        UpdateAttackCooldown();
        HandleAttackInput();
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
    /// Trata o input de ataque
    /// </summary>
    private void HandleAttackInput()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (CanAttack)
            {
                PerformAttack();
            }
        }
    }

    /// <summary>
    /// Executa um ataque
    /// </summary>
    public void PerformAttack()
    {
        if (!CanAttack || health == null || !health.IsAlive)
            return;

        attackTimer = attackCooldown;
        canAttack = false;

        if (animator != null)
        {
            animator.SetBool(Constants.ANIM_IS_ATTACKING, true);
            StartCoroutine(ResetAttackAnimation());
        }

        // Detecta inimigos no alcance
        DetectAndDamageEnemies();
    }

    /// <summary>
    /// Detecta e causa dano aos inimigos em alcance
    /// </summary>
    private void DetectAndDamageEnemies()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackOrigin.position, attackRange);

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag(Constants.ENEMY_TAG))
            {
                Health enemyHealth = hit.GetComponent<Health>();
                if (enemyHealth != null)
                {
                    // Calcula direção do knockback
                    Vector3 knockbackDir = (hit.transform.position - attackOrigin.position).normalized;
                    enemyHealth.TakeDamage(attackDamage, knockbackDir, knockbackForce);
                }
            }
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
        canAttack = true;
    }

    /// <summary>
    /// Define o dano do ataque
    /// </summary>
    public void SetAttackDamage(float damage)
    {
        attackDamage = damage;
    }

    /// <summary>
    /// Visualiza o alcance do ataque no editor
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        if (attackOrigin == null)
            attackOrigin = transform;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackOrigin.position, attackRange);
    }

    /// <summary>
    /// Callback para quando o personagem morre
    /// </summary>
    private void OnDeath()
    {
        canAttack = false;
    }

    private void OnDestroy()
    {
        if (health != null)
        {
            health.OnDeath -= OnDeath;
        }
    }
}
