using UnityEngine;

/// <summary>
/// Zona de respawn do jogador
/// </summary>
public class RespawnZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Constants.PLAYER_TAG))
        {
            Health playerHealth = collision.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.SetMaxHealth(playerHealth.MaxHealth);
                Debug.Log("Jogador respawnado!");
            }
        }
    }
}
