using UnityEngine;
using TMPro;

public class RoundManager : MonoBehaviour
{
    public static RoundManager Instance;

    [Header("Round Settings")]
    public int currentRound = 1;
    public int maxRounds = 3;

    [Header("NPCs")]
    public DialogueNPC[] allNPCs;

    [Header("UI")]
    public GameObject roundMessagePanel;
    public TMP_Text roundMessageText;
    public float roundMessageDuration = 2f;

    private void Awake()
    {
        if (Instance != null) Destroy(Instance.gameObject);
        Instance = this;
        if (roundMessagePanel != null)
            roundMessagePanel.SetActive(false);
    }

    // Called after finishing dialogue with an NPC
    public void CheckRoundCompletion()
    {
        foreach (var npc in allNPCs)
        {
            if (!npc.talkedThisRound)
                return; // some NPCs still left
        }

        AdvanceRound();
    }

    private void AdvanceRound()
    {
        if (currentRound >= maxRounds) return;

        currentRound++;
        // Reset all NPCs
        foreach (var npc in allNPCs)
            npc.talkedThisRound = false;

        if (roundMessagePanel != null && roundMessageText != null)
            StartCoroutine(ShowRoundMessage("Round " + currentRound + " started!"));
    }

    private System.Collections.IEnumerator ShowRoundMessage(string message)
    {
        roundMessageText.text = message;
        roundMessagePanel.SetActive(true);

        yield return new WaitForSeconds(roundMessageDuration);

        roundMessagePanel.SetActive(false);
    }
}
