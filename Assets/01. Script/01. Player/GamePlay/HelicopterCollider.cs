using UnityEngine;

namespace _02_Scripts.Player.GamePlay
{
    public class HelicopterCollider : MonoBehaviour
    {
        private void OnCollisionEnter(Collision collision)
        {
            Debug.Log($"충돌 발생: {collision.gameObject.name}");
            if (collision.gameObject.CompareTag("Ground") ||
                collision.gameObject.CompareTag("Obstacle"))
            {
                Debug.Log("game Over");
            }
        }
    }
}
