using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// IScrollHandler sirve para detectar cuando el jugador mueve la rueda del raton
public class MapWheelZoom : MonoBehaviour, IScrollHandler
{
    [Header("Zoom con rueda")]
    [SerializeField] private float minZoom = 0.5f;
    [SerializeField] private float maxZoom = 2.5f;  
    [SerializeField] private float zoomStep = 0.1f;
    [SerializeField] private float startZoom = 3f;

    private ScrollRect scrollRect;
    private RectTransform content;
    private Vector2 baseSize;
    private RectTransform[] zones;
    private Vector2[] basePositions;
    private Vector3[] baseScales;
    private float zoom = 1f;

    // Guardamos la posición y el zoom para no resetearlos al reabrir
    private bool yaSeAbrio = false;
    private Vector2 savedAnchoredPos;
    private Vector2 savedNormalizedPos;
    private float savedZoom;

    private void Awake()
    {
        // Obtenemos el ScrollRect y el contenido del mapa
        scrollRect = GetComponent<ScrollRect>();
        content = scrollRect.content;

        // Comprobamos que el contenido del mapa esté asignado
        if (content == null)
        {
            Debug.LogWarning("MapWheelZone asigna MapaContenido en el campo Content del ScrollRect", this);
            enabled = false;
            return;
        }

        // Guardamos el tamaño original del mapa
        baseSize = content.sizeDelta;

        // Creamos los arrays para guardar las zonas del mapa
        zones = new RectTransform[content.childCount];
        basePositions = new Vector2[zones.Length];
        baseScales = new Vector3[zones.Length];

        // Recorremos las zonas para guardar sus posiciones y tamaños originales
        for (int i = 0; i < zones.Length; i++)
        {
            zones[i] = content.GetChild(i) as RectTransform;
            basePositions[i] = zones[i].anchoredPosition;
            baseScales[i] = zones[i].localScale;
        }
    }

    private void OnEnable()
    {
        // Comprobamos que el contenido del mapa exista
        if (content == null)
            return;

        // Comprobamos si es la primera vez que se abre el mapa
        if (!yaSeAbrio)
        {
            // Indicamos el zoom inicial respetando el mínimo y el máximo
            zoom = Mathf.Clamp(startZoom, minZoom, maxZoom);

            // Colocamos el mapa en su posición inicial
            content.anchoredPosition = Vector2.zero;

            // Aplicamos el zoom inicial
            ApplyZoom(1f);

            // Colocamos el mapa en el centro
            scrollRect.normalizedPosition = new Vector2(0.5f, 0.5f);

            // Indicamos que el mapa ya se ha abierto
            yaSeAbrio = true;
        }
        else
        {
            // Restauramos dónde y con qué zoom lo dejó el jugador
            zoom = savedZoom;
            content.sizeDelta = baseSize * zoom;

            // Restauramos el tamaño y la posición de cada zona
            for (int i = 0; i < zones.Length; i++)
            {
                zones[i].anchoredPosition = basePositions[i] * zoom;
                zones[i].localScale = baseScales[i] * zoom;
            }

            // Restauramos la posición del mapa y el desplazamiento
            content.anchoredPosition = savedAnchoredPos;
            scrollRect.normalizedPosition = savedNormalizedPos;
        }
    }

    private void OnDisable()
    {
        // Comprobamos que el contenido del mapa exista
        if (content == null)
            return;

        // Guardamos la posición y el zoom al cerrar el mapa
        savedAnchoredPos = content.anchoredPosition;
        savedNormalizedPos = scrollRect.normalizedPosition;
        savedZoom = zoom;
    }

    // Es una función para cuando detecta que el jugador mueve la rueda del raton sobre el mapa
    public void OnScroll(PointerEventData eventData)
    {
        // Obtenemos el movimiento de la rueda del ratón
        float y = eventData.scrollDelta.y;

        // Comprobamos que la rueda se haya movido
        if (Mathf.Approximately(y, 0f))
            return;

        // Guardamos el zoom anterior
        float previousZoom = zoom;

        // Indicamos si queremos acercar o alejar el mapa
        float direction = y > 0f ? 1f : -1f;

        // Cambiamos el zoom respetando el mínimo y el máximo
        zoom = Mathf.Clamp(zoom + direction * zoomStep, minZoom, maxZoom);

        // Aplicamos el nuevo zoom al mapa
        ApplyZoom(previousZoom);
    }

    private void ApplyZoom(float previousZoom)
    {
        // Calculamos cuánto ha cambiado el zoom
        float factor = zoom / previousZoom;

        // Cambiamos el tamaño del contenido del mapa
        content.sizeDelta = baseSize * zoom;

        // Ajustamos la posición del mapa según el nuevo zoom
        content.anchoredPosition *= factor;

        // Aplicamos el zoom a todas las zonas del mapa
        for (int i = 0; i < zones.Length; i++)
        {
            // Ajustamos la posición y el tamaño de cada zona
            zones[i].anchoredPosition = basePositions[i] * zoom;
            zones[i].localScale = baseScales[i] * zoom;
        }
    }
}