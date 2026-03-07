using UnityEngine;

/// <summary>
/// Projétil disparado por inimigos
/// </summary>
public class Projectile : MonoBehaviour
{
    [SerializeField] private float damage = 5f;
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private float knockbackForce = 3f;
    [SerializeField] private bool destroyOnHit = true;

    private float lifeTimer = 0f;

    private void Start()
    {
        lifeTimer = lifetime;
    }

    private void Update()
    {
        lifeTimer -= Time.deltaTime;

        if (lifeTimer <= 0f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Constants.PLAYER_TAG))
        {
            Health playerHealth = collision.GetComponent<Health>();
            if (playerHealth != null)
            {
                Vector3 knockbackDir = transform.right;
                playerHealth.TakeDamage(damage, knockbackDir, knockbackForce);
            }

            if (destroyOnHit)
            {
                Destroy(gameObject);
            }
        }
        else if (collision.CompareTag(Constants.OBSTACLE_TAG))
        {
            if (destroyOnHit)
            {
                Destroy(gameObject);
            }
        }
    }

    /// <summary>
    /// Define o dano do projétil
    /// </summary>
    public void SetDamage(float newDamage)
    {
        damage = newDamage;
    }
}
