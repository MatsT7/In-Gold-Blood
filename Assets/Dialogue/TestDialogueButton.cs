using UnityEngine;
using UnityEngine.UI;

public class TestDialogueButton : MonoBehaviour
{
    public DialogueNPC testNPC;       // assign in inspector
    private DialogueUI dialogueUI;    // automatically found

    void Start()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            print("space pressed");

            dialogueUI = FindFirstObjectByType<DialogueUI>();

            dialogueUI.StartDialogue(testNPC);
        }
    }
}
