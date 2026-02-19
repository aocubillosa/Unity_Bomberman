using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public GameManager gameManager;
    public EnemiesController enemiesController;
    public GameObject bomberman;
    public Text timeText, scoreText, livesText, pointsTextPrefab;
    public AudioSource audioMain, audioPowerUp, audioSpecial, audioBonusStage, audioNextLevel, audioMiss, audioPause;
    public int time, enemies, bricks;
    public float previousSpeed;
    public bool timeOverTriggered, isPaused, isEndLevel, previousDetonator;
    private List<Text> activePointsTexts = new List<Text>();
    private int previousEnemies = -1;
    private float timer;

    void Awake()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        enemiesController = GameObject.Find("Enemies").GetComponent<EnemiesController>();
        bomberman = GameObject.FindGameObjectWithTag("Player");
    }

    void Start()
    {
        if (!gameManager.bonusStage)
        {
            audioMain.Play();
        }
        else
        {
            previousDetonator = gameManager.detonator;
            gameManager.detonator = true;
            gameManager.invincibility = true;
            audioBonusStage.Play();
            enemiesController.RespawnEnemies();
        }
        timer = 0;
        timeText.text = "TIME     " + time.ToString();
        livesText.text = "LEFT     " + gameManager.left.ToString();
        if (gameManager.score == 0)
        {
            scoreText.text = "0" + gameManager.score.ToString();
        }
        else
        {
            scoreText.text = gameManager.score.ToString();
        }
    }

    void Update()
    {
        timeText.text = "TIME     " + time.ToString();
        livesText.text = "LEFT     " + gameManager.left.ToString();
        timer += Time.deltaTime;
        if (timer >= 1)
        {
            if (!bomberman.GetComponent<BomberMan>().isDead && !isEndLevel)
            {
                time -= 1;
                timer = 0f;
            }
            if (time < 0)
            {
                time = 0;
            }
        }
        GameObject[] countEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        enemies = countEnemies.Length;
        if (!gameManager.bonusStage)
        {
            if (enemies == 0 && previousEnemies > 0)
            {
                if (!timeOverTriggered)
                {
                    audioPause.Play();
                }
            }
            previousEnemies = enemies;
            if (time == 0 && !timeOverTriggered)
            {
                for (int i = 0; i < countEnemies.Length; i++)
                {
                    Destroy(countEnemies[i]);
                }
                timeOverTriggered = true;
                enemiesController.RespawnEnemies();
            }
            GameObject[] countBricks = GameObject.FindGameObjectsWithTag("Brick");
            bricks = countBricks.Length;
        }
        else
        {
            if (time == 0)
            {
                if (isEndLevel)
                {
                    return;
                }
                isEndLevel = true;
                previousSpeed = gameManager.moveSpeed;
                StartCoroutine(EndBonusStage());
            }
        }
    }

    private IEnumerator EndBonusStage()
    {
        yield return new WaitForSeconds(0.1f);
        gameManager.moveSpeed = 0;
        audioMain.Stop();
        audioPowerUp.Stop();
        audioSpecial.Stop();
        audioBonusStage.Stop();
        audioNextLevel.Play();
        yield return new WaitForSeconds(3);
        gameManager.level++;
        gameManager.moveSpeed = previousSpeed;
        gameManager.detonator = previousDetonator;
        gameManager.invincibility = false;
        gameManager.bonusStage = false;
        SceneManager.LoadScene(1);
    }

    public void EnemyPoints(int points, Vector3 enemyWorldPosition)
    {
        StartCoroutine(ShowPoints(points, enemyWorldPosition));
    }

    public IEnumerator ShowPoints(int points, Vector3 enemyWorldPosition)
    {
        yield return new WaitForSeconds(1.7f);
        Text newPointsText = Instantiate(pointsTextPrefab, scoreText.transform.parent);
        newPointsText.rectTransform.position = Camera.main.WorldToScreenPoint(enemyWorldPosition);
        newPointsText.text = points.ToString();
        activePointsTexts.Add(newPointsText);
        scoreText.text = gameManager.score.ToString();
        yield return new WaitForSeconds(1);
        activePointsTexts.Remove(newPointsText);
        Destroy(newPointsText.gameObject);
    }
}