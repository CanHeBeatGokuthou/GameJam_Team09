using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public bool[] endLines;
    public int[] trustGain;
    public float textSpeed;
    public Transform choiceContainer;
    public GameObject choiceButtonPrefab;
    public DialogueChoice[] choices;
    public GameObject DialogueBox;
    public string Person;
    private static Dialogue activeDialogue;
    [SerializeField] private SoundSystem _soundSystem;


    private int trust;
    private int index;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void OnMouseDown()
    {
        Debug.Log("A");
        if (DialogueBox.activeInHierarchy) return;
        _soundSystem?.Play();
        if (Person == "Scientist")
            if (Scientist.dialogueExhausted)
            {
                _soundSystem?.Play();
                return;
            }
            else if (Person == "Singer") if (Singer.dialogueExhausted) { return; }
            else if (Person == "OldMan") if (OldMan.dialogueExhausted) { return; }
            else if (Person == "Mafia") if (Mafia.dialogueExhausted) { return; }
            else if (Person == "Drunk") if (Drunk.dialogueExhausted) { return; }
            else Debug.Log("No such person found! Please check your spelling! (Trust unchanged)");
        DialogueBox.SetActive(true);
        activeDialogue = this;
        StartDialogue();
    }
    void Start()
    {
        textComponent.text = string.Empty;
    }

    // Update is called once per frame
    void Update()
    {
        if (activeDialogue != this) return;

        if (Mouse.current.leftButton.wasPressedThisFrame && DialogueBox.activeInHierarchy)
        {
            if (choiceContainer.childCount > 0) return;

            if (textComponent.text == lines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = lines[index];
            }
        }
    }

    void StartDialogue()
    {
        index = 0;
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        textComponent.text = string.Empty;
        foreach (char c in lines[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine()
    {
        ClearChoices();
        if (!endLines[index])
        {
            index++;
            if (trustGain[index] != 0)
            {
                //this won't be pretty
                if (Person == "Scientist") Scientist.trust += trustGain[index];
                else if (Person == "Singer") Singer.trust += trustGain[index];
                else if (Person == "OldMan") OldMan.trust += trustGain[index];
                else if (Person == "Mafia") Mafia.trust += trustGain[index];
                else if (Person == "Drunk") Drunk.trust += trustGain[index];
                else Debug.Log("No such person found! Please check your spelling! (Trust unchanged)");
            }

            StopAllCoroutines();
            StartCoroutine(TypeLine());

            CheckForChoices();
        }
        else
        {
            //Exit the dialogue box
            DialogueBox.SetActive(false);
            if (Person == "Scientist") Scientist.dialogueExhausted = true;
            else if (Person == "Singer") Singer.dialogueExhausted = true;
            else if (Person == "OldMan") OldMan.dialogueExhausted = true;
            else if (Person == "Mafia")
            {
                Mafia.dialogueExhausted = true;
                OldMan.secondDialogueAvailable = true;
                Scientist.secondDialogueAvailable = true;
            }
            else if (Person == "Drunk") Drunk.dialogueExhausted = true;
            else Debug.Log("No such person found! Please check your spelling! (Trust unchanged)");

            if (OldMan.dialogueExhausted && Drunk.dialogueExhausted) Mafia.secondDialogueAvailable = true;
            return;
        }
    }


    public void ClearChoices()
    {
        foreach (Transform child in choiceContainer) Destroy(child.gameObject);
    }

    public void CreateChoiceButton(string choiceText, UnityEngine.Events.UnityAction onclick)
    {
        GameObject choiceButton = Instantiate(choiceButtonPrefab, choiceContainer);
        choiceButton.GetComponentInChildren<TMP_Text>().text = choiceText;
        choiceButton.GetComponent<Button>().onClick.AddListener(onclick);
    }



    void DisplayChoices(DialogueChoice choice)
    {
        //neither will this be pretty
        if (Person == "Scientist") trust = Scientist.trust;
        else if (Person == "Singer") trust = Singer.trust;
        else if (Person == "OldMan") trust = OldMan.trust;
        else if (Person == "Mafia") trust = Mafia.trust;
        else if (Person == "Drunk") trust = Drunk.trust;

        for (int i = 0; i < choice.choices.Length; i++)
        {
            int nextIndex = choice.nextDialogueIndexes[i];
            if ((choice.requirements[i] <= trust) || (choice.requirements[i] == 0)) CreateChoiceButton(choice.choices[i], () => ChooseOption(nextIndex));
        }
    }

    void CheckForChoices()
    {
        foreach (DialogueChoice dialogueChoice in choices)
        {
            foreach (int i in dialogueChoice.dialogueIndexes)
            {
                if (index == i)
                {
                    DisplayChoices(dialogueChoice);
                    return;
                }
            }
        }
    }

    void ChooseOption(int nextIndex)
    {
        index = nextIndex;
        if (trustGain[index] != 0)
        {
            if (Person == "Scientist") Scientist.trust += trustGain[index];
            else if (Person == "Singer") Singer.trust += trustGain[index];
            else if (Person == "OldMan") OldMan.trust += trustGain[index];
            else if (Person == "Mafia") Mafia.trust += trustGain[index];
            else if (Person == "Drunk") Drunk.trust += trustGain[index];
            else Debug.Log("No such person found! Please check your spelling! (Trust unchanged)");
        }
        ClearChoices();
        StopAllCoroutines();
        StartCoroutine(TypeLine());

        CheckForChoices();
    }
}


[System.Serializable]

public class DialogueChoice
{
    public int[] dialogueIndexes;
    public string[] choices;
    public int[] nextDialogueIndexes;
    public int[] requirements;
}