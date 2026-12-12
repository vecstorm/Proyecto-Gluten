using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ShowTutorialUI : MonoBehaviour
{
    public TextMeshProUGUI tutorialUI;

    public GameObject panelTutorial;

    [Header("Tiempos de los textos")]
    [SerializeField] private float tiempoAparecerTexto = 0.25f;
    [SerializeField] private float tiempoDesaparecerTexto = 0.25f;

    [Header("Padding horizontal del panel")]
    [SerializeField] private int paddingHorizontal = 30;

    [Header("Icono del botón (solo ratón)")]
    [SerializeField] private Image iconoTecla;
    [SerializeField] private Sprite iconoClickIzquierdo;
    [SerializeField] private Sprite iconoClickDerecho;
    [SerializeField] private Sprite iconoMouseTodo;
    [SerializeField] private float tamanoIcono = 0f;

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

    private float alphaTextoObjetivo = 0f;
    private float alphaTexto = 0f;
    private bool dentroDeZona;

    private CharacterStats playerStats;

    private CanvasGroup panelCanvasGroup;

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
        if (tutorialUI != null)
            tutorialUI.margin = Vector4.zero;

        PrepararPanel();
        PrepararIcono();
        AplicarPaddingHorizontal();

        dentroDeZona = false;
        alphaTexto = 0f;
        alphaTextoObjetivo = 0f;

        if (inputActionsAsset == null)
        {
            Debug.LogError("PlayerInputs: No se ha asignado el Input Action Asset.", this);
            return;
        }

        playerActionMap = inputActionsAsset.FindActionMap("Player", true);

        ActualizarContenido();

        AplicarAlpha();
    }

    void Start()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerStats = player.GetComponent<CharacterStats>();
            if (playerStats != null)
                playerStats.OnDeath += OcultarPorMuerte;
        }
    }

    void OnDestroy()
    {
        if (playerStats != null)
            playerStats.OnDeath -= OcultarPorMuerte;
    }

    private void OcultarPorMuerte()
    {
        dentroDeZona = false;
        alphaTextoObjetivo = 0f;
    }

    private void PrepararPanel()
    {
        if (panelTutorial == null) return;

        if (!panelTutorial.activeSelf)
            panelTutorial.SetActive(true);

        panelCanvasGroup = panelTutorial.GetComponent<CanvasGroup>();

        if (panelCanvasGroup == null)
            panelCanvasGroup = panelTutorial.AddComponent<CanvasGroup>();

        panelCanvasGroup.alpha = 0f;
        panelCanvasGroup.interactable = false;
        panelCanvasGroup.blocksRaycasts = false;
    }

    private void AplicarPaddingHorizontal()
    {
        if (panelTutorial == null) return;

        if (panelTutorial.TryGetComponent(out HorizontalLayoutGroup layout))
        {
            layout.padding.left = paddingHorizontal;
            layout.padding.right = paddingHorizontal;
        }
    }

    void Update()
    {
        if (tutorialUI == null || panelTutorial == null) return;

        if (Time.timeScale <= 0f)
            alphaTextoObjetivo = 0f;
        else if (dentroDeZona)
            alphaTextoObjetivo = 1f;

        float durT = (alphaTextoObjetivo > alphaTexto) ? tiempoAparecerTexto : tiempoDesaparecerTexto;

        alphaTexto = Mathf.MoveTowards(alphaTexto, alphaTextoObjetivo,
            (durT > 0 ? 1f / durT : 999f) * Time.unscaledDeltaTime);

        AplicarAlpha();
    }

    void SetAlpha(Graphic g, float a)
    {
        if (g == null) return;
        Color c = g.color;
        c.a = a;
        g.color = c;
    }

    void AplicarAlpha()
    {
        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.alpha = alphaTexto;
            return;
        }

        SetAlpha(tutorialUI, alphaTexto);
        SetAlpha(iconoTecla, alphaTexto);
    }

    private void PrepararIcono()
    {
        if (iconoTecla == null) return;

        AplicarTamanoIcono();
        iconoTecla.gameObject.SetActive(false);
    }

    private void AplicarTamanoIcono()
    {
        if (iconoTecla == null || !iconoTecla.TryGetComponent(out LayoutElement le)) return;

        float alto = tamanoIcono > 0f ? tamanoIcono : Mathf.Max(16f, (tutorialUI != null ? tutorialUI.fontSize : 28f) * 1.5f);
        float aspecto = (iconoTecla.sprite != null && iconoTecla.sprite.rect.height > 0f) ? iconoTecla.sprite.rect.width / iconoTecla.sprite.rect.height : 1f;

        le.preferredHeight = alto;
        le.preferredWidth = alto * aspecto;
        le.flexibleWidth = le.flexibleHeight = 0f;
    }

    private void MostrarIcono(Sprite sprite)
    {
        if (iconoTecla == null) return;

        bool debeEstarActivo = sprite != null;

        if (iconoTecla.sprite == sprite && iconoTecla.gameObject.activeSelf == debeEstarActivo)
            return;

        iconoTecla.sprite = sprite;
        iconoTecla.gameObject.SetActive(debeEstarActivo);

        if (debeEstarActivo) AplicarTamanoIcono();
    }

    private Sprite ElegirIconoRaton(InputAction action, string grupo)
    {
        if (action == null || string.IsNullOrEmpty(grupo) || grupo == "Gamepad") return null;

        bool izquierdo = false, derecho = false;
        foreach (var binding in action.bindings)
        {
            if (binding.isComposite || !PerteneceAlGrupo(binding, grupo)) continue;
            string path = string.IsNullOrEmpty(binding.effectivePath) ? binding.path : binding.effectivePath;
            if (string.IsNullOrEmpty(path)) continue;

            if (path.EndsWith("/leftButton", StringComparison.OrdinalIgnoreCase)) izquierdo = true;
            else if (path.EndsWith("/rightButton", StringComparison.OrdinalIgnoreCase)) derecho = true;
        }

        if (izquierdo && derecho) return iconoMouseTodo;
        if (izquierdo) return iconoClickIzquierdo;
        if (derecho) return iconoClickDerecho;
        return null;
    }

    private static bool PerteneceAlGrupo(InputBinding binding, string grupo) =>
        !string.IsNullOrEmpty(binding.groups) &&
        Array.Exists(binding.groups.Split(';'), g => g.Trim() == grupo);

    private void ActualizarContenido()
    {
        if (tutorialUI == null || playerActionMap == null) return;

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

        string nuevoTexto = string.Format(GetSentenceTemplate(accionSeleccionada), buttonText);

        if (tutorialUI.text != nuevoTexto)
            tutorialUI.text = nuevoTexto;

        MostrarIcono(ElegirIconoRaton(action, grupoActual));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();
        if (player == null || tutorialUI == null || panelTutorial == null || inputActionsAsset == null) return;

        if (playerStats != null && playerStats.CurrentHealth <= 0f) return;

        dentroDeZona = true;

        if (playerActionMap == null)
        {
            playerActionMap = inputActionsAsset.FindActionMap("Player", true);
        }

        ActualizarContenido();

        alphaTextoObjetivo = 1f;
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
            dentroDeZona = false;
            alphaTextoObjetivo = 0f;
        }
    }
}