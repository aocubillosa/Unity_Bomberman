using System.Collections;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    public GameObject enemyPrefab;
    public bool isVisible;

    public void SetVisible()
    {
        isVisible = true;
    }

    public void ExplosionDoor()
    {
        if (!isVisible)
        {
            return;
        }
        StartCoroutine(InstantiateEnemies());
    }

    private IEnumerator InstantiateEnemies()
    {
        yield return new WaitForSeconds(1);
        for (int i = 0; i < 10; i++)
        {
            GameObject enemy = Instantiate(enemyPrefab, transform.position, transform.rotation);
            enemy.transform.parent = transform;
        }
    }
}