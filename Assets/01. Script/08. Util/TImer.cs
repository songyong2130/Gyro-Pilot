using TMPro;
using UnityEngine;
namespace _02_Scripts.Util {
    public class GameTimer : MonoBehaviour
    {
        [SerializeField] private TMP_Text timerText;
        private float elapsedTime;
        private float updateInterval = 0.1f;
        private float nextUpdateTime;

        private bool isRunning;

        private void Start()
        {
            StartTimer();
        }

        private void Update()
        {
            if (!isRunning) return;

            elapsedTime += Time.deltaTime;

            if (Time.time < nextUpdateTime) return;

            nextUpdateTime = Time.time + updateInterval;
            UpdateTimerUI();
        }

        private void UpdateTimerUI()
        {
            int minutes = Mathf.FloorToInt(elapsedTime / 60f);
            int seconds = Mathf.FloorToInt(elapsedTime % 60f);

            timerText.text = $"{minutes:00}:{seconds:00}";
        }

        public void StartTimer()
        {
            isRunning = true;
            nextUpdateTime = 0f;
        }

        public void StopTimer()
        {
            isRunning = false;
            UpdateTimerUI();
        }

        public void ResetTimer()
        {
            elapsedTime = 0f;
            nextUpdateTime = 0f;
            UpdateTimerUI();
        }

        public float GetElapsedTime()
        {
            return elapsedTime;
        }
    }
}