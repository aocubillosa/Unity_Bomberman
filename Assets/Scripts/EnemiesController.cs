using System.Collections;
using UnityEngine;

public class EnemiesController : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject enemyPrefab;

    void Awake()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    public void RespawnEnemies()
    {
        StartCoroutine(InstantiateEnemies());
    }

    private IEnumerator InstantiateEnemies()
    {
        GameObject[] countRespawn = GameObject.FindGameObjectsWithTag("Respawn");
        if (!gameManager.bonusStage)
        {
            for (int i = 0; i < countRespawn.Length; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    GameObject enemy = Instantiate(enemyPrefab, countRespawn[i].transform.position, Quaternion.identity);
                    enemy.transform.parent = countRespawn[i].transform;
                    yield return new WaitForSeconds(0.1f);
                }
            }
        }
        else
        {
            for (int i = 0; i < countRespawn.Length; i++)
            {
                for (int j = 0; j < 1; j++)
                {
                    GameObject enemy = Instantiate(enemyPrefab, countRespawn[i].transform.position, Quaternion.identity);
                    enemy.transform.parent = countRespawn[i].transform;
                }
            }
            yield return new WaitForSeconds(5f);
            StartCoroutine(InstantiateEnemies());
        }
    }
}