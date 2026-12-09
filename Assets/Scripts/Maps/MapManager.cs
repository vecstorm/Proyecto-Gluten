using UnityEngine;
using UnityEngine.SceneManagement;

public class MapManager : MonoBehaviour
{
    [Header("Configuración MapCanva")]
    [SerializeField] private GameObject MapCanva;

    [Header("Guardado")]
    [SerializeField] private bool saveToDiskOnUnlock = true;
    [SerializeField] private string menuSceneName = "SceneMenus";

    // Array de escenas, lo creamos para poner el ID más alto de las imagenes
    private bool[] unlockedZones;

    private MapZoneImage[] mapZoneImages;

    // Creamos una instancia para el MapManger nuestro
    public static MapManager Instance;

    public PlayerInputs playerInputs;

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
        // Al volver al menú, el Player persistente se destruye; limpiamos referencia y cerramos el mapa
        if (scene.name == menuSceneName)
        {
            playerInputs = null;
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

        unlockedZones = new bool[maxID + 1];
    }

    public void SyncMapFromSave()
    {
        CollectImages();

        if (unlockedZones == null)
        {
            CreateZoneArray();
        }

        if (!GameSave.isLoaded)
        {
            GameSave.LoadFromDisk();
        }

        if (GameSave.data != null && GameSave.data.hasSave && GameSave.data.unlockedMapZones != null)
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
        if (unlockedZones != null && zoneID >= 0 && zoneID < unlockedZones.Length)
        {
            bool wasAlreadyUnlocked = unlockedZones[zoneID];
            unlockedZones[zoneID] = true;
            Debug.Log($"Zona {zoneID} desbloqueada en el array de booleanos");

            UpdateMapVisuals();

            // Guarda el progreso en disco si hay partida activa y la opción está habilitada
            if (saveToDiskOnUnlock && !wasAlreadyUnlocked && GameSave.data != null && GameSave.data.hasSave)
            {
                DumpMapToSave(GameSave.data);
                //GameSave.SaveToDisk();
            }
        }
        else
        {
            Debug.LogWarning($"El ID de zona {zoneID} está fuera del rango del array booleano");
        }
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
    public void HabilityMap()
    {
        if (MapCanva != null)
        {
            MapCanva.SetActive(!MapCanva.activeSelf);
        }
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

    public void LoadMapFromSave(SaveData data)
    {
        if (unlockedZones == null)
        {
            CreateZoneArray();
        }

        for (int i = 0; i < unlockedZones.Length; i++)
        {
            unlockedZones[i] = false;
        }

        if (data != null && data.unlockedMapZones != null)
        {
            int count = Mathf.Min(unlockedZones.Length, data.unlockedMapZones.Length);
            for (int i = 0; i < count; i++)
            {
                unlockedZones[i] = data.unlockedMapZones[i];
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