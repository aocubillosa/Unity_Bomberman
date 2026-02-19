using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingController : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject bombermanEndingPrefab, humanMiddlePrefab, humanStartPrefab, humanStopPrefab;

    void Awake()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Start()
    {
        Vector3 startPosition = new Vector3(-6.62f, -3.62f, 0);
        Instantiate(bombermanEndingPrefab, startPosition, Quaternion.identity);
        StartCoroutine(InstantiateHumanMiddle());
    }

    private IEnumerator InstantiateHumanMiddle()
    {
        yield return new WaitForSeconds(4.26f);
        Vector3 middlePosition = new Vector3(0, -3.62f, 0);
        Instantiate(humanMiddlePrefab, middlePosition, Quaternion.identity);
        yield return new WaitForSeconds(4.26f);
        Vector3 startPosition = new Vector3(-6.62f, -3.62f, 0);
        Instantiate(humanStartPrefab, startPosition, Quaternion.identity);
        yield return new WaitForSeconds(4.26f);
        Vector3 stopPosition = new Vector3(0, -3.62f, 0);
        Instantiate(humanStopPrefab, stopPosition, Quaternion.identity);
        yield return new WaitForSeconds(1);
        gameManager.HighScoreUpdate();
        gameManager.level = 1;
        gameManager.score = 0;
        gameManager.lives = 3;
        gameManager.bombUp = 1;
        gameManager.fireUp = 1;
        gameManager.moveSpeed = 3;
        gameManager.wallPass = false;
        gameManager.bombPass = false;
        gameManager.firePass = false;
        gameManager.detonator = false;
        gameManager.invincibility = false;
        gameManager.bonusStage = false;
        SceneManager.LoadScene(0);
    }
}