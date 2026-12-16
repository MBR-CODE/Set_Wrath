using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public bool gameWon = false;
    public bool gameLost = false;

    public GameObject victoryPanel;
    public GameObject defeatPanel;
    public GameObject finalMenu;

    public GameObject findGearObjective;
    public GameObject defeatSetObjective;
    public GameObject Player;
    public GameObject PlayerUi;

    //sound 
    public AudioSource musicSource;
    public AudioClip preCutsceneMusic;
    public AudioClip bossMusic;

    //mainmenu 
    public GameObject mainMenu;
    public static bool skipMenu = false;


    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Mouse clicked");
        }
    }

    void Awake()
    {
        instance = this;

        finalMenu.SetActive(false);
        victoryPanel.SetActive(false);
        defeatPanel.SetActive(false);
        findGearObjective.SetActive(true);
        defeatSetObjective.SetActive(false);


        musicSource.clip = preCutsceneMusic;
        musicSource.loop = true;
        musicSource.Play();

        if (!skipMenu)
        {
            mainMenu.SetActive(true);
            Time.timeScale = 0;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            mainMenu.SetActive(false);
            Player.SetActive(true);
            PlayerUi.SetActive(true);

            Time.timeScale = 1;
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;

            skipMenu = false;
        }
    }

    public void Win()
    {
        if (gameWon)
            return;

        gameWon = true;
        findGearObjective.SetActive(false);
        defeatSetObjective.SetActive(false);
        finalMenu.SetActive(true);
        victoryPanel.SetActive(true);
       

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Time.timeScale = 0;
    }

    public void Lose()
    {
        if (gameLost)
            return;

        gameLost = true;
        findGearObjective.SetActive(false);
        defeatSetObjective.SetActive(false);
        finalMenu.SetActive(true);
        defeatPanel.SetActive(true);


        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Time.timeScale = 0;
    }

    public void Restart()
    {
        skipMenu = true;
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        Debug.Log("MAIN MENU BUTTON PRESSED");

        skipMenu = false;
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void StartBossObjective()
    {
        findGearObjective.SetActive(false);
        defeatSetObjective.SetActive(true);
        musicSource.clip = bossMusic;
        musicSource.Play();
    }

    public void StartGame()
    {
        mainMenu.SetActive(false);

        Player.SetActive(true);
        PlayerUi.SetActive(true);

        Time.timeScale = 1;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        skipMenu = false;
    }

    // Stop Play Mode in the Editor; quit the application in a build
    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }

}
