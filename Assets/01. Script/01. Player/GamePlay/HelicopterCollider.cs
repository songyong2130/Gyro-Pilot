using UnityEngine;

public class HelicopterCollider : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Ground") ||
            other.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("game Over");
        }
    }
}
