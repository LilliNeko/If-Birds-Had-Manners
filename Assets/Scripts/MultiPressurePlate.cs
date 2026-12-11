using UnityEngine;

public class MultiPressurePlate : MonoBehaviour
{
    private Door door;
    [SerializeField] private PressurePlate[] plates;
    private bool doorIsOpen = false;

    private void Awake()
    {
        door = gameObject.GetComponent<Door>();
    }

    private void Update()
    {
        bool allPressed = true;

        foreach (PressurePlate plate in plates)
        {
            if (plate == null || !plate.IsPressed)
            {
                allPressed = false;
                break;
            }
        }

        // Only change the door state when necessary
        if (allPressed && !doorIsOpen)
        {
            door.Open();
            doorIsOpen = true;
        }
        else if (!allPressed && doorIsOpen)
        {
            door.Close();
            doorIsOpen = false;
        }
    }
}