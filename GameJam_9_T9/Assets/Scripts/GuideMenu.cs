using UnityEngine;
using UnityEngine.InputSystem.HID;
using UnityEngine.UI;

public class GuideMenu : MonoBehaviour
{
    [SerializeField] private Button _newGame;
    [SerializeField] private MenuManager _menuManager;

    public void Start()
    {
        _newGame.onClick.AddListener(() => _menuManager.PlayClicked("GameMenu"));
    }
}