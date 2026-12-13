using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MapManager : MonoBehaviour
{
    [Header("Configuración MapCanva")]
    [SerializeField] private GameObject MapCanva;

    [Header("Guardado")]
    [SerializeField] private bool saveToDiskOnUnlock = true;
    [SerializeField] private string menuSceneName = "SceneMenus";

    [Header("Resaltado de la zona actual")]
    [SerializeField] private bool highlightCurrentZone = true;

    // Array de escenas, lo creamos para poner el ID más alto de las imagenes
    private bool[] unlockedZones;

    private MapZoneImage[] mapZoneImages;

    // Creamos una instancia para el MapManger nuestro
    public static MapManager Instance;

    public PlayerInputs playerInputs;

    // ID de la escena en la que esta el jugador ahora mismo
    public int CurrentZoneID { get; private set; } = -1;

    // Comprobamos si el mapa esta abierto
    public bool IsMapOpen => MapCanva != null && MapCanva.activeSelf;

    private RectTransform highlightRect;

    private void Awake()
    {
        // Si ya existe un MapManager antes entonces lo que hara es destruir el duplicado
        if (Instance != null && Instance != this)
        {
            if (MapCanva != null && MapCanva != Instance.MapCanva && MapCanva.scene.IsValid())
            {
                Destroy(MapCanva);
            }

            Destroy(gameObject);
            return;
        }

        // Si es el primer MapManager entonces se convierte en la instancia oficial
        Instance = this;

        // El MapManager NO SE DESTRUYE al cambiar de escena
        DontDestroyOnLoad(gameObject);

        // Configuramos y protegemos el MapCanva para que tampoco se destruya
        if (MapCanva != null)
        {
            if (!MapCanva.scene.IsValid())
            {
                MapCanva = Instantiate(MapCanva);
            }

            if (MapCanva.transform.parent != null)
            {
                MapCanva.transform.SetParent(null, false);
            }

            // Hacemos que el mapa no se destruya entre escenas
            DontDestroyOnLoad(MapCanva);

            RectTransform rect = MapCanva.GetComponent<RectTransform>();

            if (rect != null && rect.localScale == Vector3.zero)
            {
                rect.localScale = Vector3.one;
            }
        }

        // Creamos el array segun las imagenes que haya
        CollectImages();
        CreateZoneArray();

        SyncMapFromSave();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        CollectImages();
        SyncMapFromSave();

        // Nos aseguramos de que el mapa empiece cerrado al arrancar el juego
        if (MapCanva != null)
        {
            MapCanva.SetActive(false);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Al volver al menú, limpiamos la referencia del jugador y cerramos el mapa
        if (scene.name == menuSceneName)
        {
            playerInputs = null;
            CurrentZoneID = -1;

            if (MapCanva != null)
            {
                MapCanva.SetActive(false);
            }
        }
        else if (playerInputs == null)
        {
            playerInputs = FindFirstObjectByType<PlayerInputs>();
        }

        SyncMapFromSave();
    }

    private void Update()
    {
        if (playerInputs == null)
        {
            playerInputs = FindFirstObjectByType<PlayerInputs>();
            if (playerInputs == null) return;
        }

        if (playerInputs.MapPressed)
        {
            playerInputs.ConsumeMapPressed();
            HabilityMap();
        }
    }

    // Pintamos la zona actual mientras el mapa esta abierto
    private void LateUpdate()
    {
        if (!highlightCurrentZone || !IsMapOpen) return;
        UpdateHighlight(GetCurrentZoneImage());
    }

    // Buscamos la imagen de la zona actual si ya esta desbloqueada
    private MapZoneImage GetCurrentZoneImage()
    {
        if (unlockedZones == null || CurrentZoneID < 0 || CurrentZoneID >= unlockedZones.Length) return null;

        // Nunca resaltamos una zona que todavia no esta desbloqueada
        return unlockedZones[CurrentZoneID] ? GetZoneImage(CurrentZoneID) : null;
    }

    // Actualizamos el resaltado de la zona actual
    private void UpdateHighlight(MapZoneImage current)
    {
        // Sin zona o sin imagen de color no hay nada que resaltar
        if (current == null || current.HighlightSprite == null)
        {
            if (highlightRect != null) highlightRect.gameObject.SetActive(false);
            return;
        }

        if (highlightRect == null) highlightRect = FindHighlight();
        if (highlightRect == null) return;

        RectTransform zoneRect = current.GetComponent<RectTransform>();
        if (zoneRect == null) return;

        highlightRect.gameObject.SetActive(true);

        // Colocamos el resaltado detras de las imagenes del mapa
        if (highlightRect.GetSiblingIndex() != 0) highlightRect.SetAsFirstSibling();

        // Copiamos la posicion y el tamaño de la imagen de la zona
        highlightRect.anchorMin = zoneRect.anchorMin;
        highlightRect.anchorMax = zoneRect.anchorMax;
        highlightRect.pivot = zoneRect.pivot;
        highlightRect.anchoredPosition = zoneRect.anchoredPosition;
        highlightRect.localRotation = zoneRect.localRotation;
        highlightRect.localScale = zoneRect.localScale;
        highlightRect.sizeDelta = GetDrawnSize(current);

        Image img = highlightRect.GetComponent<Image>();
        if (img == null) return;

        img.raycastTarget = false;
        img.type = Image.Type.Simple;
        img.preserveAspect = false;

        // Utilizamos la imagen coloreada de la zona para resaltarla
        img.sprite = current.HighlightSprite;
        img.color = Color.white;
    }

    // Calculamos el tamaño que ocupa la imagen dentro del rect
    private Vector2 GetDrawnSize(MapZoneImage zone)
    {
        RectTransform rectTransform = zone.GetComponent<RectTransform>();
        if (rectTransform == null) return Vector2.zero;

        Rect rect = rectTransform.rect;
        Image img = zone.GetComponent<Image>();
        if (img == null || img.sprite == null || !img.preserveAspect) return rect.size;

        float spriteAspect = img.sprite.rect.width / img.sprite.rect.height;
        float rectAspect = rect.width / rect.height;

        return spriteAspect > rectAspect ? new Vector2(rect.width, rect.width / spriteAspect) : new Vector2(rect.height * spriteAspect, rect.height);
    }

    // Buscamos el objeto que utilizamos para resaltar la zona
    private RectTransform FindHighlight()
    {
        if (MapCanva == null) return null;

        foreach (Transform t in MapCanva.GetComponentsInChildren<Transform>(true))
        {
            if (t != null && t.name == "ZoneHighlight") return t as RectTransform;
        }

        return null;
    }

    // Buscamos todas las imágenes de mapa en el Canvas
    private void CollectImages()
    {
        if (MapCanva != null)
        {
            mapZoneImages = MapCanva.GetComponentsInChildren<MapZoneImage>(true);
        }
    }

    private void CreateZoneArray()
    {
        int maxID = 0;

        if (mapZoneImages != null)
        {
            foreach (var img in mapZoneImages)
            {
                if (img != null && img.ImageID > maxID)
                    maxID = img.ImageID;
            }
        }

        int newSize = maxID + 1;

        // Si ya existia un array, conservamos lo que habia desbloqueado
        if (unlockedZones != null)
        {
            if (newSize < unlockedZones.Length) newSize = unlockedZones.Length;

            bool[] previous = unlockedZones;
            unlockedZones = new bool[newSize];
            for (int i = 0; i < previous.Length; i++) unlockedZones[i] = previous[i];
            return;
        }

        unlockedZones = new bool[newSize];
    }

    public void SyncMapFromSave()
    {
        CollectImages();
        CreateZoneArray();

        if (!GameSave.isLoaded)
        {
            GameSave.LoadFromDisk();
        }

        if (GameSave.data != null)
        {
            LoadMapFromSave(GameSave.data);
        }
        else
        {
            UpdateMapVisuals();
        }
    }

    // Metodo que recibira el ID de la escena actual y marca su booleano como true
    public void UnlockZone(int zoneID)
    {
        // Guardamos la zona actual para saber cual resaltar
        CurrentZoneID = zoneID;

        if (unlockedZones != null && zoneID >= 0 && zoneID < unlockedZones.Length)
        {
            bool wasAlreadyUnlocked = unlockedZones[zoneID];
            unlockedZones[zoneID] = true;

            UpdateMapVisuals();

            // Guardamos el progreso en el save
            if (saveToDiskOnUnlock && GameSave.data != null)
            {
                DumpMapToSave(GameSave.data);
            }

            if (!wasAlreadyUnlocked)
            {
                Debug.Log($"Zona {zoneID} desbloqueada en el array de booleanos");
            }
        }
        else
        {
            Debug.LogWarning($"El ID de zona {zoneID} está fuera del rango del array booleano");
        }
    }

    // Devuelve la zona del mapa que corresponde a un ID
    public MapZoneImage GetZoneImage(int zoneID)
    {
        if (mapZoneImages == null || mapZoneImages.Length == 0) CollectImages();
        if (mapZoneImages == null) return null;

        foreach (MapZoneImage zoneImage in mapZoneImages)
        {
            if (zoneImage != null && zoneImage.ImageID == zoneID) return zoneImage;
        }

        return null;
    }

    // Función que recorre todas las imagenes del mapa y enciende las que estan en true
    private void UpdateMapVisuals()
    {
        if (mapZoneImages == null)
        {
            CollectImages();
        }

        if (mapZoneImages == null || unlockedZones == null) return;

        foreach (var zoneImage in mapZoneImages)
        {
            if (zoneImage != null)
            {
                if (zoneImage.ImageID >= 0 && zoneImage.ImageID < unlockedZones.Length)
                {
                    bool isUnlocked = unlockedZones[zoneImage.ImageID];
                    zoneImage.gameObject.SetActive(isUnlocked);
                }
                else
                {
                    zoneImage.gameObject.SetActive(false);
                }
            }
        }
    }

    // Esta función sirve para abrir o cerrar el mapa
    //public void HabilityMap()
    //{
    //    if (MapCanva != null)
    //    {
    //        MapCanva.SetActive(!MapCanva.activeSelf);
    //    }
    //}
    public void HabilityMap()
    {
        if (MapCanva == null) return;

        // Si se va a abrir, refrescamos las imágenes desde el save
        if (!MapCanva.activeSelf)
        {
            SyncMapFromSave();
        }

        MapCanva.SetActive(!MapCanva.activeSelf);
    }

    public void DumpMapToSave(SaveData data)
    {
        if (data == null) return;

        if (unlockedZones == null)
        {
            CreateZoneArray();
        }

        data.unlockedMapZones = unlockedZones != null
            ? (bool[])unlockedZones.Clone()
            : new bool[0];
    }

    // Carga las zonas del save sin bloquear las que ya estaban desbloqueadas
    public void LoadMapFromSave(SaveData data)
    {
        if (unlockedZones == null)
        {
            CreateZoneArray();
        }

        bool[] saved = data != null ? data.unlockedMapZones : null;

        // Si el save tiene mas zonas que nuestro array, lo ampliamos sin perder nada
        if (saved != null && saved.Length > unlockedZones.Length)
        {
            bool[] bigger = new bool[saved.Length];
            for (int i = 0; i < unlockedZones.Length; i++) bigger[i] = unlockedZones[i];
            unlockedZones = bigger;
        }

        if (saved != null)
        {
            int count = Mathf.Min(unlockedZones.Length, saved.Length);
            for (int i = 0; i < count; i++)
            {
                if (saved[i]) unlockedZones[i] = true;
            }
        }

        UpdateMapVisuals();
    }

    public void ResetMapZones()
    {
        if (unlockedZones == null)
        {
            CreateZoneArray();
        }

        if (unlockedZones != null)
        {
            for (int i = 0; i < unlockedZones.Length; i++)
            {
                unlockedZones[i] = false;
            }
        }

        UpdateMapVisuals();
    }
}