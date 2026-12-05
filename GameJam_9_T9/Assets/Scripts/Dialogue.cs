using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public bool[] endLines;
    public float textSpeed;
    public Transform choiceContainer;
    public GameObject choiceButtonPrefab;
    public DialogueChoice[] choices;
    

    private int index;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textComponent.text = string.Empty;
        StartDialogue();
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (choiceContainer.childCount > 0) return;

            if (textComponent.text == lines[index])
            {
                NextLine();
            }
            else { 
                StopAllCoroutines();
                textComponent.text = lines[index];
            }
        }
    }

    void StartDialogue() { 
        index = 0;
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine() {
        textComponent.text = string.Empty;
        foreach (char c in lines[index].ToCharArray()) {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine() {
        ClearChoices();
        if (!endLines[index])
        {
            index++;
            StopAllCoroutines();
            StartCoroutine(TypeLine());

            foreach (DialogueChoice dialogueChoice in choices) {
                if (dialogueChoice.dialogueIndex == index) {
                    DisplayChoices(dialogueChoice);
                    return;
                }
            }
            
        }
        else { 
            gameObject.SetActive(false);
            return;
        }
    }


    public void ClearChoices() {
        foreach (Transform child in choiceContainer) Destroy(child.gameObject);
    }

    public void CreateChoiceButton(string choiceText, UnityEngine.Events.UnityAction onclick) {
        GameObject choiceButton = Instantiate(choiceButtonPrefab, choiceContainer);
        choiceButton.GetComponentInChildren<TMP_Text>().text = choiceText;
        choiceButton.GetComponent<Button>().onClick.AddListener(onclick);
    }



    void DisplayChoices(DialogueChoice choice) {
        for (int i = 0; i < choice.choices.Length; i++) { 
            int nextIndex = choice.nextDialogueIndexes[i];
            CreateChoiceButton(choice.choices[i], () => ChooseOption(nextIndex));
        }
    }

    void ChooseOption(int nextIndex) {
        index = nextIndex;
        ClearChoices();
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }
}

[System.Serializable]

public class DialogueChoice {
    public int dialogueIndex;
    public string[] choices;
    public int[] nextDialogueIndexes;
}