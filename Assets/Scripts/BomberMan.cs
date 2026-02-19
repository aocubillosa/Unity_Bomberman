using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BomberMan : MonoBehaviour
{
    public GameManager gameManager;
    public GameController gameController;
    public GameObject bomb, death;
    public Transform sensor;
    public AudioSource audioWalkH, audioWalkV, audioPowerup;
    public LayerMask stoneLayer, brickLayer, bombLayer, fireLayer;
    public int direction;
    public float sensorSize, sensorRange, previousSpeed;
    public bool isDead, isDeath;
    private bool buttonLeft, buttonRight, buttonUp, buttonDown, buttonBomb, buttonDetonate, buttonPause, canMove, isMoving, insideWall, insideBomb, insideFire, isPowerUp, isSpecial;

    void Awake()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        gameController = GameObject.Find("Canvas").GetComponent<GameController>();
    }

    void Update()
    {
        GetInput();
        GetDirection();
        HandleSensor();
        HandleBombs();
        Move();
        Animate();
        if (buttonPause)
        {
            if (gameController.isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0;
        gameController.isPaused = true;
        gameController.audioPause.Play();
        if (gameManager.bonusStage)
        {
            gameController.audioBonusStage.Pause();
        }
        else
        {
            if (!isPowerUp)
            {
                gameController.audioMain.Pause();
            }
            else
            {
                if (!isSpecial)
                {
                    gameController.audioPowerUp.Pause();
                }
                else
                {
                    gameController.audioSpecial.Pause();
                }
            }
        }
    }

    public void ResumeGame()
    {
        Time.timeScale = 1;
        gameController.isPaused = false;
        gameController.audioPause.Play();
        if (gameManager.bonusStage)
        {
            gameController.audioBonusStage.Play();
        }
        else
        {
            if (!isPowerUp)
            {
                gameController.audioMain.Play();
            }
            else
            {
                if (!isSpecial)
                {
                    gameController.audioPowerUp.Play();
                }
                else
                {
                    gameController.audioSpecial.Play();
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "PowerUp")
        {
            Vector2 playerPosition = transform.position;
            Vector2 powerUpPosition = collision.transform.position;
            RaycastHit2D hit = Physics2D.Linecast(playerPosition, powerUpPosition, brickLayer);
            if (hit.collider != null)
            {
                return;
            }
            isPowerUp = true;
            audioPowerup.Play();
            switch (collision.GetComponent<PowerUp>().type)
            {
                case 0:
                    GetExtraBomb();
                    gameController.audioMain.Stop();
                    gameController.audioPowerUp.Play();
                    break;
                case 1:
                    GetExtraFire();
                    gameController.audioMain.Stop();
                    gameController.audioPowerUp.Play();
                    break;
                case 2:
                    GetExtraSpeed();
                    gameController.audioMain.Stop();
                    gameController.audioPowerUp.Play();
                    break;
                case 3:
                    GetWallPass();
                    gameController.audioMain.Stop();
                    gameController.audioPowerUp.Play();
                    break;
                case 4:
                    GetBombPass();
                    gameController.audioMain.Stop();
                    gameController.audioPowerUp.Play();
                    break;
                case 5:
                    GetFirePass();
                    gameController.audioMain.Stop();
                    gameController.audioPowerUp.Play();
                    break;
                case 6:
                    GetDetonator();
                    gameController.audioMain.Stop();
                    gameController.audioPowerUp.Play();
                    break;
                case 7:
                    GetInvincibility();
                    isSpecial = true;
                    gameController.audioMain.Pause();
                    gameController.audioSpecial.Play();
                    break;
            }
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.tag == "Exit")
        {
            Vector2 playerPosition = transform.position;
            Vector2 doorPosition = collision.transform.position;
            RaycastHit2D hit = Physics2D.Linecast(playerPosition, doorPosition, brickLayer);
            if (hit.collider != null)
            {
                return;
            }
            if (gameController.enemies == 0)
            {
                if (gameManager.invincibility)
                {
                    gameManager.invincibility = false;
                }
                gameController.isEndLevel = true;
                transform.position = new Vector3(doorPosition.x, doorPosition.y, transform.position.z);
                previousSpeed = gameManager.moveSpeed;
                gameManager.moveSpeed = 0;
                gameController.audioMain.Stop();
                gameController.audioPowerUp.Stop();
                gameController.audioSpecial.Stop();
                gameController.audioBonusStage.Stop();
                gameController.audioNextLevel.Play();
                StartCoroutine(NextLevel());
            }
        }
    }

    private IEnumerator NextLevel()
    {
        yield return new WaitForSeconds(3);
        gameManager.moveSpeed = previousSpeed;
        if (gameManager.level == 5 || gameManager.level == 10 || gameManager.level == 15 || gameManager.level == 20 || gameManager.level == 25 || gameManager.level == 30 || gameManager.level == 35 || gameManager.level == 39 || gameManager.level == 44 || gameManager.level == 49)
        {
            SceneManager.LoadScene(2);
        }
        else
        {
            gameManager.level++;
            gameManager.score += 1000;
            gameManager.lives++;
            if (gameManager.level == 51)
            {
                SceneManager.LoadScene(5);
            }
            else
            {
                SceneManager.LoadScene(1);
            }
        }
    }

    public void Damage(int source)
    {
        if (source == 2 && !gameManager.invincibility)
        {
            Die();
        }
        else if (source == 1 && !gameManager.firePass && !gameManager.invincibility)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead || isDeath)
        {
            return;
        }
        isDeath = true;
        gameManager.moveSpeed = 0;
        gameObject.GetComponent<SpriteRenderer>().enabled = false;
        Instantiate(death, transform.position, transform.rotation);
        StartCoroutine(Death());
    }

    private IEnumerator Death()
    {
        yield return new WaitForSeconds(1.5f);
        isDead = true;
        gameController.audioMain.Stop();
        gameController.audioPowerUp.Stop();
        gameController.audioSpecial.Stop();
        gameController.audioMiss.Play();
        yield return new WaitForSeconds(3);
        gameManager.lives--;
        gameManager.bombUp = 1;
        gameManager.fireUp = 1;
        gameManager.moveSpeed = 3;
        gameManager.wallPass = false;
        gameManager.bombPass = false;
        gameManager.firePass = false;
        gameManager.detonator = false;
        gameManager.invincibility = false;
        if (gameManager.lives > 0)
        {
            SceneManager.LoadScene(1);
        }
        else
        {
            SceneManager.LoadScene(4);
        }
    }

    private void HandleBombs()
    {
        if (buttonBomb && GameObject.FindGameObjectsWithTag("Bomb").Length < gameManager.bombUp && !insideWall && !insideBomb && !insideFire && !gameController.isEndLevel && !isDeath && !gameController.isPaused)
        {
            Instantiate(bomb, new Vector2(Mathf.Round(transform.position.x), Mathf.Round(transform.position.y)), transform.rotation);
        }
        if (buttonDetonate && gameManager.detonator && !gameController.isEndLevel && !isDeath && !gameController.isPaused)
        {
            if (Bomb.activeBombs.Count > 0)
            {
                Bomb.activeBombs[0].Blow();
            }
        }
    }

    private void Move()
    {
        if (!canMove)
        {
            isMoving = false;
            return;
        }
        isMoving = true;
        switch (direction)
        {
            case 2:
                transform.position = new Vector2(Mathf.Round(transform.position.x), transform.position.y - gameManager.moveSpeed * Time.deltaTime);
                break;
            case 4:
                transform.position = new Vector2(transform.position.x - gameManager.moveSpeed * Time.deltaTime, Mathf.Round(transform.position.y));
                break;
            case 6:
                transform.position = new Vector2(transform.position.x + gameManager.moveSpeed * Time.deltaTime, Mathf.Round(transform.position.y));
                break;
            case 8:
                transform.position = new Vector2(Mathf.Round(transform.position.x), transform.position.y + gameManager.moveSpeed * Time.deltaTime);
                break;
            case 5:
                isMoving = false;
                break;
        }
    }

    void HandleSensor()
    {
        sensor.transform.localPosition = new Vector2(0, 0);
        insideWall = Physics2D.OverlapBox(sensor.position, new Vector2(sensorSize, sensorSize), 0, brickLayer);
        insideBomb = Physics2D.OverlapBox(sensor.position, new Vector2(sensorSize, sensorSize), 0, bombLayer);
        insideFire = Physics2D.OverlapBox(sensor.position, new Vector2(sensorSize, sensorSize), 0, fireLayer);
        switch (direction)
        {
            case 2:
                sensor.transform.localPosition = new Vector2(0, -sensorRange);
                break;
            case 4:
                sensor.transform.localPosition = new Vector2(-sensorRange, 0);
                break;
            case 6:
                sensor.transform.localPosition = new Vector2(sensorRange, 0);
                break;
            case 8:
                sensor.transform.localPosition = new Vector2(0, sensorRange);
                break;
        }
        canMove = !Physics2D.OverlapBox(sensor.position, new Vector2(sensorSize, sensorSize), 0, stoneLayer);
        if (canMove)
        {
            if (!gameManager.wallPass)
            {
                canMove = !Physics2D.OverlapBox(sensor.position, new Vector2(sensorSize, sensorSize), 0, brickLayer);
            }
        }
        if (canMove && !insideBomb)
        {
            if (!gameManager.bombPass)
            {
                canMove = !Physics2D.OverlapBox(sensor.position, new Vector2(sensorSize, sensorSize), 0, bombLayer);
            }
        }
    }

    void GetDirection()
    {
        direction = 5;
        if (buttonDown) direction = 2;
        if (buttonLeft) direction = 4;
        if (buttonRight) direction = 6;
        if (buttonUp) direction = 8;
    }

    public bool CheckDetonator()
    {
        return gameManager.detonator;
    }

    void GetInput()
    {
        buttonLeft = Input.GetKey(KeyCode.LeftArrow) && !Input.GetKey(KeyCode.RightArrow) && !Input.GetKey(KeyCode.UpArrow) && !Input.GetKey(KeyCode.DownArrow);
        buttonRight = !Input.GetKey(KeyCode.LeftArrow) && Input.GetKey(KeyCode.RightArrow) && !Input.GetKey(KeyCode.UpArrow) && !Input.GetKey(KeyCode.DownArrow);
        buttonUp = !Input.GetKey(KeyCode.LeftArrow) && !Input.GetKey(KeyCode.RightArrow) && Input.GetKey(KeyCode.UpArrow) && !Input.GetKey(KeyCode.DownArrow);
        buttonDown = !Input.GetKey(KeyCode.LeftArrow) && !Input.GetKey(KeyCode.RightArrow) && !Input.GetKey(KeyCode.UpArrow) && Input.GetKey(KeyCode.DownArrow);
        buttonBomb = Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl);
        buttonDetonate = Input.GetKeyDown(KeyCode.Space);
        buttonPause = Input.GetKeyDown(KeyCode.Escape);
    }

    void GetExtraBomb()
    {
        gameManager.bombUp++;
    }

    void GetExtraFire()
    {
        gameManager.fireUp++;
    }

    void GetExtraSpeed()
    {
        gameManager.moveSpeed++;
    }

    void GetWallPass()
    {
        gameManager.wallPass = true;
    }

    void GetBombPass()
    {
        gameManager.bombPass = true;
    }

    void GetFirePass()
    {
        gameManager.firePass = true;
    }

    void GetDetonator()
    {
        gameManager.detonator = true;
    }

    void GetInvincibility()
    {
        gameManager.invincibility = true;
        StartCoroutine(TimeInvincibility());
    }

    private IEnumerator TimeInvincibility()
    {
        yield return new WaitForSeconds(28);
        gameController.audioSpecial.Stop();
        gameController.audioMain.Play();
        yield return new WaitForSeconds(2);
        gameManager.invincibility = false;
    }

    public int GetFireLength()
    {
        return gameManager.fireUp;
    }

    void Animate()
    {
        var animator = GetComponent<Animator>();
        if (isDeath || gameController.isPaused || gameController.isEndLevel)
        {
            animator.SetInteger("Direction", 5);
            animator.SetBool("Moving", false);
            if (audioWalkH.isPlaying)
            {
                audioWalkH.Stop();
            }
            if (audioWalkV.isPlaying)
            {
                audioWalkV.Stop();
            }
            return;
        }
        animator.SetInteger("Direction", direction);
        animator.SetBool("Moving", isMoving);
        if (isMoving)
        {
            if (direction == 4 || direction == 6)
            {
                if (!audioWalkH.isPlaying)
                {
                    audioWalkH.Play();
                }
                if (audioWalkV.isPlaying)
                {
                    audioWalkV.Stop();
                }
            }
            else if (direction == 2 || direction == 8)
            {
                if (!audioWalkV.isPlaying)
                {
                    audioWalkV.Play();
                }
                if (audioWalkH.isPlaying)
                {
                    audioWalkH.Stop();
                }
            }
            else
            {
                if (audioWalkH.isPlaying)
                {
                    audioWalkH.Stop();
                }
                if (audioWalkV.isPlaying)
                {
                    audioWalkV.Stop();
                }
            }
        }
        else
        {
            if (audioWalkH.isPlaying)
            {
                audioWalkH.Stop();
            }
            if (audioWalkV.isPlaying)
            {
                audioWalkV.Stop();
            }
        }
    }
}