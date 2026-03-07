using UnityEngine;
using System;

/// <summary>
/// Sistema de vida para Player e Inimigos
/// </summary>
public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;
    [SerializeField] private bool invincible = false;
    [SerializeField] private float invincibilityDuration = 0.3f;

    private float invincibilityTimer = 0f;
    private Animator animator;

    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public bool IsAlive => currentHealth > 0f;
    public bool IsInvincible => invincibilityTimer > 0f;

    public event Action<float> OnHealthChanged;
    public event Action OnDeath;
    public event Action OnTakeDamage;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        currentHealth = maxHealth;
    }

    private void Update()
    {
        if (invincibilityTimer > 0f)
        {
            invincibilityTimer -= Time.deltaTime;
        }
    }

    /// <summary>
    /// Causa dano ao personagem
    /// </summary>
    public void TakeDamage(float damage, Vector3 knockbackDirection = default, float knockbackForce = 0f)
    {
        if (!IsAlive || (IsInvincible && !invincible))
            return;

        currentHealth -= damage;
        invincibilityTimer = invincibilityDuration;

        OnTakeDamage?.Invoke();
        OnHealthChanged?.Invoke(currentHealth);

        if (animator != null)
        {
            animator.SetBool(Constants.ANIM_IS_HURT, true);
            StartCoroutine(ResetHurtAnimation());
        }

        // Aplicar knockback se houver Rigidbody2D
        if (knockbackForce > 0f)
        {
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null && knockbackDirection != default)
            {
                rb.velocity = knockbackDirection.normalized * knockbackForce;
            }
        }

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    /// <summary>
    /// Cura o personagem
    /// </summary>
    public void Heal(float amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        OnHealthChanged?.Invoke(currentHealth);
    }

    /// <summary>
    /// Define a vida máxima
    /// </summary>
    public void SetMaxHealth(float newMaxHealth)
    {
        maxHealth = newMaxHealth;
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth);
    }

    /// <summary>
    /// Mata o personagem imediatamente
    /// </summary>
    public void Die()
    {
        if (!IsAlive)
            return;

        currentHealth = 0f;
        OnDeath?.Invoke();

        if (animator != null)
        {
            animator.SetBool(Constants.ANIM_IS_DEAD, true);
        }

        // Desabilita colisores de ataque
        foreach (Collider2D col in GetComponents<Collider2D>())
        {
            if (col.CompareTag("Attack"))
                col.enabled = false;
        }

        // Pode adicionar mais lógica aqui (efeitos de morte, loot, etc)
    }

    /// <summary>
    /// Reseta a animação de dano
    /// </summary>
    private System.Collections.IEnumerator ResetHurtAnimation()
    {
        yield return new WaitForSeconds(0.1f);
        if (animator != null)
        {
            animator.SetBool(Constants.ANIM_IS_HURT, false);
        }
    }
}
