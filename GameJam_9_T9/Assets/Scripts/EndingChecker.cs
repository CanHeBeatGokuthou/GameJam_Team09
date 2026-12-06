using UnityEngine;

public class EndingChecker : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private int totalSilent = 0;
    private bool done = false;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!done &&
            Scientist.dialogueExhausted && Scientist.secondDialogueAvailable &&
            Mafia.dialogueExhausted && Mafia.secondDialogueAvailable &&
            OldMan.dialogueExhausted && OldMan.secondDialogueAvailable &&
            Drunk.dialogueExhausted &&
            Singer.dialogueExhausted
            ) {

            if (Singer.trust >= Singer.requiredTrust) totalSilent++;
            if (Scientist.trust >= Scientist.requiredTrust) totalSilent++;
            if (Drunk.trust >= Drunk.requiredTrust) totalSilent++;
            if (OldMan.trust >= OldMan.requiredTrust) totalSilent++;
            if (Mafia.trust >= Mafia.requiredTrust) totalSilent++;


            if (totalSilent == 5)
            { //Good ending
            }
            else if (totalSilent >= 3)
            { //Runaway ending
            }
            else { //Deathrow ending
            }
            done = true;
        }
    }
}
