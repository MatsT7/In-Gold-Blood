using Unity.VisualScripting;
using UnityEngine;

public class doors : MonoBehaviour
{

    float min_distance = 2.5f;
    public GameObject player;
    public GameObject door_prompt;

    void Start()
    {

    }
    
    float distance_to_door(Transform door)
    {
        return Vector3.Distance(player.transform.position, door.transform.position);
    }

    void Update()
    {
        Transform nearest_door = null;

        foreach (Transform child in transform) //get nearest door which is also in range
        {
            //check if door is within range, then if there's no closest door or the door is closer than the previous closest door -> set new closest
            if (distance_to_door(child) <= min_distance && (nearest_door == null || distance_to_door(child) < distance_to_door(nearest_door)))
            {
                nearest_door = child;
            }
        }

        if (nearest_door) //found nearest door in range
        {
            //set "open door" text to door location
            door_prompt.transform.position = nearest_door.transform.position;
            door_prompt.transform.LookAt(player.transform.position);

            //interact with door function here
            if (Input.GetKeyDown(KeyCode.E))
            {
                print("Interaction with " + nearest_door.ToString());
            }
        }
        else //not near a door, remove "open door" text
        {
            door_prompt.transform.position = new Vector3(0, -100, 0);
        }
    }
}
