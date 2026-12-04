
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChangeSceneManager : MonoBehaviour
{
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeTime;

    [SerializeField] private List<string> sceneNames = new List<string>();
    [SerializeField] private GameObject player;

    private SceneExitsManager exitsManager;
    private int destinationExitId;

    private bool developerSceneChange;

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

        fadeImage.color = new Color(
            fadeImage.color.r,
            fadeImage.color.g,
            fadeImage.color.b,
            0f
        );
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void ChangeScene(int sceneIndex, int destinationExitId)
    {
        this.destinationExitId = destinationExitId;

        fadeImage.color = new Color(
            fadeImage.color.r,
            fadeImage.color.g,
            fadeImage.color.b,
            1f
        );

        StartCoroutine(FadeCoroutine(sceneIndex));
    }
    private IEnumerator FadeCoroutine(int sceneIndex)
    {
        // Fade In: aparece la imagen
        yield return fadeImage.DOFade(1f, fadeTime)
            .SetEase(Ease.Linear)
            .WaitForCompletion();

        Debug.Log("Vamos a la escena " + sceneNames[sceneIndex]);

        // Cambiar de escena
        SceneManager.LoadScene(sceneNames[sceneIndex]);
    }


    public void ChangeSceneByName(string SceneName)
    {

        fadeImage.color = new Color(
            fadeImage.color.r,
            fadeImage.color.g,
            fadeImage.color.b,
            1f
        );

        StartCoroutine(FadeCoroutineByName(SceneName));
    }

    private IEnumerator FadeCoroutineByName(string sceneName)
    {
        // Fade In: aparece la imagen
        yield return fadeImage.DOFade(1f, fadeTime)
            .SetEase(Ease.Linear)
            .WaitForCompletion();

        Debug.Log("Vamos a la escena " + sceneName);
        if (sceneName.Equals("")) {
            sceneName = "Tutorial2";
        }

        // Cambiar de escena
        SceneManager.LoadScene(sceneName);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("Escena " + scene.name + " Cargada");

        exitsManager = FindFirstObjectByType<SceneExitsManager>();

        // Comprobar si existe un gestor de salidas
        if (exitsManager != null)
        {
            Transform exitPosition;

            if (developerSceneChange)
            {
                exitPosition = exitsManager.GetFirstSceneExitPosition();
            }
            else
            {
                exitPosition = exitsManager.GetSceneExitPosition(destinationExitId);
            }


            if (exitPosition != null && player != null)
            {
                player.transform.position = exitPosition.position;

            }
            else
            {
                Debug.LogWarning("No se encuentra la salida con ID: " + destinationExitId);
            }
        }

        developerSceneChange = false;

        // Fade Out: desaparece la imagen
        fadeImage.DOFade(0f, fadeTime * 2);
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

        developerSceneChange = true;

        ChangeSceneByName(sceneName);
    }
}
