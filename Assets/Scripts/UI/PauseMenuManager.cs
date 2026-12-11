
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuPauseManager : MonoBehaviour
{
    public static MenuPauseManager Instance;

    [SerializeField] private GameObject pauseMenu;

    private bool isPaused = false;

    [SerializeField] private GameObject imageToDisable;

    [SerializeField] private GameObject optionsPanel;

    PlayerInputs playerInputs;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().name == "SceneMenus")
            return;

        if (optionsPanel != null && optionsPanel.activeInHierarchy)
            return;

        if (playerInputs == null)
            playerInputs = FindAnyObjectByType<PlayerInputs>();

        if (playerInputs.PausePressed)
        {
            playerInputs.ConsumePausePressed();
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        if (pauseMenu == null) return;

        imageToDisable = GameObject.FindGameObjectWithTag("ImageToDisable");

        if (imageToDisable != null)
        {
            imageToDisable.SetActive(false);
        }

        pauseMenu.SetActive(true);

        // Buscar el selector aunque estuviera desactivado
        MenuButtonSelector selector = pauseMenu.GetComponentInChildren<MenuButtonSelector>(true);

        if (selector != null)
        {
            selector.SelectButton();
        }

        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame()
    {

        if (imageToDisable != null)
        {
            imageToDisable.SetActive(true);
        }

        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    public void ReturnToGameMenu()
    {
        SceneManager.LoadScene("SceneMenus");


    }

    public void SetCanvasActive(GameObject canva)
    {
        canva.SetActive(true);

        MenuButtonSelector selector = canva.GetComponentInChildren<MenuButtonSelector>(true);

        if (selector != null)
            selector.SelectButton();
    }


    public void SetCanvasNotActive(GameObject canva)
    {
        canva.SetActive(false);
    }

}
