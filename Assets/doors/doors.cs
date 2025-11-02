
using Unity.Mathematics;
using UnityEngine;

public class doors : MonoBehaviour
{

    float min_distance = 2.5f;
    float door_speed = 3;

    public GameObject player;
    public GameObject door_prompt;

    void Start(){}
    float distance_to_door(Transform door) { return Vector3.Distance(player.transform.position, door.GetChild(0).transform.position); }
    float lerp(float a, float b, float t){ return a + (b - a) * t; }

    void Update()
    {
        Transform nearest_door = null;

        foreach (Transform child in transform) //get nearest door which is also in range
        {
            //smoothly open and close doors
            int angle = 0;
            if (child.GetComponent<door_variables>().open){ angle = 90; }
            child.transform.rotation = Quaternion.Euler(0, lerp(child.transform.eulerAngles.y, child.GetComponent<door_variables>().base_angle + angle, door_speed * Time.deltaTime), 0);
            print(lerp(child.transform.eulerAngles.y, child.GetComponent<door_variables>().base_angle + angle, door_speed * Time.deltaTime));
            //check if door is within range, then if there's no closest door or the door is closer than the previous closest door -> set new closest
            if (distance_to_door(child) <= min_distance && (nearest_door == null || distance_to_door(child) < distance_to_door(nearest_door)))
            {
                nearest_door = child;
            }
        }

        if (nearest_door) //found nearest door in range
        {
            //set "open door" text to door location
            door_prompt.transform.position = nearest_door.GetChild(0).transform.position;
            door_prompt.transform.LookAt(door_prompt.transform.position - player.transform.position + door_prompt.transform.position);

            //interact with door function here
            if (Input.GetKeyDown(KeyCode.E))
            {
                print("Interaction with " + nearest_door.ToString());

                if (nearest_door.GetComponent<door_variables>().open)
                {
                    nearest_door.GetComponent<door_variables>().open = false;
                }
                else
                {
                    nearest_door.GetComponent<door_variables>().open = true;
                }
            }
        }
        else //not near a door, remove "open door" text
        {
            door_prompt.transform.position = new Vector3(0, -100, 0);
        }
    }
}
