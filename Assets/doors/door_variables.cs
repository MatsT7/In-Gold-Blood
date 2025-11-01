using UnityEngine;

public class door_variables : MonoBehaviour
{
    public float angle;
    public bool open;

    void Start()
    {
        angle = transform.eulerAngles.y;
    }
}
