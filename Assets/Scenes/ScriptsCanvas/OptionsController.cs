using UnityEngine;
using UnityEngine.UI;

public class OptionsController : MonoBehaviour
{
    [SerializeField] public GameObject PanelOptionsRebindingKeyboard;
    [SerializeField] public GameObject PanelOptionsRebindingController;
    [SerializeField] public GameObject PanelOptionsGeneral;

    [SerializeField] public Button ButtonExitFromOptionsRebindingKeyboard;
    [SerializeField] public Button ButtonExitFromOptionsRebindingController;
    [SerializeField] public Button ButtonExitFromOptions;

    private void Update()
    {
        if (PanelOptionsRebindingKeyboard.activeSelf)
        {
            ButtonExitFromOptions.gameObject.SetActive(false);
            ButtonExitFromOptionsRebindingKeyboard.gameObject.SetActive(true);
            ButtonExitFromOptionsRebindingController.gameObject.SetActive(false);
        }
        else if(PanelOptionsRebindingController.activeSelf)
        {
            ButtonExitFromOptions.gameObject.SetActive(false);
            ButtonExitFromOptionsRebindingKeyboard.gameObject.SetActive(false);
            ButtonExitFromOptionsRebindingController.gameObject.SetActive(true);

        }else
        {
            ButtonExitFromOptions.gameObject.SetActive(true);
            ButtonExitFromOptionsRebindingKeyboard.gameObject.SetActive(false);
            ButtonExitFromOptionsRebindingController.gameObject.SetActive(false);
        }
        
    }

    
}