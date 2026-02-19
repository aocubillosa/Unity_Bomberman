using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    public GameManager gameManager;
    public Text secreCodeText;
    public bool buttonStartGame;
    public string[] secretCode = new string[]
    {
        "NMIHPPBPCAFHABDPCPCH",
        "HIJDIJFJDLHFLOPDJDJN",
        "BAJDINANMJGGCPOOLOLG",
        "DJOLBGLGKGJAHIEMNMNN",
        "NMKGDDONMHLCGKKGKGKJ",
        "ABGKKBPHILHFLOPCPCPC",
        "FEBABGLEFLHFLOPCPCPA",
        "HIFEMIIABJGGCPOBABAN",
        "NMEFPHCMNJGGCPOBABAF",
        "JDGKKBPHILHFLOPGKGKL",
        "HIPCOHCMNLHFLOPEFEFG",
        "ABJDIFJKGGJAHIEPCPCN",
        "JDBABANOLJGGCPODJDJF",
        "ABNMKNAIHFAJNMMKGKGF",
        "ABIHPGLEFCNNJDBEFEFN",
        "ABABEMKJDAFHABDCPPCN",
        "JDDJOIIOLCNNJDBABOLH",
        "JDNMKLGHILHFLOPGKEFH",
        "DJABEKMPCFAJNMMOLFEL",
        "FEGKKJFNMAFHABDABOLN",
        "NMKGDDOIHJGGCPONMIHN",
        "NMCPIIIOLFAJNMMGKEFF",
        "NMPCOIIOLCNNJDBBAHIJ",
        "NMGKKEEHILHFLOPPCGKL",
        "HIKGDODCPGJAHIEPCGKJ",
        "ABHIMGLBANCLFEINMIHH",
        "MNGKKDOOLGJAHIEKGCPC",
        "OLDJOIIKGLHFLOPEFLOL",
        "IHJDIKMEFNCLFEINMIHF",
        "IHDJOIIKGLHFLOPMNJDA",
        "DJJDIDOOLFAJNMMEFLOC",
        "IHIHPBPCPNCBOLIHIJDH",
        "OLFEMANMNFADDJMABFEF",
        "MNDJOODJDHLPPCKBAMNA",
        "DJABEMKMNNCMIHIMNDJC",
        "BADJOIIIHAFDDJDIHOLA",
        "DJFEMPBPCGJKEFEEFBAC",
        "DJKGDIIIHJGBOLOABFEH",
        "DJCPIODFECNOBABABFEN",
        "IHEFPPBGKFAIMNMOLKGJ",
        "IHLOEHCMNNCMIHIIHOLJ",
        "DJEFPHCMNJGBOLOABFEH",
        "MNGKKIIOLGJKEFEKGPCJ",
        "BAPCOMKDJJGBOLODJIHJ",
        "OLNMKDOIHFAIMNMGKLOF",
        "OLIHPMKNMFAIMNMABFEH",
        "OLABEMKNMCNOBABPCEFL",
        "OLOLBFJGKGJKEFEFEPCL",
        "OLFEMFJGKLHPPCPLOMNL",
        "NMABEKMKGNCLFEIIHFEL",
    };

    private void Awake()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Start()
    {
        secreCodeText.text = secretCode[gameManager.level - 1];
    }

    void Update()
    {
        GetInput();
        StartCoroutine(ActivateButton());
    }

    private IEnumerator ActivateButton()
    {
        yield return new WaitForSeconds(7);
        if (buttonStartGame)
        {
            gameManager.HighScoreUpdate();
            gameManager.level = 1;
            gameManager.score = 0;
            gameManager.lives = 3;
            gameManager.bonusStage = false;
            SceneManager.LoadScene(0);
        }
    }

    void GetInput()
    {
        buttonStartGame = Input.GetKeyDown(KeyCode.Return);
    }
}