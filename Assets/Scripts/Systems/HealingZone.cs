using UnityEngine;

/// <summary>
/// Zona de cura para o jogador
/// </summary>
public class HealingZone : MonoBehaviour
{
    [SerializeField] private float healAmount = 10f;
    [SerializeField] private float healInterval = 1f;

    private float lastHealTime = 0f;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag(Constants.PLAYER_TAG))
        {
            if (Time.time - lastHealTime >= healInterval)
            {
                Health playerHealth = collision.GetComponent<Health>();
                if (playerHealth != null && !playerHealth.IsAlive == false)
                {
                    playerHealth.Heal(healAmount);
                    lastHealTime = Time.time;
                }
            }
        }
    }
}
