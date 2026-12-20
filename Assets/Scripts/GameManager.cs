using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int score = 0;
    public int combo = 0;
    public int health = 5;

    public float stageDuration = 300f;
    private float remainingTime;
    private int judgedFoods = 0;

    public TMP_Text scoreText;
    public TMP_Text comboText;
    public TMP_Text healthText;
    public TMP_Text judgmentText;

    public TMP_Text timeText;
    public Slider progressBar;

    public GameObject resultPanel;
    public TMP_Text resultText;

    public bool IsGameOver { get; private set; }

    void Start()
    {
        Time.timeScale = 1f;
        remainingTime = stageDuration;
        resultPanel.SetActive(false);
        judgmentText.text = "";

        UpdateUI();
        UpdateTimer();
    }

    void Update()
    {
        if (IsGameOver) return;

        remainingTime -= Time.deltaTime;
        remainingTime = Mathf.Max(0, remainingTime);

        UpdateTimer();

        if (remainingTime <= 0)
            EndGame(true);
    }

    public void Perfect()
    {
        if (IsGameOver) return;

        score += 100;
        combo++;
        judgedFoods++;

        judgmentText.text = "PERFECT!";
        judgmentText.color = Color.green;
        UpdateUI();
    }

    public void Good()
    {
        if (IsGameOver) return;

        score += 50;
        judgedFoods++;

        judgmentText.text = "GOOD!";
        judgmentText.color = Color.yellow;
        UpdateUI();
    }

    public void Miss(bool missedFood = false)
    {
        if (IsGameOver) return;

        if (missedFood)
            judgedFoods++;

        combo = 0;
        health--;

        judgmentText.text = "MISS!";
        judgmentText.color = Color.red;
        UpdateUI();

        if (health <= 0)
            EndGame(false);
    }

    void UpdateUI()
    {
        scoreText.text = "SCORE " + score;
        comboText.text = combo + " COMBO";
        healthText.text = "HP " + health;
    }

    void UpdateTimer()
    {
        int seconds = Mathf.CeilToInt(remainingTime);

        timeText.text =
            $"{seconds / 60:00}:{seconds % 60:00}";

        progressBar.value =
            1f - remainingTime / stageDuration;
    }

    void EndGame(bool clear)
    {
        IsGameOver = true;

        float accuracy = judgedFoods > 0
            ? (float)score / (judgedFoods * 100)
            : 0f;

        string grade;

        if (!clear) grade = "F";
        else if (accuracy >= 1f) grade = "S";
        else if (accuracy >= 0.8f) grade = "A";
        else if (accuracy >= 0.6f) grade = "B";
        else grade = "C";

        string title = clear
            ? "STAGE CLEAR!" : "GAME OVER";

        resultText.text =
            title + "\n\nGRADE: " + grade
            + "\nSCORE: " + score
            + "\nACCURACY: " + (accuracy * 100).ToString("F0") + "%";

        resultPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Retry()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}