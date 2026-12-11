using UnityEngine;

public class BarrierInteraction : MonoBehaviour
{
    private Transform originalParent = null;
    private Vector3 originalPosition = Vector3.zero;
    private Quaternion originalRotation = Quaternion.identity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalRotation = transform.rotation;
        originalPosition = transform.position;
        originalParent = transform.parent;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void ReturnToOriginalPosition()
    {
        if (transform.parent != originalParent)
        {
            PickUp pickUp = GetComponent<PickUp>();
            pickUp.Drop();
        }
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb is not null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        transform.position = originalPosition;
        transform.rotation = originalRotation;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Barrier"))
        {
            ReturnToOriginalPosition();
        }
    }
}
