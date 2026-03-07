using UnityEngine;
using System;

/// <summary>
/// Gerenciador principal do jogo
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private bool isPaused = false;

    private GameObject player;

    public bool IsPaused => isPaused;
    public GameObject Player => player;

    public event Action OnGamePaused;
    public event Action OnGameResumed;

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

    private void Start()
    {
        InitializeGame();
    }

    private void Update()
    {
        HandlePauseInput();
    }

    /// <summary>
    /// Inicializa o jogo
    /// </summary>
    private void InitializeGame()
    {
        player = GameObject.FindGameObjectWithTag(Constants.PLAYER_TAG);

        if (player == null)
        {
            Debug.LogError("Player não encontrado! Certifique-se de que existe um GameObject com a tag 'Player'");
        }
    }

    /// <summary>
    /// Trata o input de pausa
    /// </summary>
    private void HandlePauseInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    /// <summary>
    /// Pausa o jogo
    /// </summary>
    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;
        OnGamePaused?.Invoke();
    }

    /// <summary>
    /// Retoma o jogo
    /// </summary>
    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;
        OnGameResumed?.Invoke();
    }

    /// <summary>
    /// Reinicia o nível
    /// </summary>
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }

    /// <summary>
    /// Carrega uma cena
    /// </summary>
    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// Sai do jogo
    /// </summary>
    public void QuitGame()
    {
        Time.timeScale = 1f;
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
