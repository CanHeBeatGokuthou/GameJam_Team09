using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{

    public void ContinueClicked()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitClicked()
    {
        Application.Quit();
    }

    public void ResumeClicked()
    {
        SceneManager.Instance
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
