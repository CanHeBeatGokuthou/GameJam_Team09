using UnityEngine;
using UnityEngine.InputSystem.HID;
using UnityEngine.UI;

namespace DefaultNamespace
{
    public class Menu : MonoBehaviour
    {
        [SerializeField] private Button _newGame;
        [SerializeField] private Button _exit;
        [SerializeField] private Button _guide;
        [SerializeField] private MenuManager _menuManager;

        public void Start()
        {
            _exit.onClick.AddListener(_menuManager.QuitClicked);
            _guide.onClick.AddListener(() =>_menuManager.PlayClicked("Guide"));
            _newGame.onClick.AddListener(() =>_menuManager.PlayClicked("Opening"));
        }
    }
}