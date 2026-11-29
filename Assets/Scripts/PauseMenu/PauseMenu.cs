
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject pauseMenuPanel;
    public GameObject menuPanel;
    public GameObject controlsPanel;

    [Header("Player")]
    public Transform player;

    private bool isPaused = false;

    private float previousTimeScale = 1f;

    void Start()
    {
        pauseMenuPanel.SetActive(false);
        menuPanel.SetActive(true);
        controlsPanel.SetActive(false);

        Time.timeScale = 1f;

        LoadGame();
    }


    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }


    public void PauseGame()
    {
        isPaused = true;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        pauseMenuPanel.SetActive(true);
        menuPanel.SetActive(true);
        controlsPanel.SetActive(false);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void ResumeGame()
    {
        isPaused = false;

        Time.timeScale = previousTimeScale;

        pauseMenuPanel.SetActive(false);

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void OpenControls()
    {
        menuPanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    public void BackToMenu()
    {
        controlsPanel.SetActive(false);
        menuPanel.SetActive(true);
    }

    public void SaveGame()
    {
        if (player == null)
        {
            Debug.LogWarning("No player assigned to PauseMenu!");
            return;
        }

        PlayerPrefs.SetString(
            "SavedScene",
            SceneManager.GetActiveScene().name
        );

        PlayerPrefs.SetFloat("PlayerX", player.position.x);
        PlayerPrefs.SetFloat("PlayerY", player.position.y);
        PlayerPrefs.SetFloat("PlayerZ", player.position.z);

        PlayerPrefs.Save();

        Debug.Log("Game Saved!");
    }

    public void LoadGame()
    {
        if (player == null)
            return;

        string savedScene = PlayerPrefs.GetString("SavedScene", "");

        if (savedScene != SceneManager.GetActiveScene().name)
            return;

        if (!PlayerPrefs.HasKey("PlayerX"))
            return;

        Vector3 savedPosition = new Vector3(
            PlayerPrefs.GetFloat("PlayerX"),
            PlayerPrefs.GetFloat("PlayerY"),
            PlayerPrefs.GetFloat("PlayerZ")
        );

        player.position = savedPosition;
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
