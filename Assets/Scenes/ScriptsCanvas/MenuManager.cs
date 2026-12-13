
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] public GameObject mainMenuCanvas;
    [SerializeField] public GameObject optionCanvas;
    [SerializeField] public GameObject CreditMenu;
    //public GameObject Player;

    [SerializeField] private string newGameSceneName = "Tutorial1";
    [SerializeField] private string menuSceneName = "SceneMenus";

    private bool isTransitioning;

    private void OnEnable()
    {
        // Por si se vuelve a activar el men�, libera el bloqueo de transici�n
        isTransitioning = false;
    }

    [SerializeField] public GameObject exitPanel;

    // A�ADE ESTO
    private IEnumerator Start()
    {
        yield return null;

        MenuButtonSelector selector =
            mainMenuCanvas.GetComponentInChildren<MenuButtonSelector>(true);

        if (selector != null)
            selector.SelectButton();
    }

   

    public void CancelExit()
    {
        exitPanel.SetActive(false);

        MenuButtonSelector selector =
            mainMenuCanvas.GetComponentInChildren<MenuButtonSelector>(true);

        if (selector != null)
            selector.SelectButton();
    }

    public void SetCanvasActive(GameObject canva)
    {
        canva.SetActive(true);

        MenuButtonSelector selector = canva.GetComponentInChildren<MenuButtonSelector>(true);

        if (selector != null)
            selector.SelectButton();
        if (canva != null)
        {
            canva.SetActive(true);
        }
    }

    public void SetCanvasNotActive(GameObject canva)
    {
        if (canva != null)
        {
            canva.SetActive(false);
        }
    }

    // Inicia partida nueva en la escena inicial
    public void ChangeSceneToGame()
    {
        if (isTransitioning) return;
        isTransitioning = true;

        Time.timeScale = 1f;

        if (AudioController.Instance != null)
        {
            AudioController.Instance.PlayUI(UISFX.Play);
        }

        if (ChangeSceneManager.Instance != null)
        {
            ChangeSceneManager.Instance.ChangeSceneByName(newGameSceneName);
        }
        else
        {
            SceneManager.LoadScene(newGameSceneName);
        }
    }

    // Carga la partida guardada si existe; si no, empieza partida nueva
    public void LoadSavedGame()
    {
        if (isTransitioning) return;

        //DontDestroyOnLoad(Player);
        Time.timeScale = 1f;
        GameSave.LoadFromDisk();

        if (GameSave.data == null || !GameSave.data.hasSave)
        {
            Debug.LogWarning("No hay partida guardada para cargar. Iniciando nueva partida.");
            ChangeSceneToGame();
            return;
        }

        isTransitioning = true;

        if (AudioController.Instance != null)
        {
            AudioController.Instance.PlayUI(UISFX.Play);
        }

        string targetScene = string.IsNullOrEmpty(GameSave.data.sceneName)
            ? newGameSceneName
            : GameSave.data.sceneName;

        if (ChangeSceneManager.Instance != null)
        {
            ChangeSceneManager.Instance.LoadSavedGameScene(targetScene);
        }
        else
        {
            SceneManager.LoadScene(targetScene);
        }
    }

    public void ChangeSceneToMenus()
    {
        if (isTransitioning) return;
        isTransitioning = true;

        Time.timeScale = 1f;

        if (ChangeSceneManager.Instance != null)
        {
            ChangeSceneManager.Instance.ChangeSceneByName(menuSceneName);
        }
        else
        {
            SceneManager.LoadScene(menuSceneName);
        }
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}