using _02_Scripts.Manager;
using UnityEngine;

public class RingTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {

        if(!other.CompareTag("Player")) return;
        ScoreManager.Instance.AddScore(1);
        Destroy(gameObject);
    }
}
