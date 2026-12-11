using _02_Scripts.UI;
using UnityEngine;

namespace _02_Scripts.Player.GamePlay
{
    public class HelicopterCollider : MonoBehaviour
    {
        [SerializeField] private GameOverUI UI;
        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Ground") ||
                collision.gameObject.CompareTag("Obstacle"))
            {
                UI.GameOver();
            }
        }
    }
}
