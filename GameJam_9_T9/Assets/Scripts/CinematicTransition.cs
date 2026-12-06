using UnityEngine;
using UnityEngine.SceneManagement;

public class CinematicTransition : MonoBehaviour
{
   [SerializeField] private string nextScene;

   public void AnimationFinished()
   {
      SceneManager.LoadScene(nextScene);
   }
}
