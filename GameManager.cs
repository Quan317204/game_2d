using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // === SINGLETON PATTERN ===
    public static GameManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    [Header("Score System")]
    private int score = 0;
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Player HP UI")]
    [SerializeField] private Slider hpSlider;
    [SerializeField] private TextMeshProUGUI hpText;

    [Header("Game State UI")]
    [SerializeField] private GameObject gameOverUi;
    [SerializeField] private GameObject victoryUi; // Đã thêm biến khai báo Victory UI
    private bool isGameOver = false;

    void Start()
    {
        score = 0;
        UpdateScoreDisplay();

        if (gameOverUi != null)
        {
            gameOverUi.SetActive(false);
        }
        
        // Đảm bảo VictoryUI tắt khi mới vào game
        if (victoryUi != null)
        {
            victoryUi.SetActive(false);
        }
        
        Time.timeScale = 1f; 
    }

    public void AddScore(int points)
    {
        if (isGameOver) return;
        score += points;
        UpdateScoreDisplay();
    }

    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text =  score.ToString();
        }
    }

    public void UpdateHPDisplay(int currentHP, int maxHP)
    {
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHP;
            hpSlider.value = currentHP;
        }

        if (hpText != null)
        {
            hpText.text = currentHP + " / " + maxHP;
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;
        
        isGameOver = true;
        Time.timeScale = 0f; 

        if (gameOverUi != null)
        {
            gameOverUi.SetActive(true);
        }
    }

    // --- HÀM VICTORY ĐÃ ĐƯỢC THÊM VÀO ĐÂY ---
    public void Victory()
    {
        if (isGameOver) return;
        
        isGameOver = true;
        Time.timeScale = 0f; 

        if (victoryUi != null)
        {
            victoryUi.SetActive(true);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}