using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BonusController : MonoBehaviour
{
    public GameManager gameManager;

    void Awake()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Start()
    {
        gameManager.lives++;
        gameManager.bonusStage = true;
        StartCoroutine(CallBonus());
    }

    public IEnumerator CallBonus()
    {
        yield return new WaitForSeconds(3);
        switch (gameManager.level)
        {
            case 5:
                SceneManager.LoadScene(56);
                break;
            case 10:
                SceneManager.LoadScene(57);
                break;
            case 15:
                SceneManager.LoadScene(58);
                break;
            case 20:
                SceneManager.LoadScene(59);
                break;
            case 25:
                SceneManager.LoadScene(60);
                break;
            case 30:
                SceneManager.LoadScene(61);
                break;
            case 35:
                SceneManager.LoadScene(62);
                break;
            case 39:
                SceneManager.LoadScene(63);
                break;
            case 44:
                SceneManager.LoadScene(64);
                break;
            case 49:
                SceneManager.LoadScene(65);
                break;
        }
    }
}