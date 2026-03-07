using UnityEngine;
using System;

/// <summary>
/// Sistema de salvamento básico do jogo
/// </summary>
public class SaveSystem : MonoBehaviour
{
    [System.Serializable]
    public class PlayerSaveData
    {
        public float positionX;
        public float positionY;
        public float health;
        public int coins;
    }

    public static SaveSystem Instance { get; private set; }

    private const string SAVE_KEY = "PlayerSaveData";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Salva o progresso do jogador
    /// </summary>
    public void SaveGame()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag(Constants.PLAYER_TAG);
        if (playerObject == null)
            return;

        PlayerSaveData saveData = new PlayerSaveData();

        // Salva posição
        saveData.positionX = playerObject.transform.position.x;
        saveData.positionY = playerObject.transform.position.y;

        // Salva vida
        Health health = playerObject.GetComponent<Health>();
        if (health != null)
        {
            saveData.health = health.CurrentHealth;
        }

        // Salva moedas
        PlayerInventory inventory = playerObject.GetComponent<PlayerInventory>();
        if (inventory != null)
        {
            saveData.coins = inventory.GetItemCount(1);
        }

        string json = JsonUtility.ToJson(saveData);
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();

        Debug.Log("Jogo salvo!");
    }

    /// <summary>
    /// Carrega o progresso do jogador
    /// </summary>
    public void LoadGame()
    {
        if (!PlayerPrefs.HasKey(SAVE_KEY))
        {
            Debug.LogWarning("Nenhum save encontrado!");
            return;
        }

        string json = PlayerPrefs.GetString(SAVE_KEY);
        PlayerSaveData saveData = JsonUtility.FromJson<PlayerSaveData>(json);

        GameObject playerObject = GameObject.FindGameObjectWithTag(Constants.PLAYER_TAG);
        if (playerObject != null)
        {
            // Restaura posição
            playerObject.transform.position = new Vector3(saveData.positionX, saveData.positionY, 0f);

            // Restaura vida
            Health health = playerObject.GetComponent<Health>();
            if (health != null && saveData.health > 0)
            {
                health.SetMaxHealth(health.MaxHealth);
                health.Heal(saveData.health - health.CurrentHealth);
            }

            // Restaura moedas
            PlayerInventory inventory = playerObject.GetComponent<PlayerInventory>();
            if (inventory != null)
            {
                inventory.Clear();
                inventory.AddItem(1, (int)saveData.coins);
            }
        }

        Debug.Log("Jogo carregado!");
    }

    /// <summary>
    /// Deleta o save
    /// </summary>
    public void DeleteSave()
    {
        if (PlayerPrefs.HasKey(SAVE_KEY))
        {
            PlayerPrefs.DeleteKey(SAVE_KEY);
            PlayerPrefs.Save();
            Debug.Log("Save deletado!");
        }
    }

    /// <summary>
    /// Verifica se existe um save
    /// </summary>
    public bool HasSave()
    {
        return PlayerPrefs.HasKey(SAVE_KEY);
    }
}
