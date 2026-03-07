using UnityEngine;
using TMPro;

/// <summary>
/// Painel de interface do jogo (HUD)
/// </summary>
public class GameHUD : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI playerLevelText;
    [SerializeField] private TextMeshProUGUI coinsText;
    [SerializeField] private TextMeshProUGUI fpsText;
    [SerializeField] private GameObject pausePanel;

    private Health playerHealth;
    private PlayerInventory playerInventory;
    private float fpsUpdateTimer = 0.5f;

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag(Constants.PLAYER_TAG);
        if (playerObject != null)
        {
            playerHealth = playerObject.GetComponent<Health>();
            playerInventory = playerObject.GetComponent<PlayerInventory>();
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGamePaused += ShowPausePanel;
            GameManager.Instance.OnGameResumed += HidePausePanel;
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    private void Update()
    {
        UpdateFPS();
    }

    /// <summary>
    /// Atualiza o contador de FPS
    /// </summary>
    private void UpdateFPS()
    {
        if (fpsText == null)
            return;

        fpsUpdateTimer -= Time.deltaTime;

        if (fpsUpdateTimer <= 0f)
        {
            float fps = 1f / Time.deltaTime;
            fpsText.text = $"FPS: {fps:F0}";
            fpsUpdateTimer = 0.5f;
        }
    }

    /// <summary>
    /// Atualiza a contagem de moedas
    /// </summary>
    public void UpdateCoinText()
    {
        if (coinsText == null || playerInventory == null)
            return;

        int coinCount = playerInventory.GetItemCount(1); // Assumindo ID 1 para moedas
        coinsText.text = $"Gold: {coinCount}";
    }

    /// <summary>
    /// Mostra o painel de pausa
    /// </summary>
    private void ShowPausePanel()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }
    }

    /// <summary>
    /// Esconde o painel de pausa
    /// </summary>
    private void HidePausePanel()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGamePaused -= ShowPausePanel;
            GameManager.Instance.OnGameResumed -= HidePausePanel;
        }
    }
}
