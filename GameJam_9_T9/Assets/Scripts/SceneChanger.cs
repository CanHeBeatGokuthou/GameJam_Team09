using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] private string menuScene = "GameMenu";
    [SerializeField] private string gameOverScene = "GameOverScene";
    [SerializeField] private string openingScene = "Opening";
    [SerializeField] private string room1Scene = "Room1_Scene";
    [SerializeField] private string room2Scene = "Room2_Scene";
    [SerializeField] private string outSideScene = "Outside_Scene";

    bool paused = false;
    public static SceneChanger Instance { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    

    private void Awake()
    {
        Instance = this;
    }
    
    public void GoToScene(string targetScene)
    {
        string current = SceneManager.GetActiveScene().name;
        Debug.Log($"Current: '{current}' | Target: '{targetScene}' | Expected Outside: '{outSideScene}' | Expected Room1: '{room1Scene}'");

        bool allowed =
            (current == openingScene && targetScene == room1Scene)||
            (current == room1Scene && 
             (targetScene == room2Scene || targetScene == outSideScene)) ||
            (current == room2Scene && targetScene == room1Scene) ||
            (current == outSideScene && targetScene == room1Scene);

        if (!allowed)
        {
            Debug.LogWarning($"Cannot go from {current} to {targetScene}");
            return;
        }

        LoadScene(targetScene);
    }

    public void GoToRoom1() => GoToScene(room1Scene);
    public void GoToRoom2() => GoToScene(room2Scene);
    public void GoToOutside() => GoToScene(outSideScene);

    public void TriggerMainMenu() => LoadScene(menuScene);
    public void TriggerGameOver() => LoadScene(gameOverScene);
    public void TriggerVictory() => LoadScene(gameOverScene);

    private void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
    
}
