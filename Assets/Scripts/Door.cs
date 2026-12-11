using UnityEngine;
using System.Collections;

public class Door : MonoBehaviour
{
    [SerializeField] private Vector3 slideDirection = Vector3.zero;
    [SerializeField] private float slideDuration = 1f;

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private Coroutine slideCoroutine;

    private void Start()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + slideDirection;
    }

    public void Open()
    {
        MoveDoor(openPosition);
    }

    public void Close()
    {
        MoveDoor(closedPosition);
    }

    private void MoveDoor(Vector3 targetPosition)
    {
        if (slideCoroutine != null)
            StopCoroutine(slideCoroutine);

        slideCoroutine = StartCoroutine(SlideDoor(targetPosition));
    }

    private IEnumerator SlideDoor(Vector3 targetPosition)
    {
        float elapsed = 0f;
        Vector3 startPosition = transform.position;

        while (elapsed < slideDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(0f, 1f, elapsed / slideDuration);

            transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                t
            );

            yield return null;
        }

        transform.position = targetPosition;
        slideCoroutine = null;
    }
}
