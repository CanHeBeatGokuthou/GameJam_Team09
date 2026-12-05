using UnityEngine;

public class DialogueInvoker : MonoBehaviour
{
    void OnMouseDown() {
        Debug.Log("click");
        Dialogue dialogue = GetComponentInParent<Dialogue>();
        dialogue.DialogueBox.SetActive(true);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
