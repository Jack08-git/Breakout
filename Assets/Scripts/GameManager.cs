
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score = 0;
    public int bricksRemaining;

    public TextMeshProUGUI ScoreText;
    public TextMeshProUGUI LivesText;
    public TextMeshProUGUI GameOverText;

    public int level = 1;
    public float ballSpeed = 5f;
    public int lives = 3;

    public GameObject RestartButton;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindUI();
    }

    private void Start()
    {
        FindUI();
    }

    private void FindUI()
    {
        GameObject scoreObject = GameObject.Find("Score");
        GameObject livesObject = GameObject.Find("Lives");
        GameObject gameOverObject = GameObject.Find("GameOver");
        GameObject restartObject = GameObject.Find("RestartButton");

        Debug.Log("Finding UI...");

        ScoreText = scoreObject != null ?
            scoreObject.GetComponent<TextMeshProUGUI>() : null;

        LivesText = livesObject != null ?
            livesObject.GetComponent<TextMeshProUGUI>() : null;

        GameOverText = gameOverObject != null ?
            gameOverObject.GetComponent<TextMeshProUGUI>() : null;

        RestartButton = restartObject;

        if (ScoreText != null)
            ScoreText.text = "Score — " + score;

        if (LivesText != null)
            LivesText.text = "Lives — " + lives;

        if (GameOverText != null)
            GameOverText.gameObject.SetActive(false);

        if (RestartButton != null)
            RestartButton.SetActive(false);
    }

    public void BrickDestroyed()
    {
        bricksRemaining--;

        if (bricksRemaining <= 0)
        {
            NextLevel();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void SetBrickCount(int amount)
    {
        bricksRemaining = amount;
    }

    public void NextLevel()
    {
        level++;
        ballSpeed += 1f;

        RestartGame();
    }

    public void GameOver()
    {
        Debug.Log("GAME OVER!");

        if (GameOverText != null)
            GameOverText.gameObject.SetActive(true);

        if (RestartButton != null)
            RestartButton.SetActive(true);

        Time.timeScale = 0f;
    }

    public void LoseLife()
    {
        lives--;

        if (LivesText != null)
            LivesText.text = "Lives — " + lives;

        if (lives <= 0)
            GameOver();
    }

    public void IncreaseScore()
    {
        score++;

        if (ScoreText != null)
            ScoreText.text = "Score — " + score;
    }
}
