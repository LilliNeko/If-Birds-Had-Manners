using System.Collections.Generic;
using UnityEngine;

public class Win : MonoBehaviour
{
    private HashSet<GameObject> objectsInside = new HashSet<GameObject>();
    [SerializeField] private GameObject WinScreen = null;

    private void Update()
    {
        if (objectsInside.Count > 1)
        {
            WinScreen.SetActive(true);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameObject obj = GetObject(other);

            if (obj != null)
            {
                objectsInside.Add(obj);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameObject obj = GetObject(other);

            if (obj != null)
            {
                objectsInside.Remove(obj);
            }
        }
    }

    private GameObject GetObject(Collider other)
    {
        return other.gameObject;
    }
}
