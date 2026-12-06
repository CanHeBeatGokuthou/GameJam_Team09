using UnityEngine;

public class NPCReplacer : MonoBehaviour
{
    public GameObject Scientist1;
    public GameObject Scientist2;
    public GameObject Mafia1;
    public GameObject Mafia2;
    public GameObject OldMan1;
    public GameObject OldMan2;
    private bool ScientistReplaced = false;
    private bool MafiaReplaced = false;
    private bool OldManReplaced = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Scientist.secondDialogueAvailable && !ScientistReplaced)
        {
            Scientist1.SetActive(false);
            Scientist2.SetActive(true);
            Scientist.dialogueExhausted = false;
            ScientistReplaced = true;
        }
        if (Mafia.secondDialogueAvailable && !MafiaReplaced)
        {
            Mafia1.SetActive(false);
            Mafia2.SetActive(true);
            Mafia.dialogueExhausted = false;
            MafiaReplaced = true;
        }
        if (OldMan.secondDialogueAvailable && !OldManReplaced) { 
            OldMan1.SetActive(false);
            OldMan2.SetActive(true);
            OldMan.dialogueExhausted = false;
            OldManReplaced = true;
        }
    }
}
