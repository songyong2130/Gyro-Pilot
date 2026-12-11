using _02_Scripts.Manager;
using _02_Scripts.Util;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace _02_Scripts.UI {
    public class ClearUI : MonoBehaviour
    {
        [SerializeField] private GameObject clearPanel;
        [SerializeField] private TMP_Text finalScoreText;
        [SerializeField] private TMP_Text clearTimeText;

        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private GameTimer gameTimer;

        private bool isCleared;

        private void Start()
        {
            clearPanel.SetActive(false);
        }

        public void GameClear()
        {
            if (isCleared) return;

            isCleared = true;

            gameTimer.StopTimer();
            clearPanel.SetActive(true);

            int score = scoreManager.GetScore();
            float time = gameTimer.GetElapsedTime();

            finalScoreText.text = $"SCORE : {score}";
            clearTimeText.text = $"TIME : {FormatTime(time)}";

            Time.timeScale = 0f;
        }

        private string FormatTime(float time)
        {
            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);

            return $"{minutes:00}:{seconds:00}";
        }

        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void Quit()
        {
            Time.timeScale = 1f;
            Application.Quit();
        }
    }
}