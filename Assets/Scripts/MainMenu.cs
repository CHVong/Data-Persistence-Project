using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [SerializeField]
    public TMP_InputField playerNameInputField;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void StartGameFromMainMenu()
    {
        if (playerNameInputField == null) return;

        // Save the text string directly into the static storage slot before leaving the scene
        MainManager.StoredPlayerName = playerNameInputField.text;

        SceneManager.LoadScene("main");
        // if (playerNameInputField == null)
        // {
        //     Debug.LogError("CRITICAL: playerNameInputField is missing! Drag it into the Inspector slot.");
        //     return;
        // }
        // else if (playerNameInputField.text.Length == 0)
        // {
        //     Debug.LogError("CRITICAL: playerNameInputField is empty! Enter a name in the text field.");
        //     return;
        // }

        // if (MainManager.Instance == null)
        // {
        //     Debug.LogError("CRITICAL: MainManager.Instance is null! Is MainManager present in your scene layout?");
        //     return;
        // }
        // Debug.Log(playerNameInputField.text);
        // SceneManager.LoadScene("main");
    }

    public void QuitGameFromMainMenu()
    {
        // Closes the game if running as a built executable
        Application.Quit();

        // Stops the play mode if running inside the Unity Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public static MainMenu Instance;

    private void Awake()
    {
        // start of new code
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        // end of new code

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

}
