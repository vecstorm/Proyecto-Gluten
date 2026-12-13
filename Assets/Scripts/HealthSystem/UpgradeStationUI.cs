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
        if (healthUpgradeMenu == null)
            healthUpgradeMenu = FindFirstObjectByType<HealthUpgradeMenu>(FindObjectsInactive.Include);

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
        if (closeUpgradeButton != null)
            closeUpgradeButton.onClick.AddListener(CloseUpgradePanel);
    }

    private void OnDisable()
    {
        UnsubscribePlayerEvents();

        if (closeUpgradeButton != null)
            closeUpgradeButton.onClick.RemoveListener(CloseUpgradePanel);
    }

    private void Start()
    {
        SetPanel(false, upgradePanel);
    }

    private void Update()
    {
        if (!playerNearby || playerController == null || playerInputs == null)
            return;

        bool playerSat = playerController.CurrentState == PlayerState.Sit;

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
            BindPlayer(other.gameObject);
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

    #region Player Binding & State Management

    private void BindPlayer(GameObject playerObj)
    {
        UnsubscribePlayerEvents();

        // Busca en el objeto que entró o en su padre (por si el collider está en un hijo)
        playerController = playerObj.GetComponentInParent<PlayerController>();
        playerInputs = playerObj.GetComponentInParent<PlayerInputs>();
        characterStats = playerObj.GetComponentInParent<CharacterStats>();

        if (playerController != null)
        {
            playerController.OnStateChanged += HandleStateChanged;
        }
    }

    private void UnsubscribePlayerEvents()
    {
        if (playerController != null)
        {
            playerController.OnStateChanged -= HandleStateChanged;
        }
    }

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

        if (healthUpgradeMenu != null && characterStats != null)
        {
            healthUpgradeMenu.Initialize(characterStats.MaxHealth);
        }
    }

    #endregion
}
