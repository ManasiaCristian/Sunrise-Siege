using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject UIweapons;
    [Header("References")]
    [SerializeField] private PlayerInputHandler playerInputHandler;

    [Header("Settings")]
    [Tooltip("Name of your main menu scene, if you add a quit to menu button.")]
    [SerializeField] private string mainMenuSceneName = "Menu";

    public static bool IsGamePaused { get; private set; }

    private void Awake()
    {
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
        }
        IsGamePaused = false;
        Time.timeScale = 1f;
    }

    private void OnEnable()
    {
        if (playerInputHandler != null)
        {
            playerInputHandler.PauseInput += TogglePauseState;
        }
    }

    private void OnDisable()
    {
        if (playerInputHandler != null)
        {
            playerInputHandler.PauseInput -= TogglePauseState;
        }

        if (IsGamePaused)
        {
            ResumeGameUnmanaged();
        }
    }

    private void TogglePauseState()
    {
        if (IsGamePaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        if (IsGamePaused) return;

        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(true);
            UIweapons.SetActive(false);
        }
        Time.timeScale = 0f;
        IsGamePaused = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        if (!IsGamePaused) return;

        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
            UIweapons.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Time.timeScale = 1f;
        IsGamePaused = false;
    }

    private void ResumeGameUnmanaged()
    {
        Time.timeScale = 1f;
    }


    public void OnResumeButtonPressed()
    {
        ResumeGame();
    }

    public void OnQuitToMainMenuButtonPressed()
    {
        ResumeGameUnmanaged();
        SceneManager.LoadScene(mainMenuSceneName);
    }
}