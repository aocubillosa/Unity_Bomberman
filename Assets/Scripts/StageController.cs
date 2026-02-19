using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StageController : MonoBehaviour
{
    public GameManager gameManager;
    public Text levelText;

    void Awake()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Start()
    {
        levelText.text = "STAGE     " + gameManager.level.ToString();
        StartCoroutine(CallLevel());
    }

    public IEnumerator CallLevel()
    {
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(gameManager.level + 5);
    }
}