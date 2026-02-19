using UnityEngine;

public class Fire : MonoBehaviour
{
    public DoorController doorController;
    public GameObject brickDeathEffect;
    private bool brickDestroyed;

    void Awake()
    {
        doorController = GameObject.Find("Door").GetComponent<DoorController>();
    }

    public void DestroySelf()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Brick")
        {
            Vector3 brickPosition = collision.transform.position;
            Vector3 doorPosition = doorController.transform.position;
            float verticalDiff = brickPosition.y - doorPosition.y;
            bool isAboveDoor = Mathf.Abs(brickPosition.x - doorPosition.x) < 0.5f && verticalDiff >= -0.01f && verticalDiff <= 0.5f;
            if (isAboveDoor)
            {
                brickDestroyed = true;
                doorController.SetVisible();
            }
            Destroy(collision.gameObject);
            Instantiate(brickDeathEffect, transform.position, transform.rotation);
        }
        if (collision.gameObject.tag == "Exit" && !brickDestroyed)
        {
            doorController.ExplosionDoor();
        }
    }
}