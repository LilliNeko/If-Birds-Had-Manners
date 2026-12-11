using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public void Die()
    {
        FindAnyObjectByType<GameManager>().RestartLevel();
    }
}
