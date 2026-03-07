using UnityEngine;

/// <summary>
/// Gerencia o inventário básico do jogador
/// </summary>
public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private int maxInventorySlots = 10;
    private int[] itemSlots;
    private int[] itemCounts;

    public int MaxSlots => maxInventorySlots;

    private void Awake()
    {
        itemSlots = new int[maxInventorySlots];
        itemCounts = new int[maxInventorySlots];
    }

    /// <summary>
    /// Adiciona um item ao inventário
    /// </summary>
    public bool AddItem(int itemID, int count = 1)
    {
        // Tenta adicionar a um slot existente
        for (int i = 0; i < maxInventorySlots; i++)
        {
            if (itemSlots[i] == itemID)
            {
                itemCounts[i] += count;
                return true;
            }
        }

        // Tenta adicionar a um slot vazio
        for (int i = 0; i < maxInventorySlots; i++)
        {
            if (itemSlots[i] == 0)
            {
                itemSlots[i] = itemID;
                itemCounts[i] = count;
                return true;
            }
        }

        Debug.LogWarning("Inventário cheio!");
        return false;
    }

    /// <summary>
    /// Remove um item do inventário
    /// </summary>
    public bool RemoveItem(int itemID, int count = 1)
    {
        for (int i = 0; i < maxInventorySlots; i++)
        {
            if (itemSlots[i] == itemID)
            {
                itemCounts[i] -= count;
                if (itemCounts[i] <= 0)
                {
                    itemSlots[i] = 0;
                    itemCounts[i] = 0;
                }
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Obtém a contagem de um item
    /// </summary>
    public int GetItemCount(int itemID)
    {
        for (int i = 0; i < maxInventorySlots; i++)
        {
            if (itemSlots[i] == itemID)
            {
                return itemCounts[i];
            }
        }

        return 0;
    }

    /// <summary>
    /// Limpa o inventário
    /// </summary>
    public void Clear()
    {
        for (int i = 0; i < maxInventorySlots; i++)
        {
            itemSlots[i] = 0;
            itemCounts[i] = 0;
        }
    }

    /// <summary>
    /// Retorna todos os itens
    /// </summary>
    public (int itemID, int count)[] GetAllItems()
    {
        System.Collections.Generic.List<(int, int)> items = new System.Collections.Generic.List<(int, int)>();

        for (int i = 0; i < maxInventorySlots; i++)
        {
            if (itemSlots[i] != 0)
            {
                items.Add((itemSlots[i], itemCounts[i]));
            }
        }

        return items.ToArray();
    }
}
