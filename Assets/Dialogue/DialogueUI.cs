using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class DialogueUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;
    public TMP_Text npcNameText;
    public TMP_Text answerText;

    [Header("Question Buttons")]
    public GameObject questionPanel;
    public Transform buttonParent;
    public GameObject buttonPrefab;

    [Header("Typing Settings")]
    public float typeSpeed = 0.03f;

    private DialogueNPC currentNPC;
    private bool showingAnswer = false;
    private bool isTyping = false;

    private List<string> currentAnswers;
    private int currentLineIndex = 0;
    private Coroutine typingCoroutine;

    void Start()
    {
        dialoguePanel.SetActive(false);
    }

    void Update()
    {
        if (!dialoguePanel.activeSelf) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            EndDialogue();
            return;
        }

        if (!showingAnswer) return;

        // Skip typing
        if (isTyping && Input.anyKeyDown)
        {
            SkipTyping();
            return;
        }

        // Advance line
        if (!isTyping && Input.anyKeyDown)
        {
            AdvanceLine();
        }
    }

    public void StartDialogue(DialogueNPC npc)
    {
        currentNPC = npc;
        dialoguePanel.SetActive(true);
        npcNameText.text = npc.npcName;
        answerText.text = "";

        // Mark NPC as talked
        currentNPC.talkedThisRound = true;

        ShowQuestions();
        GenerateButtons();
    }

    private void GenerateButtons()
    {
        foreach (Transform child in buttonParent)
            Destroy(child.gameObject);

        var dialogueLines = currentNPC.GetCurrentRoundDialogue();

        foreach (var line in dialogueLines)
        {
            GameObject btnObj = Instantiate(buttonPrefab, buttonParent);

            TMP_Text tmpText = btnObj.GetComponentInChildren<TMP_Text>();
            if (tmpText != null)
                tmpText.text = line.question;

            List<string> answersCopy = new List<string>(line.answers);
            btnObj.GetComponent<Button>().onClick.AddListener(() =>
            {
                ShowAnswer(answersCopy);
            });
        }
    }

    private void ShowAnswer(List<string> answers)
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        questionPanel.SetActive(false);
        currentAnswers = answers;
        currentLineIndex = 0;
        showingAnswer = true;

        DisplayCurrentLine();
    }

    private void DisplayCurrentLine()
    {
        string line = currentAnswers[currentLineIndex];
        answerText.text = "";

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText(line));
    }

    IEnumerator TypeText(string text)
    {
        isTyping = true;
        answerText.text = "";

        foreach (char c in text)
        {
            answerText.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }

        isTyping = false;
        typingCoroutine = null;
    }

    private void SkipTyping()
    {
        StopCoroutine(typingCoroutine);
        answerText.text = currentAnswers[currentLineIndex];
        isTyping = false;
        typingCoroutine = null;
    }

    private void AdvanceLine()
    {
        currentLineIndex++;

        if (currentLineIndex >= currentAnswers.Count)
        {
            ShowQuestions();

            // Check if all NPCs finished for this round
            RoundManager.Instance.CheckRoundCompletion();

            return;
        }

        DisplayCurrentLine();
    }

    private void ShowQuestions()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        questionPanel.SetActive(true);
        answerText.text = "";
        showingAnswer = false;
        isTyping = false;
    }

    public void EndDialogue()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        dialoguePanel.SetActive(false);
        currentNPC = null;
        answerText.text = "";
        showingAnswer = false;
        isTyping = false;
    }
}
