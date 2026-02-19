using UnityEngine;

public class Damage : MonoBehaviour
{
    public static int fireDamage, enemyDamage;
    public int source;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.GetComponent<BomberMan>().Damage(source);
        }
        if (collision.gameObject.tag == "Enemy")
        {
            collision.GetComponent<Enemy>().Damage(source);
        }
    }
}