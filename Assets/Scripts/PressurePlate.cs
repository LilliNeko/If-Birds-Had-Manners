using System.Collections.Generic;
using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    private HashSet<GameObject> objectsOnPlate = new HashSet<GameObject>();

    public bool IsPressed => objectsOnPlate.Count > 0;

    private void OnTriggerEnter(Collider other)
    {
        GameObject obj = GetObject(other);

        if (obj != null)
        {
            objectsOnPlate.Add(obj);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        GameObject obj = GetObject(other);

        if (obj != null)
        {
            objectsOnPlate.Remove(obj);
        }
    }

    private GameObject GetObject(Collider other)
    {
        return other.gameObject;
    }
}
