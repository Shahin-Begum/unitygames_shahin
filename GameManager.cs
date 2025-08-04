using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    // Singleton instance
    public static GameManager Instance;

    [Header("Game Settings")]
    public int targetScore = 3;
    public int lives = 3;
    public float levelTime = 15f;
    private int score = 0;
    private float timer;

    [Header("Ball Settings")]
    public GameObject ballPrefab;
    public Color[] colors = { Color.red, Color.yellow, Color.blue, Color.green };
    public string[] colorNames = { "RED", "YELLOW", "BLUE", "GREEN" };
    public float spawnRate = 1f;
    private int currentTargetIndex;

    [Header("UI References")]
    public TMP_Text targetText;
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text livesText;
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Audio Settings")]
    public AudioClip correctTapSound;
    public AudioClip wrongTapSound;
    public AudioClip winSound;
    public AudioClip loseSound;
    public AudioClip backgroundMusic;
    private AudioSource audioSource;

    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Initialize components
        audioSource = gameObject.AddComponent<AudioSource>();
        InitializeGame();
    }

    void InitializeGame()
    {
        // Reset game state
        score = 0;
        timer = levelTime;

        // Update UI
        scoreText.text = $"Score: {score}/{targetScore}";
        livesText.text = $"Lives: {lives}";
        timerText.text = $"Time: {Mathf.Round(timer)}";

        // Hide panels
        winPanel.SetActive(false);
        losePanel.SetActive(false);

        // Start game elements
        SetRandomTarget();
        PlayBackgroundMusic();
        InvokeRepeating("SpawnBall", 0f, spawnRate);
    }

    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            timerText.text = $"Time: {Mathf.Round(timer)}";

            if (timer <= 0)
            {
                CheckGameEnd();
            }
        }
    }

    void SpawnBall()
    {
        Vector2 spawnPos = new Vector2(Random.Range(-2f, 2f), 5f);
        GameObject ball = Instantiate(ballPrefab, spawnPos, Quaternion.identity);

        int randomIndex = Random.Range(0, colors.Length);
        ball.GetComponent<SpriteRenderer>().color = colors[randomIndex];

        Ball ballScript = ball.GetComponent<Ball>();
        ballScript.colorIndex = randomIndex;
    }

    public void HandleBallTap(int colorIndex)
    {
        if (colorIndex == currentTargetIndex)
        {
            // Correct tap
            score++;
            scoreText.text = $"Score: {score}/{targetScore}";
            PlaySound(correctTapSound);

            if (score >= targetScore)
            {
                PlaySound(winSound);
                WinGame();
            }
            else
            {
                SetRandomTarget();
            }
        }
        else
        {
            // Wrong tap
            lives--;
            livesText.text = $"Lives: {lives}";
            PlaySound(wrongTapSound);

            if (lives <= 0)
            {
                PlaySound(loseSound);
                LoseGame();
            }
        }
    }

    void SetRandomTarget()
    {
        currentTargetIndex = Random.Range(0, colors.Length);
        targetText.text = $"TAP: {colorNames[currentTargetIndex]}";
    }

    void PlayBackgroundMusic()
    {
        audioSource.clip = backgroundMusic;
        audioSource.loop = true;
        audioSource.Play();
    }

    void PlaySound(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }

    void CheckGameEnd()
    {
        if (score >= targetScore)
        {
            WinGame();
        }
        else
        {
            LoseGame();
        }
    }

    void WinGame()
    {
        winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    void LoseGame()
    {
        losePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Button functions
    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}