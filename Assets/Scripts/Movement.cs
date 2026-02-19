using UnityEngine;

public class Movement : MonoBehaviour
{
    public AudioSource audioWalkH;
    public float moveSpeed;

    void Update()
    {
        transform.position = new Vector2(transform.position.x + moveSpeed * Time.deltaTime, transform.position.y);
    }
}