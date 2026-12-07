using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score = 0;
    public int bricksRemaining;

    public TextMeshProUGUI ScoreText;
    public TextMeshProUGUI LivesText;
    public TextMeshProUGUI GameOverText;
    public TextMeshProUGUI LevelText;

    public int level = 1;
    public float ballSpeed = 5f;
    public int lives = 3;

    public GameObject RestartButton;

    public BatBehaviour batBehaviour;
    public ShieldWallBehavior shieldwallbehavior;

    //keeps game objects loaded after the scence reloads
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
        FindPowerUps();
    }

    private void Start()
    {
        FindUI();
        FindPowerUps();
    }

    //keeps and loads UI elements when needed
    //Updates UI
    private void FindUI()
    {
        GameObject scoreObject = GameObject.Find("Score");
        GameObject livesObject = GameObject.Find("Lives");
        GameObject gameOverObject = GameObject.Find("GameOver");
        GameObject restartObject = GameObject.Find("RestartButton");
        GameObject levelObject = GameObject.Find("Level");
        
        if (scoreObject != null)
        {
            ScoreText = scoreObject.GetComponent<TextMeshProUGUI>();
            ScoreText.text = "Score — " + score;
        }

        if (livesObject != null)
        {
            LivesText = livesObject.GetComponent<TextMeshProUGUI>();
            LivesText.text = "Lives — " + lives;
        }

        if (gameOverObject != null)
        {
            GameOverText = gameOverObject.GetComponent<TextMeshProUGUI>();
            GameOverText.gameObject.SetActive(false);
        }

        if (levelObject !=null)
        {
            LevelText = levelObject.GetComponent<TextMeshProUGUI>();
            LevelText.text = "Level - " + level;
        }

        if (restartObject != null)
        {
            RestartButton = restartObject;
            UnityEngine.UI.Button button = RestartButton.GetComponent<UnityEngine.UI.Button>();
            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(RestartGame);
            }
            RestartButton.SetActive(false);
        }
    }

    public void IncreaseScore(int amount)
    {
        score += amount;

        if (ScoreText != null)
        {
            ScoreText.text = "Score — " + score;
        }
    }

    //keeps track of how many bricks are left and load nect level when there is none left
    public void BrickDestroyed()
    {
        bricksRemaining--;

        if (bricksRemaining <= 0)
        {
            NextLevel();
        }
    }

    //Resets all elements back to there original values
    public void RestartGame()
    {
        Time.timeScale = 1f;

        score = 0;
        lives = 3;
        level = 1;
        ballSpeed = 5f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void SetBrickCount(int amount)
    {
        bricksRemaining = amount;
    }

    //increses the ball speed on new level
    public void NextLevel()
    {
        level++;
        ballSpeed += 1f;

        ResetGame();
    }

    //displayes game over and restart button when needed
    public void GameOver()
    {
        if (GameOverText != null)
        {
            GameOverText.gameObject.SetActive(true);
        }
        
        if (RestartButton != null)
        {
            RestartButton.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    //removes lives and calls game over when player has 0 lives
    public void LoseLife()
    {
        lives--;

        if (LivesText != null)
        {
            LivesText.text = "Lives — " + lives;
        }

        if (lives <= 0)
        {
            GameOver();
        }
    }

    public void AddExtraLife()
    {
        lives++;
         if (LivesText != null)
        {
            LivesText.text = "Lives — " + lives;
        }

        Debug.Log("Extra Life! Lives");
    }

    //reloads game without reseting ball speed, score etc
    public void ResetGame()
    {    
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    //calls power ups and activtes them when collected
    public void ActivatePowerUp(PowerUpType powerUpType)
    {
        switch (powerUpType)
        {
            case PowerUpType.ExtraLife:
                AddExtraLife();
            break;

            case PowerUpType.ReduceBat:
                batBehaviour.ActivateReduceBat();
            break;

            case PowerUpType.Shield:
                shieldwallbehavior.Activate();
            break;
        }
    }

    private void FindPowerUps()
    {
        shieldwallbehavior = FindFirstObjectByType<ShieldWallBehavior>(FindObjectsInactive.Include);
        batBehaviour = FindFirstObjectByType<BatBehaviour>();
    }
}