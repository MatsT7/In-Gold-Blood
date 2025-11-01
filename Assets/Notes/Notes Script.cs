using UnityEngine;
using TMPro;
using System;

public class NotesScript : MonoBehaviour
{

    public float note_speed = 4;
    string written_text;
    public bool writing = false;
    public GameObject notes;
    public TextMeshPro text;


    void Start()
    {
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            writing = writing == false;
        }

        Vector3 new_position = transform.position + transform.forward + transform.up * -1.5f;

        if (writing)
        {
            new_position = transform.position + transform.forward;

            if (Input.GetKeyDown(KeyCode.Backspace))
            {
                written_text = written_text.Substring(0, Mathf.Max(written_text.Length - 1, 0)); //Backspace
            }
            else if (Input.GetKeyDown(KeyCode.Return))
            {
                written_text = written_text + "<br>"; //New line
            }
            else if (Input.GetKey(KeyCode.Backspace) == false)
            {
                written_text = written_text + Input.inputString; //Type to notes
            }
            
            text.SetText(written_text + "|"); //Set new notes
        }

        notes.transform.position = Vector3.Lerp(notes.transform.position, new_position, note_speed * Time.deltaTime); //Lerp notes to new location in players view

    }
}
