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

    public Image dishImage;
    public TMP_Text dishNameText;

    public Sprite saladSprite;
    public Sprite failedSprite;

    [Header("Sound Effects")]
    public AudioSource sfxSource;
    public AudioClip perfectSound;
    public AudioClip goodSound;
    public AudioClip missSound;
    public AudioClip damageSound;
    public AudioSource bgmSource;

    [Header("Difficulty")]
    public float maxSpeedMultiplier = 1.8f;

    public static float SpeedMultiplier { get; private set; } = 1f;

    void Awake()
    {
        SpeedMultiplier = 1f;
    }
    public void Whiff()
    {
        if (IsGameOver) return;

        judgmentText.text = "MISS!";
        judgmentText.color = Color.red;

        sfxSource.PlayOneShot(missSound);
        Debug.Log("헛스윙: " + missSound.name);
    }

    void ShowDish(string grade)
    {
        dishImage.sprite = saladSprite;
        dishImage.color = Color.white;

        switch (grade)
        {
            case "S":
                dishNameText.text = "Perfect Salad";
                break;

            case "A":
                dishNameText.text = "Delicious Salad";
                break;

            case "B":
                dishNameText.text = "Messy Salad";
                dishImage.color = new Color(0.8f, 0.8f, 0.6f);
                break;

            default:
                dishNameText.text = "eww;";
                dishImage.sprite = failedSprite;
                break;
        }
    }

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

        // 게임 진행률에 따라 속도 증가
        float progress =
            1f - remainingTime / Mathf.Max(0.01f, stageDuration);

        SpeedMultiplier = Mathf.Lerp(
            1f,
            maxSpeedMultiplier,
            Mathf.Clamp01(progress)
        );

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
        sfxSource.PlayOneShot(perfectSound);
        UpdateUI();
    }

    public void Good()
    {
        if (IsGameOver) return;

        score += 50;
        judgedFoods++;

        judgmentText.text = "GOOD!";
        judgmentText.color = Color.yellow;
        sfxSource.PlayOneShot(goodSound);
        UpdateUI();
    }

    public void Miss(bool missedFood = false)
    {
        if (IsGameOver) return;

        if (missedFood)
            judgedFoods++;

        combo = 0;
        health--;

        judgmentText.text = "DAMAGE!";
        judgmentText.color = Color.red;
        sfxSource.PlayOneShot(damageSound);
        UpdateUI();

        if (health <= 0)
            EndGame(false);
        Debug.Log("피격: " + damageSound.name);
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
        if (bgmSource != null)
            bgmSource.Stop();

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

        ShowDish(grade);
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