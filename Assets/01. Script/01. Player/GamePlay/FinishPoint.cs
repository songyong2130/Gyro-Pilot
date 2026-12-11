
using _02_Scripts.UI;
using UnityEngine;

public class FinishPoint : MonoBehaviour
{
    [SerializeField] private ClearUI gameClearUI;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        gameClearUI.GameClear();
    }
}
