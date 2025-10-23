using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    private int score = 0;
    private float multiplier = 1.0f;
    private float multiplierStep = 0.1f; // +10% a cada acerto
    private float maxMultiplier = 5.0f;  // limite opcional (ex: 5x)

    private int FinalScore;

    [Header("Placar UI")] 
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text multiplierText; // opcional, para mostrar o combo

    void Awake()
    {
        // Garante que só exista um ScoreManager
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Persiste entre cenas
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddPoints(int basePoints)
    {
        int gainedPoints = Mathf.RoundToInt(basePoints * multiplier);
        score += gainedPoints;

        // aumenta o multiplicador
        multiplier = Mathf.Min(multiplier + multiplierStep, maxMultiplier);

        UpdateUI();
    }

    public void ResetCombo()
    {
        multiplier = 1.0f;
        UpdateUI();
    }

    public void ResetScore()
    {
        score = 0;
        multiplier = 1.0f;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score}";

        if (multiplierText != null)
            multiplierText.text = $"x{multiplier:F1}";
    }

    public int getScore() {return score;}

    public void getScoreInfo(){
        Debug.Log(score);
        Debug.Log(maxMultiplier);
        Debug.Log(multiplier);
        Debug.Log(multiplierStep);
        
    }
    
    public void setFinalScore(){
        FinalScore = score;
    }

    public int getFinalScore(){
        return FinalScore;
    }
}

