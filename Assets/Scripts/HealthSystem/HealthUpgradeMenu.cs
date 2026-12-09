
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
		if (healthContainer == null)
			healthContainer = transform.Find("HealthText/HealthContainer");

		if (attackContainer == null)
			attackContainer = transform.Find("AttackText/AttackContainer");

		if (numberOfUpgradesText == null)
			numberOfUpgradesText = transform.Find("UpgradesImage/UpgradesText").GetComponent<TextMeshProUGUI>();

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
    /// Crea una ranura bloqueada de vida.
    /// </summary>
    /// <summary>
    /// Crea una ranura bloqueada de vida y muestra su coste.
    /// </summary>
    private void CreateLockedHealthPoint(int index)
    {
        Button lockedPoint = Instantiate(
            lockedPointPrefab, healthContainer, false);

        int cost = characterStats.GetHealthUpgradeCost(
            initialHealthUpgradeCost,
            healthUpgradeCostIncrease
        ) + index * healthUpgradeCostIncrease;

        TextMeshProUGUI costText = lockedPoint.transform
            .Find("XPImage/XPText").GetComponent<TextMeshProUGUI>();

        costText.text = cost.ToString();

        lockedPoint.onClick.AddListener(UpgradeHealth);

        // Solo se puede comprar la primera mejora pendiente.
        lockedPoint.interactable = index == 0;

        if (healthUpgradeButton != null)
            healthUpgradeButton.transform.SetAsLastSibling();
    }

    /// <summary>
    /// Crea una ranura bloqueada de ataque.
    /// </summary>
    /// <summary>
    /// Crea una ranura bloqueada de ataque y muestra su coste.
    /// </summary>
    private void CreateLockedAttackPoint(int index)
    {
        Button lockedPoint = Instantiate(
            lockedPointPrefab, attackContainer, false);

        int cost = characterStats.GetAttackUpgradeCost(
            initialAttackUpgradeCost,
            attackUpgradeCostIncrease
        ) + index * attackUpgradeCostIncrease;

        TextMeshProUGUI costText = lockedPoint.transform
            .Find("XPImage/XPText").GetComponent<TextMeshProUGUI>();

        costText.text = cost.ToString();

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
        if (!characterStats.ReserveAttackUpgrade())
            return;

        CreateLockedAttackPoint(
            characterStats.PendingAttackUpgrades - 1);

        RefreshUpgradeButtons();
    }

    private void GenerateHealthPoints(float maxHealth)
	{
		int amount = Mathf.CeilToInt(maxHealth);

		for (int i = 0; i < amount; i++)
		{
			Instantiate(healthPointPrefab, healthContainer, false);
		}
	}

	private void GenerateAttackPoints(float attackDamage)
	{
		int amount = Mathf.CeilToInt(attackDamage);

		for (int i = 0; i < amount; i++)
		{
			Instantiate(attackPointPrefab, attackContainer, false);
		}
	}

	private void RefreshUpgradeButtons()
	{
		bool hasTokens = characterStats.HealthUpgradeTokens > 0;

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

        AudioController.Instance.PlayPlayerInteraction(
            PlayerInteractionSFX.UpgradePoints);
    }

    /// <summary>
    /// Compra una mejora de ataque pendiente consumiendo experiencia.
    /// </summary>
    public void UpgradeAttack()
    {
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

        AudioController.Instance.PlayPlayerInteraction(
            PlayerInteractionSFX.UpgradePoints);
    }

    private void CreateUpgradeButtons()
    {
        healthUpgradeButton = null;
        attackUpgradeButton = null;

        if (characterStats.HealthUpgradeTokens <= 0)
            return;

        healthUpgradeButton = Instantiate(
            upgradeButtonPrefab, healthContainer, false);

        attackUpgradeButton = Instantiate(
            upgradeButtonPrefab, attackContainer, false);

        healthUpgradeButton.onClick.AddListener(UnlockHealthUpgrade);
        attackUpgradeButton.onClick.AddListener(UnlockAttackUpgrade);
    }
}
