using TMPro;
using UnityEngine;

namespace _02_Scripts.UI {
    public class ScoreUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text scoreText;

        public void UpdateScoreUI(int score)
        {
            scoreText.text = $"SCORE: {score}";
        }
    }
}