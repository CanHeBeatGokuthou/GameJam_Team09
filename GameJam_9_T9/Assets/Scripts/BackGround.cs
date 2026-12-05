using UnityEngine;
using UnityEngine.InputSystem;

public class BackGround : MonoBehaviour
{
    public float speed = 00f;
    public float minX = -743f;
    public float maxX = 737f;
    
    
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
        float posX = _rectTransform.anchoredPosition.x;
        if (posX <= minX || posX >= maxX)
        {
            float newPosX = Mathf.Clamp(posX, minX, maxX) + move.x * speed * Time.deltaTime;
            _rectTransform.anchoredPosition =
                new Vector2(Mathf.Clamp(newPosX, minX, maxX),
                _rectTransform.anchoredPosition.y);
        }
        else
        {
            float newPosX = Mathf.Clamp(posX+ move.x * speed * Time.deltaTime, minX, maxX);
            _rectTransform.anchoredPosition = new Vector2(newPosX, _rectTransform.anchoredPosition.y);
        }
    }
}
