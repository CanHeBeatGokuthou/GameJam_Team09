using UnityEngine;
using UnityEngine.UI;

public class SceneButtonArroww : MonoBehaviour
{
    public enum Destinations
    {
        Opening,
        Room1,
        Room2,
        Outside
    }
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnArrowClicked);
        }
    }

    [SerializeField] private Destinations destination = Destinations.Room1;

    public void OnArrowClicked()
    {
        switch (destination)
        {
            case Destinations.Opening:
            case Destinations.Room1:
                SceneChanger.Instance.GoToRoom1();
                break;
            case Destinations.Room2:
                SceneChanger.Instance.GoToRoom2();
                break;
            case Destinations.Outside:
                SceneChanger.Instance.GoToOutside();
                break;
        }
    }
    
}
