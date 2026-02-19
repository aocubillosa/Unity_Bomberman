using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int level, score, lives, left, bombUp, fireUp;
    public float moveSpeed;
    public bool wallPass, bombPass, firePass, detonator, invincibility, bonusStage;

    void Awake()
    {
        if (GameManager.Instance == null)
        {
            GameManager.Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        level = 1;
        score = 0;
        lives = 3;
        bombUp = 1;
        fireUp = 1;
        moveSpeed = 3;
        wallPass = false;
        bombPass = false;
        firePass = false;
        detonator = false;
        invincibility = false;
        bonusStage = false;
    }

    private void Update()
    {
        left = lives - 1;
    }

    public void AddScore(int amount)
    {
        score += amount;
    }

    public void HighScoreUpdate()
    {
        if (PlayerPrefs.HasKey("SavedHighScore"))
        {
            if (score > PlayerPrefs.GetInt("SavedHighScore"))
            {
                PlayerPrefs.SetInt("SavedHighScore", score);
            }
        }
        else
        {
            PlayerPrefs.SetInt("SavedHighScore", score);
        }
    }
}