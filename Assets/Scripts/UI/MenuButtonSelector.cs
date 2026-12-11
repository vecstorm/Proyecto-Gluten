using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuButtonSelector : MonoBehaviour
{
    [SerializeField] private Button buttonToSelect;

    public void SelectButton()
    {
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(buttonToSelect.gameObject);
    }

    public Button GetButtonToSelect()
    {
        return buttonToSelect;
    }
}