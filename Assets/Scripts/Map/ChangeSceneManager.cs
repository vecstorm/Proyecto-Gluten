using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChangeSceneManager : MonoBehaviour
{
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeTime = 0.5f;

    [SerializeField] private List<string> sceneNames = new List<string>();
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject playerPrefab;
    private PlayerMovement playerMovement;
    private bool playerStopped = false;

    private Rigidbody2D playerRb;
    private RigidbodyConstraints2D previousConstraints;

    public bool IsPlayerStopped => playerStopped;

    // Coordenadas iniciales cuando no hay partida guardada y no hay salida
    [SerializeField] private Vector3 defaultPlayerPosition = Vector3.zero;
    [SerializeField] private string menuSceneName = "SceneMenus";
    [SerializeField] private string defaultGameSceneName = "Tutorial1";

    private SceneExitsManager exitsManager;
    private int destinationExitId;

    private bool developerSceneChange;
    private bool loadingSavedGame;

    public static ChangeSceneManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;

        fadeImage.gameObject.SetActive(true);

        if (fadeImage != null)
        {
            fadeImage.DOKill();
            fadeImage.color = new Color(
                fadeImage.color.r,
                fadeImage.color.g,
                fadeImage.color.b,
                0f
            );
            fadeImage.raycastTarget = false;
        }

        if (player != null)
            playerMovement = player.GetComponent<PlayerMovement>();

    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void ChangeScene(int sceneIndex, int destinationExitId)
    {
        this.destinationExitId = destinationExitId;
        loadingSavedGame = false;

        if (sceneIndex < 0 || sceneIndex >= sceneNames.Count)
        {
            Debug.LogWarning("ChangeScene: índice de escena fuera de rango: " + sceneIndex);
            return;
        }

        PrepareFadeIn();
        StartCoroutine(FadeCoroutine(sceneIndex));
    }

    private IEnumerator FadeCoroutine(int sceneIndex)
    {
        if (fadeImage != null)
        {
            yield return fadeImage.DOFade(1f, fadeTime)
                .SetEase(Ease.Linear)
                .SetUpdate(true)
                .WaitForCompletion();
        }

        Debug.Log("Vamos a la escena " + sceneNames[sceneIndex]);
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneNames[sceneIndex]);
        while (!op.isDone)
        {
            yield return null;
        }
    }

    public void ChangeSceneByName(string sceneName)
    {
        destinationExitId = 0;
        loadingSavedGame = false;
        PrepareFadeIn();
        StartCoroutine(FadeCoroutineByName(sceneName));
    }

    public void LoadSavedGameScene(string sceneName)
    {
        destinationExitId = 0;
        loadingSavedGame = true;
        PrepareFadeIn();
        StartCoroutine(FadeCoroutineByName(sceneName));
    }

    private void PrepareFadeIn()
    {
        StopPlayer();

        if (fadeImage != null)
        {
            fadeImage.DOKill();
            fadeImage.raycastTarget = true;
            fadeImage.DOFade(1f, fadeTime)
                .SetEase(Ease.Linear)
                .SetUpdate(true);
        }
    }

    private IEnumerator FadeCoroutineByName(string sceneName)
    {
        if (fadeImage != null)
        {
            yield return fadeImage.DOFade(1f, fadeTime)
                .SetEase(Ease.Linear)
                .SetUpdate(true)
                .WaitForCompletion();
        }

        Debug.Log("Vamos a la escena " + sceneName);
        if (string.IsNullOrEmpty(sceneName))
        {
            sceneName = defaultGameSceneName;
        }

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone)
        {
            yield return null;
        }
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode)
    {
        Debug.Log("Escena " + scene.name + " Cargada");
        Time.timeScale = 1f;
        GameSave.LoadFromDisk();

        if (scene.name == menuSceneName)
        {
            
        }
        else
        {
            // Si aún no tenemos referencia al Player (por ejemplo, al salir del menú), lo localizamos en la escena
            if (player == null)
            {
                PlayerController foundPlayer = FindFirstObjectByType<PlayerController>();
                if (foundPlayer != null)
                {
                    player = foundPlayer.gameObject;
                }
            }

            if (player != null)
            {
                if (playerStopped)
                    StopPlayer();

                // Lo sacamos de la escena anterior y lo hacemos persistente entre escenas de juego
                if (player.transform.parent != null)
                {
                    player.transform.SetParent(null);
                }
                DontDestroyOnLoad(player);

                exitsManager = FindFirstObjectByType<SceneExitsManager>();
                bool hasSave = GameSave.data != null && GameSave.data.hasSave;
                bool usesExit = developerSceneChange || destinationExitId != 0;

                Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                RigidbodyType2D previousBodyType = RigidbodyType2D.Dynamic;

                if (rb != null)
                {
                    previousBodyType = rb.bodyType;
                    rb.linearVelocity = Vector2.zero;
                    rb.angularVelocity = 0f;
                    rb.bodyType = RigidbodyType2D.Kinematic;
                }

                Vector3 targetPos = defaultPlayerPosition;

                if (loadingSavedGame && hasSave)
                {
                    targetPos = GameSave.data.playerPosition;

                    CharacterStats stats = player.GetComponent<CharacterStats>();
                    if (stats != null)
                    {
                        stats.LoadStats();
                    }
                }
                else if (usesExit && exitsManager != null)
                {
                    Transform exitPosition = developerSceneChange
                        ? exitsManager.GetFirstSceneExitPosition()
                        : exitsManager.GetSceneExitPosition(destinationExitId);

                    if (exitPosition != null)
                    {
                        targetPos = exitPosition.position;
                    }
                    else
                    {
                        Debug.LogWarning("No se encuentra la salida con ID: " + destinationExitId);
                        targetPos = !hasSave ? defaultPlayerPosition : GameSave.data.playerPosition;
                    }
                }
                else
                {
                    targetPos = (!hasSave || GameSave.data == null)
                        ? defaultPlayerPosition
                        : GameSave.data.playerPosition;
                }

                player.transform.position = targetPos;
                if (rb != null)
                {
                    rb.position = targetPos;
                    rb.linearVelocity = Vector2.zero;
                    rb.angularVelocity = 0f;
                }

                Physics2D.SyncTransforms();

                if (rb != null)
                {
                    rb.bodyType = previousBodyType;
                }
            }
            else
            {
                Debug.LogWarning($"[ChangeSceneManager] No se encontró el Player al cargar la escena {scene.name}.");

                CameraTargetFinder camera = FindAnyObjectByType<CameraTargetFinder>();
                player = Instantiate(playerPrefab, GameSave.data.playerPosition, Quaternion.identity);

                if (playerStopped)
                    StopPlayer();

                camera.FindPlayer();
            }
        }

        destinationExitId = 0;
        loadingSavedGame = false;
        developerSceneChange = false;

        if (fadeImage != null)
        {
            fadeImage.DOKill();
            fadeImage.DOFade(0f, fadeTime)
                .SetEase(Ease.Linear)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    fadeImage.raycastTarget = false;

                    ResumePlayer();
                });
        }
        else
        {
            ResumePlayer();
        }
    }

    public List<string> GetSceneNames()
    {
        return sceneNames;
    }

    /// <summary>
    /// Carga una escena desde el menú de desarrollador.
    /// </summary>
    public void ChangeSceneFromDeveloper(string sceneName)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning("No se puede cargar la escena: " + sceneName);
            return;
        }

        destinationExitId = 0;
        developerSceneChange = true;
        ChangeSceneByName(sceneName);
    }

    // Añade este método público en ChangeSceneManager:
    public void SetBlackScreenInstant()
    {
        if (fadeImage != null)
        {
            fadeImage.DOKill();
            fadeImage.raycastTarget = true;
            fadeImage.color = new Color(
                fadeImage.color.r,
                fadeImage.color.g,
                fadeImage.color.b,
                1f
            );
        }
    }

    /// <summary>
    /// Bloquea el movimiento del jugador durante una transición.
    /// </summary>
    private void StopPlayer()
    {
        playerStopped = true;

        if (player == null)
            return;

        playerMovement = player.GetComponent<PlayerMovement>();

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb == null || playerRb == rb)
            return;

        playerRb = rb;

        previousConstraints = playerRb.constraints;

        playerRb.linearVelocity = Vector2.zero;
        playerRb.angularVelocity = 0f;

        playerRb.constraints = RigidbodyConstraints2D.FreezeAll;
    }

    /// <summary>
    /// Devuelve al jugador el control después de una transición.
    /// </summary>
    private void ResumePlayer()
    {
        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
            playerRb.angularVelocity = 0f;

            playerRb.constraints = previousConstraints;
        }

        playerRb = null;
        playerStopped = false;
    }
}