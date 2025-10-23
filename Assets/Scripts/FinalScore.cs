using UnityEngine;
using TMPro;

public class FinalScore : MonoBehaviour
{
    public TMP_Text scoreText;

    void Start()
    {
        int finalScore = ScoreManager.Instance.getFinalScore();
        scoreText.text = $"Score final: {finalScore}";
    }
}