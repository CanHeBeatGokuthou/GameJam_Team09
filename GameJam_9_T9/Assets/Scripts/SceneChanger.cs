using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] private string pauseScene = "PauseMenu";
    [SerializeField] private string gameScene = "GameScene";
    [SerializeField] private string menuScene = "MenuScene";
    [SerializeField] private string victoryScene = "VictoryScene";
    [SerializeField] private string gameOverScene = "GameOverScene";
    [SerializeField] private string room1Scene = "Room1Scene";
    [SerializeField] private string room2Scene = "Room2Scene";
    [SerializeField] private string OutSideScene = "OutSideScene";

    bool paused = false;
    public static SceneChanger Instance { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (paused)
            {
                ResumeGame();
            }
            else
            {
                TriggerPause();
            }
        }
    }

    private void Awake()
    {
        Instance = this;
    }

    public void TriggerPause()
    {
        paused = !paused;
        Time.timeScale = paused ? 0f : 1f;
    }

    public void ResumeGame()
    {
        paused = false;
        Time.timeScale = 1f;
        SceneManager.UnloadSceneAsync(pauseScene);
    }
    public void TriggerMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);
    }

    public void TriggerGameOver()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(victoryScene);
    }

    public void TriggerVictory()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameOverScene);
    }
    
}
