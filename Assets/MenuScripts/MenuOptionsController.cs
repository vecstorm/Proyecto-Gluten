using UnityEngine;
using UnityEngine.UI;

public class MenuOptionsController : MonoBehaviour
{
    [SerializeField] Button generalOptionsButton;
    [SerializeField] Button rebindingOptionsButton;

    [SerializeField] GameObject CanvasGeneral;
    [SerializeField] GameObject CanvasRebinding;
    [SerializeField] GameObject keyboardRebinding;
    [SerializeField] GameObject controllerRebinding;

    [SerializeField] GameObject[] gameObjectsToDisable;

    public void SetPanelGeneralOptionsActive()
    {
        CanvasGeneral.SetActive(true);
        CanvasRebinding.SetActive(false);

        foreach (GameObject go in gameObjectsToDisable)
        {
            go.SetActive(true);
        }

        MenuButtonSelector selector = CanvasGeneral.GetComponentInChildren<MenuButtonSelector>(true);
        if (selector != null)
        {
            selector.SelectButton();
        }
            
        
    }

    public void SetPanelRebindingOptionsActive()
    {
        CanvasGeneral.SetActive(false);
        CanvasRebinding.SetActive(true);

        foreach (GameObject go in gameObjectsToDisable)
        {
            go.SetActive(false);
        }


        MenuButtonSelector selector = CanvasRebinding.GetComponentInChildren<MenuButtonSelector>(true);
        if (selector != null)
            selector.SelectButton();
    }

    public void SetPanelKeyboardRebindingActive()
    {
        keyboardRebinding.SetActive(true);
        controllerRebinding.SetActive(false);

        MenuButtonSelector selector = keyboardRebinding.GetComponentInChildren<MenuButtonSelector>(true);
        if (selector != null)
            selector.SelectButton();
    }

    public void SetPanelControllerRebindingActive()
    {
        keyboardRebinding.SetActive(false);
        controllerRebinding.SetActive(true);

        MenuButtonSelector selector = controllerRebinding.GetComponentInChildren<MenuButtonSelector>(true);
        if (selector != null)
            selector.SelectButton();
    }
}
