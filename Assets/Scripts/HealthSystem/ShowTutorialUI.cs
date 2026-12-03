using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShowTutorialUI : MonoBehaviour
{
    public TextMeshProUGUI tutorialUI;

    public TextMeshProUGUI textoTecla;

    public GameObject panelTutorial;

    [Header("Tiempos de los textos")]
    [SerializeField] private float tiempoAparecerTexto = 0.25f;
    [SerializeField] private float tiempoDesaparecerTexto = 0.25f;

    [Header("Tiempos de la tecla")]
    [SerializeField] private float tiempoAparecerTecla = 0.25f;
    [SerializeField] private float tiempoDesaparecerTecla = 0.25f;
    [SerializeField] private UnityEngine.UI.Image imagenTecla;
    private float alphaObjetivo = 0f;

    private InputActionMap playerActionMap;

    [SerializeField] private InputActionAsset inputActionsAsset;

    [Header("Frases por acción (usa {0} para la tecla/botón)")]
    [TextArea]
    private string tutorialMovimiento = "Pulsa [{0}] para moverte";
    [TextArea]
    private string tutorialSalto = "Pulsa [{0}] para saltar";
    [TextArea]
    private string tutorialDash = "Pulsa [{0}] para hacer dash";
    [TextArea]
    private string tutorialHook = "Pulsa [{0}] para usar el gancho";
    [TextArea]
    private string tutorialAttack = "Pulsa [{0}] para atacar";
    [TextArea]
    private string tutorialParry = "Pulsa [{0}] para usar el parry y stunear enemigos";
    [TextArea]
    private string tutorialSavePoint = "Pulsa [{0}] para acceder al punto de guardado. Ahí podrás curarte y mejorar";
    [TextArea]
    private string tutorialRangedAttack = "Pulsa [{0}] para atacar a distancia";
    [TextArea]
    private string tutorialMap = "Pulsa [{0}] para mostrar el mapa";
    [TextArea]
    private string tutorialPause = "Pulsa [{0}] para abrir el menú de pausa";

    // Valores para el tiempo
    private float alphaTextoObjetivo = 0f;
    private float alphaTeclaObjetivo = 0f;
    private float alphaTexto = 0f;
    private float alphaTecla = 0f;

    public enum MyEnum
    {
        Jump,
        Move,
        Dash,
        Hook,
        Attack,
        Parry,
        Action,
        RangedAttack,
        Map,
        Pause
    }

    private const string jumpAction = "Jump";
    private const string moveAction = "Move";
    private const string dashAction = "Dash";
    private const string hookAction = "Hook";
    private const string attackAction = "Attack";
    private const string parryAction = "Parry";
    private const string interactAction = "Action";
    private const string rangedAction = "RangedAttack";
    private const string mapAction = "Map";
    private const string pauseAction = "Pause";

    public MyEnum accionSeleccionada;

    private string GetActionName(MyEnum action)
    {
        return action switch
        {
            MyEnum.Jump => jumpAction,
            MyEnum.Move => moveAction,
            MyEnum.Dash => dashAction,
            MyEnum.Hook => hookAction,
            MyEnum.Attack => attackAction,
            MyEnum.Parry => parryAction,
            MyEnum.Action => interactAction,
            MyEnum.RangedAttack => rangedAction,
            MyEnum.Map => mapAction,
            MyEnum.Pause => pauseAction,
            _ => ""
        };
    }

    private string GetSentenceTemplate(MyEnum action)
    {
        return action switch
        {
            MyEnum.Jump => tutorialSalto,
            MyEnum.Move => tutorialMovimiento,
            MyEnum.Dash => tutorialDash,
            MyEnum.Hook => tutorialHook,
            MyEnum.Attack => tutorialAttack,
            MyEnum.Parry => tutorialParry,
            MyEnum.Action => tutorialSavePoint,
            MyEnum.RangedAttack => tutorialRangedAttack,
            MyEnum.Map => tutorialMap,
            MyEnum.Pause => tutorialPause,
            _ => "Pulsa {0}"
        };
    }

    void Awake()
    {
        if (inputActionsAsset == null)
        {
            Debug.LogError("PlayerInputs: No se ha asignado el Input Action Asset.", this);
            return;
        }

        playerActionMap = inputActionsAsset.FindActionMap("Player", true);

        if (panelTutorial != null) panelTutorial.SetActive(false);
        if (tutorialUI != null)
        {
            Color c = tutorialUI.color;
            c.a = 0f;
            tutorialUI.color = c;
        }
        alphaTexto = 0f;
        alphaTecla = 0f;
        alphaTextoObjetivo = 0f;
        alphaTeclaObjetivo = 0f;
        AplicarAlpha();
    }

    void Update()
    {
        if (tutorialUI == null || panelTutorial == null) return;

        float durT = (alphaTextoObjetivo > alphaTexto) ? tiempoAparecerTexto : tiempoDesaparecerTexto;
        float durK = (alphaTeclaObjetivo > alphaTecla) ? tiempoAparecerTecla : tiempoDesaparecerTecla;

        alphaTexto = Mathf.MoveTowards(alphaTexto, alphaTextoObjetivo,
            (durT > 0 ? 1f / durT : 999f) * Time.deltaTime);

        alphaTecla = Mathf.MoveTowards(alphaTecla, alphaTeclaObjetivo,
            (durK > 0 ? 1f / durK : 999f) * Time.deltaTime);

        AplicarAlpha();

        if (alphaTextoObjetivo == 0f && alphaTeclaObjetivo == 0f
            && alphaTexto <= 0f && alphaTecla <= 0f)
            panelTutorial.SetActive(false);
    }

    void AplicarAlpha()
    {
        var c1 = tutorialUI.color; c1.a = alphaTexto; tutorialUI.color = c1;
        var c2 = textoTecla.color; c2.a = alphaTexto; textoTecla.color = c2;
        var c3 = imagenTecla.color; c3.a = alphaTecla; imagenTecla.color = c3;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();
        if (player == null || tutorialUI == null || panelTutorial == null || inputActionsAsset == null) return;

        if (playerActionMap == null)
        {
            playerActionMap = inputActionsAsset.FindActionMap("Player", true);
        }

        string actionName = GetActionName(accionSeleccionada);
        var action = playerActionMap != null ? playerActionMap.FindAction(actionName) : null;

        if (action == null)
        {
            Debug.LogWarning($"ShowTutorialUI: No se encontró la acción '{actionName}' en el mapa 'Player'.", this);
            return;
        }

        string grupoActual = ObtenerDispositivoActivo();
        string buttonText = action.GetBindingDisplayString(InputBinding.MaskByGroup(grupoActual));

        if (string.IsNullOrEmpty(buttonText))
        {
            buttonText = "No botón asignado";
        }

        tutorialUI.text = string.Format(GetSentenceTemplate(accionSeleccionada), buttonText);

        // Añadido para la tecla
        if (textoTecla != null)
            textoTecla.text = buttonText;

        panelTutorial.SetActive(true);
        alphaObjetivo = 1f;
        alphaTextoObjetivo = 1f;
        alphaTeclaObjetivo = 1f;
    }

    private string ObtenerDispositivoActivo()
    {
        if (Gamepad.current != null)
        {
            double tiempoMando = Gamepad.current.lastUpdateTime;
            double tiempoTeclado = Keyboard.current != null ? Keyboard.current.lastUpdateTime : 0;
            double tiempoRaton = Mouse.current != null ? Mouse.current.lastUpdateTime : 0;

            if (tiempoMando > tiempoTeclado && tiempoMando > tiempoRaton)
            {
                return "Gamepad";
            }
        }

        return "Keyboard&Mouse";
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();
        if (player != null && panelTutorial != null)
        {
            alphaObjetivo = 0f;
            alphaTextoObjetivo = 0f;
            alphaTeclaObjetivo = 0f;
        }
    }
}