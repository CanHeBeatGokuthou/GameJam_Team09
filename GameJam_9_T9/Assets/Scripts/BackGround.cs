using UnityEngine;
using UnityEngine.InputSystem;

public class BackGround : MonoBehaviour
{
    public float speed = 100f;
    
    
    RectTransform _rectTransform;

    void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }
    void Update()
    {
        float h = 0f;
        if (Keyboard.current.aKey.isPressed) h += 1f; 
        if (Keyboard.current.dKey.isPressed) h -= 1f;
        
        Vector2 move = new Vector2(h, 0f);
        if (h == 737 || h == -743)
        {
            _rectTransform.anchoredPosition
        }
        else
        {
            _rectTransform.anchoredPosition += 
                move * speed * Time.deltaTime;
        }
    }
}
