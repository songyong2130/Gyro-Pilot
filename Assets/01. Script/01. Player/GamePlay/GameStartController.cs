
using System.Collections;
using _02_Scripts.Util;
using TMPro;
using UnityEngine;
namespace _02_Scripts.Player.GamePlay {
    public class GameStartController : MonoBehaviour
    {
        [SerializeField] private TMP_Text countdownText;
        [SerializeField] private GameTimer gameTimer;

        [SerializeField] private int countdownSeconds = 3;

        private void Start()
        {
            Time.timeScale = 0f;
            gameTimer.enabled = false;
            StartCoroutine(StartCountdown());
        }

        private IEnumerator StartCountdown()
        {
            for (int i = countdownSeconds; i > 0; i--)
            {
                countdownText.text = i.ToString();
                yield return new WaitForSecondsRealtime(1f);
            }

            countdownText.text = "START!";
            yield return new WaitForSecondsRealtime(0.5f);

            countdownText.gameObject.SetActive(false);

            Time.timeScale = 1f;

            gameTimer.enabled = true;
            gameTimer.StartTimer();
        }
    }
}