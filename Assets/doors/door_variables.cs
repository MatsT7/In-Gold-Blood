using UnityEngine;

public class door_variables : MonoBehaviour
{
    public bool open;
    public float base_angle;

    void Start()
    {
        base_angle = transform.eulerAngles.y;
    }
}
