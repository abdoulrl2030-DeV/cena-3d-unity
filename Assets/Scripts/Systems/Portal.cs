using UnityEngine;

/// <summary>
/// Zona porta que teleporta o jogador
/// </summary>
public class Portal : MonoBehaviour
{
    [SerializeField] private Transform destinationPoint;
    [SerializeField] private Vector3 spawnOffset = Vector3.zero;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Constants.PLAYER_TAG))
        {
            if (destinationPoint != null)
            {
                collision.transform.position = destinationPoint.position + spawnOffset;
                Debug.Log("Jogador teleportado!");
            }
            else
            {
                Debug.LogWarning("Portal sem destino configurado!");
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (destinationPoint != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, destinationPoint.position);
            Gizmos.DrawWireSphere(destinationPoint.position, 0.5f);
        }
    }
}
