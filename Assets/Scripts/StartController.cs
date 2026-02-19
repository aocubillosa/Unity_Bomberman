using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StartController : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject selectStart, selectContinue;
    public Text topText;
    public bool buttonStart, buttonSelect, selected;

    void Awake()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Start()
    {
        if (PlayerPrefs.GetInt("SavedHighScore") == 0)
        {
            topText.text = "0" + PlayerPrefs.GetInt("SavedHighScore").ToString();
        }
        else
        {
            topText.text = PlayerPrefs.GetInt("SavedHighScore").ToString();
        }
        selectStart.SetActive(true);
        selectContinue.SetActive(false);
        buttonSelect = true;
    }

    void Update()
    {
        GetInput();
        if (buttonSelect)
        {
            selectStart.SetActive(selected);
            selectContinue.SetActive(!selected);
            selected = !selected;
        }
        if (buttonStart)
        {
            if (!selected)
            {
                SceneManager.LoadScene(1);
            }
            else
            {
                SceneManager.LoadScene(3);
            }
        }
    }

    void GetInput()
    {
        buttonSelect = Input.GetKeyDown(KeyCode.RightShift);
        buttonStart = Input.GetKeyDown(KeyCode.Return);
    }
}