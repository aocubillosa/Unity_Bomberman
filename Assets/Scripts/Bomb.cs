using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    public static List<Bomb> activeBombs = new List<Bomb>();
    public GameController gameController;
    public BomberMan bomberman;
    public GameObject fireMid, fireLeft, fireHorizontal, fireRight, fireTop, fireVertical, fireBottom;
    public LayerMask stoneLayer, blowableLayer;
    public List<Vector2> cellsToBlowL, cellsToBlowR, cellsToBlowU, cellsToBlowD;
    public float delay;
    private Animator animator;
    private float counter;
    private int fireLength;
    private bool calculated, canTick;

    void Awake()
    {
        gameController = GameObject.Find("Canvas").GetComponent<GameController>();
        bomberman = FindObjectOfType<BomberMan>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        activeBombs.Add(this);
        if (!bomberman.CheckDetonator())
        {
            canTick = true;
        }
        else
        {
            canTick = false;
        }
        calculated = false;
        counter = delay;
        cellsToBlowL = new List<Vector2>();
        cellsToBlowR = new List<Vector2>();
        cellsToBlowU = new List<Vector2>();
        cellsToBlowD = new List<Vector2>();
    }

    void Update()
    {
        if (bomberman.isDead || gameController.isEndLevel)
        {
            animator.speed = 0;
            return;
        }
        else
        {
            animator.speed = 1;
        }
        if (counter > 0)
        {
            if (canTick)
            {
                counter -= Time.deltaTime;
            }
        }
        else
        {
            Blow();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Fire")
        {
            Blow();
        }
    }

    public void Blow()
    {
        if (!activeBombs.Contains(this))
        {
            return;
        }
        activeBombs.Remove(this);
        CalculateFireDirection();
        Instantiate(fireMid, transform.position, transform.rotation);
        // Left
        if (cellsToBlowL.Count > 0)
        {
            for (int i = 0; i < cellsToBlowL.Count; i++)
            {
                if (i == cellsToBlowL.Count - 1)
                {
                    Instantiate(fireLeft, cellsToBlowL[i], transform.rotation);
                }
                else
                {
                    Instantiate(fireHorizontal, cellsToBlowL[i], transform.rotation);
                }
            }
        }
        // Right
        if (cellsToBlowR.Count > 0)
        {
            for (int i = 0; i < cellsToBlowR.Count; i++)
            {
                if (i == cellsToBlowR.Count - 1)
                {
                    Instantiate(fireRight, cellsToBlowR[i], transform.rotation);
                }
                else
                {
                    Instantiate(fireHorizontal, cellsToBlowR[i], transform.rotation);
                }
            }
        }
        // Up
        if (cellsToBlowU.Count > 0)
        {
            for (int i = 0; i < cellsToBlowU.Count; i++)
            {
                if (i == cellsToBlowU.Count - 1)
                {
                    Instantiate(fireTop, cellsToBlowU[i], transform.rotation);
                }
                else
                {
                    Instantiate(fireVertical, cellsToBlowU[i], transform.rotation);
                }
            }
        }
        // Down
        if (cellsToBlowD.Count > 0)
        {
            for (int i = 0; i < cellsToBlowD.Count; i++)
            {
                if (i == cellsToBlowD.Count - 1)
                {
                    Instantiate(fireBottom, cellsToBlowD[i], transform.rotation);
                }
                else
                {
                    Instantiate(fireVertical, cellsToBlowD[i], transform.rotation);
                }
            }
        }
        Destroy(gameObject);
    }

    void CalculateFireDirection()
    {
        if (calculated)
        {
            return;
        }
        fireLength = bomberman.GetFireLength();
        // Left
        for (int i = 1; i <= fireLength; i++)
        {
            if (Physics2D.OverlapCircle(new Vector2(transform.position.x - i, transform.position.y), 0.1f, stoneLayer))
            {
                break;
            }
            if (Physics2D.OverlapCircle(new Vector2(transform.position.x - i, transform.position.y), 0.1f, blowableLayer))
            {
                cellsToBlowL.Add(new Vector2(transform.position.x - i, transform.position.y));
                break;
            }
            cellsToBlowL.Add(new Vector2(transform.position.x - i, transform.position.y));
        }
        // Right
        for (int i = 1; i <= fireLength; i++)
        {
            if (Physics2D.OverlapCircle(new Vector2(transform.position.x + i, transform.position.y), 0.1f, stoneLayer))
            {
                break;
            }
            if (Physics2D.OverlapCircle(new Vector2(transform.position.x + i, transform.position.y), 0.1f, blowableLayer))
            {
                cellsToBlowR.Add(new Vector2(transform.position.x + i, transform.position.y));
                break;
            }
            cellsToBlowR.Add(new Vector2(transform.position.x + i, transform.position.y));
        }
        // Up
        for (int i = 1; i <= fireLength; i++)
        {
            if (Physics2D.OverlapCircle(new Vector2(transform.position.x, transform.position.y + i), 0.1f, stoneLayer))
            {
                break;
            }
            if (Physics2D.OverlapCircle(new Vector2(transform.position.x, transform.position.y + i), 0.1f, blowableLayer))
            {
                cellsToBlowU.Add(new Vector2(transform.position.x, transform.position.y + i));
                break;
            }
            cellsToBlowU.Add(new Vector2(transform.position.x, transform.position.y + i));
        }
        // Down
        for (int i = 1; i <= fireLength; i++)
        {
            if (Physics2D.OverlapCircle(new Vector2(transform.position.x, transform.position.y - i), 0.1f, stoneLayer))
            {
                break;
            }
            if (Physics2D.OverlapCircle(new Vector2(transform.position.x, transform.position.y - i), 0.1f, blowableLayer))
            {
                cellsToBlowD.Add(new Vector2(transform.position.x, transform.position.y - i));
                break;
            }
            cellsToBlowD.Add(new Vector2(transform.position.x, transform.position.y - i));
        }
        calculated = true;
    }

    void OnDestroy()
    {
        activeBombs.Remove(this);
    }

    void OnDrawGizmos()
    {
        foreach (var item in cellsToBlowL)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(item, 0.2f);
        }
        foreach (var item in cellsToBlowR)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(item, 0.2f);
        }
        foreach (var item in cellsToBlowU)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(item, 0.2f);
        }
        foreach (var item in cellsToBlowD)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(item, 0.2f);
        }
    }
}