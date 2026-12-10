
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] public GameObject mainMenuCanvas;
    [SerializeField] public GameObject optionCanvas;
    [SerializeField] public GameObject CreditMenu;

    [SerializeField] public GameObject exitPanel;

    // AÑADE ESTO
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
    }

    public void SetCanvasNotActive(GameObject canva)
    {
        canva.SetActive(false);
    }

    public void ChangeSceneToGame()
    {
        AudioController.Instance.PlayUI(UISFX.Play);
        Time.timeScale = 1f;
        SceneManager.LoadScene("Tutorial1");
    }

    public void ChangeSceneToMenus()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SceneMenus");
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}
