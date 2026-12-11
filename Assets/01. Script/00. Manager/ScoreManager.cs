using _02_Scripts.UI;
using UnityEngine;

namespace _02_Scripts.Manager {
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }
        [SerializeField] private ScoreUI scoreUI;
        private int score;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }
        private void Start()
        {
            scoreUI.UpdateScoreUI(score);
        }
        public void AddScore(int amount)
        {
            score += amount;
            scoreUI.UpdateScoreUI(score);
        }
        public int GetScore()
        {
            return score;
        }
            
    }
}