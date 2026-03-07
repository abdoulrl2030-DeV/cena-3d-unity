using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Menu de pausa do jogo
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private Button quitButton;

    private void Start()
    {
        if (resumeButton != null)
            resumeButton.onClick.AddListener(Resume);

        if (restartButton != null)
            restartButton.onClick.AddListener(Restart);

        if (menuButton != null)
            menuButton.onClick.AddListener(GoToMenu);

        if (quitButton != null)
            quitButton.onClick.AddListener(Quit);
    }

    /// <summary>
    /// Retoma o jogo
    /// </summary>
    private void Resume()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.Resume();
        }
    }

    /// <summary>
    /// Reinicia o nível
    /// </summary>
    private void Restart()
    {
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
        if (GameManager.Instance != null)
        {
            GameManager.Instance.QuitGame();
        }
    }

    private void OnDestroy()
    {
        if (resumeButton != null)
            resumeButton.onClick.RemoveListener(Resume);

        if (restartButton != null)
            restartButton.onClick.RemoveListener(Restart);

        if (menuButton != null)
            menuButton.onClick.RemoveListener(GoToMenu);

        if (quitButton != null)
            quitButton.onClick.RemoveListener(Quit);
    }
}
