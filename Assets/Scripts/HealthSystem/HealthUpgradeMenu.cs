using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class HealthUpgradeMenu : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform healthContainer;
    [SerializeField] private Transform attackContainer;

    [Header("Prefabs")]
    [SerializeField] private Image healthPointPrefab;
    [SerializeField] private Image attackPointPrefab;
    [SerializeField] private Button lockedPointPrefab;
    [SerializeField] private Button upgradeButtonPrefab;

    private Button healthUpgradeButton;
    private Button attackUpgradeButton;

    [SerializeField] private PlayerCombat playerCombat;
    [SerializeField] private CharacterStats characterStats;

    [SerializeField] private int initialHealthUpgradeCost = 30;
    [SerializeField] private int healthUpgradeCostIncrease = 20;

    [SerializeField] private int initialAttackUpgradeCost = 30;
    [SerializeField] private int attackUpgradeCostIncrease = 20;

    [SerializeField] private TextMeshProUGUI numberOfUpgradesText;

    private void Awake()
    {
        EnsureReferences();
    }

    private void EnsureReferences()
    {
        if (healthContainer == null)
        {
            Transform t = transform.Find("HealthText/HealthContainer");
            if (t != null)
                healthContainer = t;
        }

        if (attackContainer == null)
        {
            Transform t = transform.Find("AttackText/AttackContainer");
            if (t != null)
                attackContainer = t;
        }

        if (numberOfUpgradesText == null)
        {
            Transform t = transform.Find("UpgradesImage/UpgradesText");
            if (t != null)
                numberOfUpgradesText = t.GetComponent<TextMeshProUGUI>();
        }

        if (playerCombat == null)
            playerCombat = FindFirstObjectByType<PlayerCombat>();

        if (characterStats == null)
            characterStats = FindFirstObjectByType<CharacterStats>();

        if (healthPointPrefab == null)
            healthPointPrefab = Resources.Load<Image>("UpgradePrefabs/RanuraUpgradeVida");

        if (attackPointPrefab == null)
            attackPointPrefab = Resources.Load<Image>("UpgradePrefabs/RanuraUpgradeDaño");

        if (lockedPointPrefab == null)
            lockedPointPrefab = Resources.Load<Button>("UpgradePrefabs/RanuraUpgradeLocked");

        if (upgradeButtonPrefab == null)
            upgradeButtonPrefab = Resources.Load<Button>("UpgradePrefabs/UpgradeButton");
    }

    public void Initialize(float maxHealth)
    {
        EnsureReferences();

        if (healthContainer == null || attackContainer == null || characterStats == null || playerCombat == null)
        {
            Debug.LogWarning("[HealthUpgradeMenu] Faltan referencias clave para inicializar el menú.", this);
            return;
        }

        // Limpiar imágenes anteriores.
        foreach (Transform child in healthContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        foreach (Transform child in attackContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        // Generar mejoras adquiridas.
        GenerateHealthPoints(maxHealth);
        GenerateAttackPoints(playerCombat.BasicAttackDamage);

        // Generar mejoras pendientes.
        GenerateLockedPoints();

        // Generar botones de desbloqueo.
        CreateUpgradeButtons();

        RefreshUpgradeButtons();
    }

    /// <summary>
    /// Genera las ranuras de mejora pendientes de comprar.
    /// </summary>
    private void GenerateLockedPoints()
    {
        if (characterStats == null)
            return;

        for (int i = 0; i < characterStats.PendingHealthUpgrades; i++)
        {
            CreateLockedHealthPoint(i);
        }

        for (int i = 0; i < characterStats.PendingAttackUpgrades; i++)
        {
            CreateLockedAttackPoint(i);
        }
    }

    /// <summary>
    /// Crea una ranura bloqueada de vida y muestra su coste.
    /// </summary>
    private void CreateLockedHealthPoint(int index)
    {
        if (lockedPointPrefab == null || healthContainer == null || characterStats == null)
            return;

        Button lockedPoint = Instantiate(
            lockedPointPrefab, healthContainer, false);

        int cost = characterStats.GetHealthUpgradeCost(
            initialHealthUpgradeCost,
            healthUpgradeCostIncrease
        ) + index * healthUpgradeCostIncrease;

        Transform xpText = lockedPoint.transform.Find("XPImage/XPText");
        if (xpText != null)
        {
            TextMeshProUGUI costText = xpText.GetComponent<TextMeshProUGUI>();
            if (costText != null)
                costText.text = cost.ToString();
        }

        lockedPoint.onClick.AddListener(UpgradeHealth);

        // Solo se puede comprar la primera mejora pendiente.
        lockedPoint.interactable = index == 0;

        if (healthUpgradeButton != null)
            healthUpgradeButton.transform.SetAsLastSibling();
    }

    /// <summary>
    /// Crea una ranura bloqueada de ataque y muestra su coste.
    /// </summary>
    private void CreateLockedAttackPoint(int index)
    {
        if (lockedPointPrefab == null || attackContainer == null || characterStats == null)
            return;

        Button lockedPoint = Instantiate(
            lockedPointPrefab, attackContainer, false);

        int cost = characterStats.GetAttackUpgradeCost(
            initialAttackUpgradeCost,
            attackUpgradeCostIncrease
        ) + index * attackUpgradeCostIncrease;

        Transform xpText = lockedPoint.transform.Find("XPImage/XPText");
        if (xpText != null)
        {
            TextMeshProUGUI costText = xpText.GetComponent<TextMeshProUGUI>();
            if (costText != null)
                costText.text = cost.ToString();
        }

        lockedPoint.onClick.AddListener(UpgradeAttack);

        // Solo se puede comprar la primera mejora pendiente.
        lockedPoint.interactable = index == 0;

        if (attackUpgradeButton != null)
            attackUpgradeButton.transform.SetAsLastSibling();
    }

    /// <summary>
    /// Desbloquea una ranura de vida consumiendo un token.
    /// </summary>
    public void UnlockHealthUpgrade()
    {
        if (characterStats == null)
            return;

        if (!characterStats.ReserveHealthUpgrade())
            return;

        CreateLockedHealthPoint(
            characterStats.PendingHealthUpgrades - 1);

        RefreshUpgradeButtons();
    }

    /// <summary>
    /// Desbloquea una ranura de ataque consumiendo un token.
    /// </summary>
    public void UnlockAttackUpgrade()
    {
        if (characterStats == null)
            return;

        if (!characterStats.ReserveAttackUpgrade())
            return;

        CreateLockedAttackPoint(
            characterStats.PendingAttackUpgrades - 1);

        RefreshUpgradeButtons();
    }

    private void GenerateHealthPoints(float maxHealth)
    {
        if (healthPointPrefab == null || healthContainer == null)
            return;

        int amount = Mathf.CeilToInt(maxHealth);

        for (int i = 0; i < amount; i++)
        {
            Instantiate(healthPointPrefab, healthContainer, false);
        }
    }

    private void GenerateAttackPoints(float attackDamage)
    {
        if (attackPointPrefab == null || attackContainer == null)
            return;

        int amount = Mathf.CeilToInt(attackDamage);

        for (int i = 0; i < amount; i++)
        {
            Instantiate(attackPointPrefab, attackContainer, false);
        }
    }

    private void RefreshUpgradeButtons()
    {
        if (characterStats == null)
            return;

        bool hasTokens = characterStats.HealthUpgradeTokens > 0;

        if (numberOfUpgradesText != null)
            numberOfUpgradesText.text = characterStats.HealthUpgradeTokens.ToString();

        if (healthUpgradeButton != null)
            healthUpgradeButton.gameObject.SetActive(hasTokens);

        if (attackUpgradeButton != null)
            attackUpgradeButton.gameObject.SetActive(hasTokens);
    }

    /// <summary>
    /// Compra una mejora de vida pendiente consumiendo experiencia.
    /// </summary>
    public void UpgradeHealth()
    {
        if (characterStats == null)
            return;

        if (characterStats.PendingHealthUpgrades <= 0)
            return;

        int cost = characterStats.GetHealthUpgradeCost(
            initialHealthUpgradeCost,
            healthUpgradeCostIncrease
        );

        if (characterStats.currentXp < cost)
            return;

        if (!characterStats.SpendXp(cost))
            return;

        characterStats.IncreaseMaxHealth(1f);
        characterStats.RegisterHealthUpgrade();
        characterStats.CompleteHealthUpgrade();

        Initialize(characterStats.MaxHealth);

        characterStats.FullHeal();

        if (AudioController.Instance != null)
        {
            AudioController.Instance.PlayPlayerInteraction(
                PlayerInteractionSFX.UpgradePoints);
        }
    }

    /// <summary>
    /// Compra una mejora de ataque pendiente consumiendo experiencia.
    /// </summary>
    public void UpgradeAttack()
    {
        if (characterStats == null || playerCombat == null)
            return;

        if (characterStats.PendingAttackUpgrades <= 0)
            return;

        int cost = characterStats.GetAttackUpgradeCost(
            initialAttackUpgradeCost,
            attackUpgradeCostIncrease
        );

        if (characterStats.currentXp < cost)
            return;

        if (!characterStats.SpendXp(cost))
            return;

        playerCombat.IncreaseBasicAttackDamage(1f);

        characterStats.RegisterAttackUpgrade();
        characterStats.CompleteAttackUpgrade();

        Initialize(characterStats.MaxHealth);

        if (AudioController.Instance != null)
        {
            AudioController.Instance.PlayPlayerInteraction(
                PlayerInteractionSFX.UpgradePoints);
        }
    }

    private void CreateUpgradeButtons()
    {
        healthUpgradeButton = null;
        attackUpgradeButton = null;

        if (characterStats == null || upgradeButtonPrefab == null)
            return;

        if (characterStats.HealthUpgradeTokens <= 0)
            return;

        if (healthContainer != null)
        {
            healthUpgradeButton = Instantiate(
                upgradeButtonPrefab, healthContainer, false);
            healthUpgradeButton.onClick.AddListener(UnlockHealthUpgrade);
        }

        if (attackContainer != null)
        {
            attackUpgradeButton = Instantiate(
                upgradeButtonPrefab, attackContainer, false);
            attackUpgradeButton.onClick.AddListener(UnlockAttackUpgrade);
        }
    }
}