using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int leftScore = 0;
    public int rightScore = 0;

    public TextMeshProUGUI scoreText;

    void Start()
    {
        UpdateScoreUI();
    }

    public void LeftScored()
    {
        leftScore++;
        UpdateScoreUI();
    }

    public void RightScored()
    {
        rightScore++;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        scoreText.text = leftScore + " : " + rightScore;
    }
}

