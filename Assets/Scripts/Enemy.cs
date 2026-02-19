using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public GameManager gameManager;
    public GameController gameController;
    public BomberMan player;
    public GameObject bomberman, death;
    public LayerMask ignoreLayer;
    public int points;
    public float moveSpeed, detectionDistance;
    public bool isMoving, isChasing, directLine, detectionRange, persecution, isDeath;
    private List<Vector2> pathBomberman = new List<Vector2>();
    private List<Vector2> pathRandom = new List<Vector2>();
    private List<Vector2> pathCurrent = new List<Vector2>();
    private PathFinder pathFinder;
    private Animator animator;

    void Awake()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        gameController = GameObject.Find("Canvas").GetComponent<GameController>();
        bomberman = GameObject.FindGameObjectWithTag("Player");
        player = FindObjectOfType<BomberMan>();
        pathFinder = GetComponent<PathFinder>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        isMoving = true;
        ReCalculatePath();
    }

    void Update()
    {
        if (player.isDead || gameController.isEndLevel)
        {
            animator.speed = 0;
            return;
        }
        else
        {
            animator.speed = 1;
        }
        if (isChasing)
        {
            if (detectionRange)
            {
                if (Vector2.Distance(transform.position, bomberman.transform.position) <= detectionDistance)
                {
                    pathBomberman = pathFinder.GetPath(bomberman.transform.position);
                    if (pathBomberman.Count > 0)
                    {
                        pathCurrent = pathBomberman;
                        persecution = true;
                    }
                }
                else
                {
                    persecution = false;
                }
            }
            if (directLine)
            {
                if (PlayerLineSight())
                {
                    pathBomberman = pathFinder.GetPath(bomberman.transform.position);
                    if (pathBomberman.Count > 0)
                    {
                        pathCurrent = pathBomberman;
                        persecution = true;
                    }
                }
                else
                {
                    persecution = false;
                }
            }
        }
        if (pathCurrent.Count > 0)
        {
            Vector2 targetPosition = pathCurrent[pathCurrent.Count - 1];
            if (IsPositionOnFire(targetPosition))
            {
                return;
            }
            transform.position = Vector2.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            UpdateAnimation(targetPosition);
            if (Vector2.Distance(transform.position, targetPosition) <= 0.1f)
            {
                transform.position = targetPosition;
                pathCurrent.RemoveAt(pathCurrent.Count - 1);
            }
        }
        else
        {
            ReCalculatePath();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Bomb")
        {
            ReCalculatePath();
        }
    }

    private bool IsPositionOnFire(Vector2 position)
    {
        Collider2D fireCollider = Physics2D.OverlapPoint(position, LayerMask.GetMask("Fire"));
        return fireCollider != null && fireCollider.CompareTag("Fire");
    }

    public void ReCalculatePath()
    {
        if (pathFinder.freeNodes.Count == 0)
        {
            pathCurrent.Clear();
            return;
        }
        var r = Random.Range(0, pathFinder.freeNodes.Count);
        pathRandom = pathFinder.GetPath(pathFinder.freeNodes[r].positionNode);
        if (pathRandom.Count == 0)
        {
            pathBomberman = pathFinder.GetPath(bomberman.transform.position);
            pathCurrent = pathBomberman;
        }
        else
        {
            pathCurrent = pathRandom;
        }
    }

    private bool PlayerLineSight()
    {
        if (bomberman == null)
        {
            return false;
        }
        Vector2 direction = (bomberman.transform.position - transform.position).normalized;
        float distance = Vector2.Distance(transform.position, bomberman.transform.position);
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, distance, ~ignoreLayer);
        if (hit.collider != null && hit.collider.gameObject == bomberman)
        {
            if (Mathf.Abs(transform.position.x - bomberman.transform.position.x) < 0.2f || Mathf.Abs(transform.position.y - bomberman.transform.position.y) < 0.2f)
            {
                return true;
            }
        }
        return false;
    }

    private void UpdateAnimation(Vector2 targetPosition)
    {
        Vector2 direction = (targetPosition - (Vector2)transform.position).normalized;
        animator.SetInteger("moveDirection", (direction.y > 0 || direction.x > 0) ? 1 : (direction.y < 0 || direction.x < 0) ? -1 : 0);
    }

    public void Damage(int source)
    {
        if (isDeath)
        {
            return;
        }
        if (source == 1)
        {
            isDeath = true;
            Destroy(gameObject);
            gameManager.AddScore(points);
            gameController.EnemyPoints(points, transform.position);
            Instantiate(death, transform.position, transform.rotation);
        }
    }

    void OnDrawGizmos()
    {
        if (detectionRange)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionDistance);
        }
        if (directLine && PlayerLineSight())
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, bomberman.transform.position);
        }
    }
}