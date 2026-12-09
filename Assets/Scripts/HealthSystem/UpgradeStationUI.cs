using UnityEngine;
using UnityEngine.UI;

public class UpgradeStationUI : MonoBehaviour
{
    #region Variables

    private bool playerNearby;

    [Header("Player References")]

    [SerializeField] private PlayerInputs playerInputs;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private CharacterStats characterStats;

    [Header("UI References")]

    [SerializeField] public GameObject upgradePanel;
    [SerializeField] private HealthUpgradeMenu healthUpgradeMenu;
    [SerializeField] private Button closeUpgradeButton;

    [Header("Checkpoint")]

    [SerializeField] private CheckpointInteract checkpointInteract;

    #endregion

    #region Unity Callbacks

    private void Awake()
    {
        if (playerInputs == null)
            playerInputs = FindFirstObjectByType<PlayerInputs>();

        if (playerController == null)
            playerController = FindFirstObjectByType<PlayerController>();

        if (healthUpgradeMenu == null)
            healthUpgradeMenu = FindFirstObjectByType<HealthUpgradeMenu>();

        if (characterStats == null)
            characterStats = FindFirstObjectByType<CharacterStats>();

        GameObject canvasObject = GameObject.Find("MejoraCanvas");

        if (canvasObject != null)
        {
            if (upgradePanel == null)
                upgradePanel = canvasObject.transform
                    .Find("UpgradePanel")?.gameObject;

            if (closeUpgradeButton == null)
                closeUpgradeButton = canvasObject.transform
                    .Find("UpgradePanel/CloseButton")
                    ?.GetComponent<Button>();
        }
    }

    private void OnEnable()
    {
        if (playerController != null)
            playerController.OnStateChanged += HandleStateChanged;

        if (closeUpgradeButton != null)
            closeUpgradeButton.onClick.AddListener(CloseUpgradePanel);
    }

    private void OnDisable()
    {
        if (playerController != null)
            playerController.OnStateChanged -= HandleStateChanged;

        if (closeUpgradeButton != null)
            closeUpgradeButton.onClick.RemoveListener(CloseUpgradePanel);
    }

    private void Start()
    {
        SetPanel(false, upgradePanel);
    }

    private void Update()
    {
        if (!playerNearby || playerController == null)
            return;

        bool playerSat =
            playerController.CurrentState == PlayerState.Sit;

        // Interacción inicial con la vela.
        if (!playerSat && playerInputs.ActionPressed)
        {
            playerInputs.ConsumeActionPressed();

            if (playerController.ChangeState(PlayerState.Sit))
            {
                AudioController.Instance.PlayPlayerInteraction(
                    PlayerInteractionSFX.SitAtSavePoint
                );

                checkpointInteract.ActivarCheckpoint();

                Debug.Log("El jugador se ha sentado en la estación");
            }
        }

        // Abrimos el menú únicamente mientras está sentado.
        if (playerController.CurrentState == PlayerState.Sit && playerInputs.ActionHold)
        {
            playerInputs.ConsumeActionHold();

            if (upgradePanel.activeSelf)
                CloseUpgradePanel();
            else
                OpenUpgradePanel();
        }
    }

    #endregion

    #region Triggers

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            Debug.Log("Te has alejado de la estación");

            CloseUpgradePanel();
        }
    }

    #endregion

    #region State Management

    /// <summary>
    /// Cierra el menú cuando el jugador abandona
    /// el estado de sentado.
    /// </summary>
    private void HandleStateChanged(
        PlayerState previousState,
        PlayerState newState)
    {
        if (playerNearby &&
            previousState == PlayerState.Sit &&
            newState != PlayerState.Sit)
        {
            CloseUpgradePanel();
        }
    }

    #endregion

    #region UI Management

    public void SetPanel(bool setPanel, GameObject panel)
    {
        if (panel != null)
            panel.SetActive(setPanel);
    }

    public void CloseUpgradePanel()
    {
        SetPanel(false, upgradePanel);
    }

    public void OpenUpgradePanel()
    {
        SetPanel(true, upgradePanel);
        healthUpgradeMenu.Initialize(characterStats.MaxHealth);
    }

    #endregion
}