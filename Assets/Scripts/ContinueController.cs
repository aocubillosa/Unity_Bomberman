using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Text.RegularExpressions;

public class ContinueController : MonoBehaviour
{
    public GameManager gameManager;
    public InputField inputField;
    public bool buttonStart, buttonReturn;
    private Regex validCharRegex = new Regex("^[A-P]*$");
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

    void Awake()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Start()
    {
        inputField.onValueChanged.AddListener(OnValueChanged);
        StartCoroutine(SelectInputField());
    }

    void Update()
    {
        GetInput();
        if (buttonStart)
        {
            string text = inputField.text;
            if (text.Length == 20 && validCharRegex.IsMatch(text))
            {
                int index = System.Array.IndexOf(secretCode, text);
                if (index >= 0)
                {
                    gameManager.level = index + 1;
                    SceneManager.LoadScene(1);
                }
                else
                {
                    SceneManager.LoadScene(3);
                }
            }
        }
        if (buttonReturn)
        {
            SceneManager.LoadScene(0);
        }
    }

    System.Collections.IEnumerator SelectInputField()
    {
        yield return null;
        EventSystem.current.SetSelectedGameObject(inputField.gameObject, null);
    }

    void OnDestroy()
    {
        inputField.onValueChanged.RemoveListener(OnValueChanged);
    }

    void OnValueChanged(string text)
    {
        string filtered = "";
        foreach (char c in text)
        {
            if (c >= 'A' && c <= 'P')
            {
                filtered += c;
            }
            else if (c >= 'a' && c <= 'p')
            {
                filtered += char.ToUpper(c);
            }
        }
        if (filtered.Length > 20)
        {
            filtered = filtered.Substring(0, 20);
        }
        if (filtered != text)
        {
            inputField.onValueChanged.RemoveListener(OnValueChanged);
            inputField.text = filtered;
            inputField.onValueChanged.AddListener(OnValueChanged);
        }
    }

    void GetInput()
    {
        buttonReturn = Input.GetKeyDown(KeyCode.Escape);
        buttonStart = Input.GetKeyDown(KeyCode.Return);
    }
}