
using _02_Scripts.Util;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _02_Scripts.UI {
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameTimer gameTimer;

        private bool isGameOver;

        private void Start()
        {
            gameOverPanel.SetActive(false);
        }

        public void GameOver()
        {
            if (isGameOver) return;

            isGameOver = true;

            gameTimer.StopTimer();
            gameOverPanel.SetActive(true);

            Time.timeScale = 0f;
        }

        public void Restart()
        {
            Time.timeScale = 1f;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }

        public void Quit()
        {
            Time.timeScale = 1f;
            Application.Quit();
        }
    }
}