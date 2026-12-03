using System;
using UnityEngine;
using UnityEngine.UI;

public class OptionsController : MonoBehaviour
{
    /*[SerializeField] public GameObject PanelOptionsRebindingKeyboard;
    [SerializeField] public GameObject PanelOptionsRebindingController;
    [SerializeField] public GameObject PanelOptionsGeneral;*/

    [SerializeField] public Button ButtonExitFromOptionsRebindingKeyboard;
    [SerializeField] public Button ButtonExitFromOptionsRebindingController;
    [SerializeField] public Button ButtonExitFromOptions;

    [SerializeField] public Button ButtonControlRebindingsController;
    [SerializeField] public Button ButtonControlRebindingsKeyboard;
    [SerializeField] public Button ButtonOptionsGenerals;


    private void Start()
    {
        ButtonControlRebindingsController.onClick.AddListener(ActivateButtonReturnController);
        ButtonControlRebindingsKeyboard.onClick.AddListener(AtivateBUttonReturnKeyboard);
        ButtonOptionsGenerals.onClick.AddListener(ActivateButtonReturnGeneralOptions);
    }

    private void ActivateButtonReturnGeneralOptions()
    {
        ButtonExitFromOptions.gameObject.SetActive(true);
        ButtonExitFromOptionsRebindingKeyboard.gameObject.SetActive(false);
        ButtonExitFromOptionsRebindingController.gameObject.SetActive(false);
    }

    private void AtivateBUttonReturnKeyboard()
    {
        ButtonExitFromOptions.gameObject.SetActive(false);
        ButtonExitFromOptionsRebindingKeyboard.gameObject.SetActive(true);
        ButtonExitFromOptionsRebindingController.gameObject.SetActive(false);
    }

    private void ActivateButtonReturnController()
    {
        ButtonExitFromOptions.gameObject.SetActive(false);
        ButtonExitFromOptionsRebindingKeyboard.gameObject.SetActive(false);
        ButtonExitFromOptionsRebindingController.gameObject.SetActive(true);
    }

    
}