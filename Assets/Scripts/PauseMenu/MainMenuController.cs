
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("New Game")]
    [SerializeField] private string startingScene = "Town";

    [Header("Main Menu UI")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject controlsPanel;

    private string savedScene;
    private Vector3 savedPosition;

    [Header("Scene Transition")]
    [SerializeField] private TransitionStyle transitionStyle = TransitionStyle.Blinds;
    [SerializeField] private TMP_FontAsset titleFont;
    [SerializeField] private float closeTime = 0.55f;
    [SerializeField] private float openTime = 0.6f;
    [SerializeField] private float blackTime = 0.8f;

    void Start()
    {
        menuPanel.SetActive(true);
        controlsPanel.SetActive(false);
    }

    // START NEW GAME
    //public void StartGame()
    //{
    //    Debug.Log("NEW GAME BUTTON CLICKED!");
    //    SceneManager.LoadScene(startingScene);
    //}

    public void StartGame()
    {
        Debug.Log("NEW GAME BUTTON CLICKED!");
        LoadSceneWithTransition(startingScene, "Entering Town");
    }

    // LOAD EXISTING SAVE
    public void LoadGame()
    {
        savedScene = PlayerPrefs.GetString("SavedScene", "");

        if (string.IsNullOrEmpty(savedScene) ||
            !PlayerPrefs.HasKey("PlayerX"))
        {
            Debug.LogWarning("No saved game found!");
            return;
        }

        savedPosition = new Vector3(
            PlayerPrefs.GetFloat("PlayerX"),
            PlayerPrefs.GetFloat("PlayerY"),
            PlayerPrefs.GetFloat("PlayerZ")
        );

        SceneManager.sceneLoaded += RestorePlayerPosition;
        LoadSceneWithTransition(savedScene, "Welcome Back");
        //SceneManager.LoadScene(savedScene);
    }

    private void RestorePlayerPosition(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= RestorePlayerPosition;

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogWarning("Couldn't find Player in loaded scene!");
            return;
        }

        CharacterController cc =
            player.GetComponent<CharacterController>();

        if (cc != null)
            cc.enabled = false;

        player.transform.position = savedPosition;

        Rigidbody rb = player.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.position = savedPosition;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        if (cc != null)
            cc.enabled = true;

        Debug.Log("Save loaded!");
    }

    // OPEN CONTROLS
    public void OpenControls()
    {
        menuPanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    // BACK TO MAIN MENU
    public void BackToMainMenu()
    {
        controlsPanel.SetActive(false);
        menuPanel.SetActive(true);
    }

    private void LoadSceneWithTransition(string scene, string title)
    {
        SceneTransitionOverlay.Play(new SceneTransitionOverlay.Settings
        {
            scene = scene,
            style = transitionStyle,
            title = title,
            subtitle = "",
            font = titleFont,
            closeTime = closeTime,
            openTime = openTime,
            blackTime = blackTime,
            rimColor = new Color(0.92f, 0.84f, 0.68f),
            titleColor = new Color(0.98f, 0.95f, 0.88f),
            subtitleColor = new Color(0.96f, 0.78f, 0.42f),
            focus = null
        });
    }

    // QUIT
    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
