using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Tela de Game Over
/// </summary>
public class GameOverScreen : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private Button quitButton;

    private void Start()
    {
        if (restartButton != null)
            restartButton.onClick.AddListener(Restart);

        if (menuButton != null)
            menuButton.onClick.AddListener(GoToMenu);

        if (quitButton != null)
            quitButton.onClick.AddListener(Quit);

        // Monitora a morte do jogador
        GameObject playerObject = GameObject.FindGameObjectWithTag(Constants.PLAYER_TAG);
        if (playerObject != null)
        {
            Health playerHealth = playerObject.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.OnDeath += ShowGameOver;
            }
        }
    }

    /// <summary>
    /// Mostra a tela de Game Over
    /// </summary>
    private void ShowGameOver()
    {
        gameObject.SetActive(true);
        Time.timeScale = 0f;
    }

    /// <summary>
    /// Reinicia o nível
    /// </summary>
    private void Restart()
    {
        Time.timeScale = 1f;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartLevel();
        }
    }

    /// <summary>
    /// Vai para o menu principal
    /// </summary>
    private void GoToMenu()
    {
        Time.timeScale = 1f;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadScene("MainMenu");
        }
    }

    /// <summary>
    /// Sai do jogo
    /// </summary>
    private void Quit()
    {
        Time.timeScale = 1f;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.QuitGame();
        }
    }

    private void OnDestroy()
    {
        if (restartButton != null)
            restartButton.onClick.RemoveListener(Restart);

        if (menuButton != null)
            menuButton.onClick.RemoveListener(GoToMenu);

        if (quitButton != null)
            quitButton.onClick.RemoveListener(Quit);
    }
}
