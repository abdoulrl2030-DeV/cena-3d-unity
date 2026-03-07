using UnityEngine;
using System;

/// <summary>
/// Item colecionável (poção, ouro, etc)
/// </summary>
public class CollectibleItem : MonoBehaviour
{
    [SerializeField] private int itemID = 1;
    [SerializeField] private int itemCount = 1;
    [SerializeField] private float attractSpeed = 5f;
    [SerializeField] private float attractRange = 10f;

    private bool isCollected = false;
    private Transform player;

    public event Action<int, int> OnCollected;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag(Constants.PLAYER_TAG)?.transform;
    }

    private void Update()
    {
        if (isCollected || player == null)
            return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer < attractRange)
        {
            AttractToPlayer();
        }

        if (distanceToPlayer < 0.5f)
        {
            Collect();
        }
    }

    /// <summary>
    /// Atrai o item em direção ao jogador
    /// </summary>
    private void AttractToPlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        transform.position += direction * attractSpeed * Time.deltaTime;
    }

    /// <summary>
    /// Coleta o item
    /// </summary>
    private void Collect()
    {
        isCollected = true;

        PlayerInventory inventory = player.GetComponent<PlayerInventory>();
        if (inventory != null)
        {
            inventory.AddItem(itemID, itemCount);
        }

        OnCollected?.Invoke(itemID, itemCount);
        Destroy(gameObject);
    }

    /// <summary>
    /// Define o ID e contagem do item
    /// </summary>
    public void SetItem(int id, int count = 1)
    {
        itemID = id;
        itemCount = count;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Constants.PLAYER_TAG))
        {
            Collect();
        }
    }
}
