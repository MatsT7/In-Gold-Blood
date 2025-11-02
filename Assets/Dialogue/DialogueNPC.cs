using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueLine
{
    public string question;
    [TextArea(2, 4)]
    public List<string> answers = new List<string>(); // multi-line answers
}

[System.Serializable]
public class RoundDialogue
{
    public int round = 1;
    public List<DialogueLine> dialogue = new List<DialogueLine>();
}

public class DialogueNPC : MonoBehaviour
{
    public string npcName = "NPC";

    public List<RoundDialogue> rounds = new List<RoundDialogue>();

    [HideInInspector] public bool talkedThisRound = false;

    // Returns the dialogue lines for the current round
    public List<DialogueLine> GetCurrentRoundDialogue()
    {
        RoundDialogue roundData = rounds.Find(r => r.round == RoundManager.Instance.currentRound);
        if (roundData != null)
            return roundData.dialogue;
        return new List<DialogueLine>();
    }
}
