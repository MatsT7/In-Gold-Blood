using UnityEngine.UI;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class fade : MonoBehaviour
{
    float fade_time = 8;
    public Image fade_image;
    float time = 255;

    public GameObject notes_tip;

    void Update()
    {
        time = Mathf.Max(time -Time.deltaTime * (255 / fade_time), 0);
        fade_image.GetComponent<Image>().color = new Color32(0, 0, 0, (byte)time);
        
        if (Input.GetKey(KeyCode.Tab))
        {
            Destroy(notes_tip);
        }
    }
}
