using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Gestiona la representación visual de la vida del jugador
/// mediante corazones generados dinámicamente.
/// </summary>
public class PlayerHealthUI : MonoBehaviour
{
    #region References

    [Header("Player References")]

    [SerializeField] private CharacterStats characterStats;

    [Header("Heart References")]

    [SerializeField] private HeartUI heartPrefab;
    [SerializeField] private Transform heartsContainer;

    #endregion

    #region Configuration

    [Header("Configuration")]

    [Tooltip("Cantidad de vida que representa cada corazón")]
    [SerializeField, Min(0.01f)]
    private float healthPerHeart = 2f;

    #endregion

    #region State

    /// <summary>
    /// Corazones actualmente generados en el HUD.
    /// </summary>
    private List<HeartUI> hearts = new List<HeartUI>();

    #endregion

    #region Unity Callbacks

    private void OnEnable()
    {
        if (characterStats == null)
            return;

        characterStats.OnHealthChanged += UpdateHealth;

        RefreshHealth();
    }

    private void Start()
    {
        RefreshHealth();
    }

    private void OnDisable()
    {
        if (characterStats != null)
            characterStats.OnHealthChanged -= UpdateHealth;
    }

    #endregion

    #region Health Management

    /// <summary>
    /// Actualiza la interfaz con la vida actual del jugador.
    /// </summary>
    private void RefreshHealth()
    {
        if (characterStats == null)
            return;

        UpdateHealth(
            characterStats.CurrentHealth,
            characterStats.MaxHealth
        );
    }

    /// <summary>
    /// Actualiza la cantidad de corazones y su relleno.
    /// </summary>
    private void UpdateHealth(float currentHealth, float maxHealth)
    {
        int requiredHearts = Mathf.CeilToInt(
            maxHealth / healthPerHeart
        );

        UpdateHeartCount(requiredHearts);

        currentHealth = Mathf.Clamp(
            currentHealth,
            0f,
            maxHealth
        );

        for (int i = 0; i < hearts.Count; i++)
        {
            float heartHealth =
                currentHealth - i * healthPerHeart;

            float fillAmount = Mathf.Clamp01(
                heartHealth / healthPerHeart
            );

            hearts[i].SetFill(fillAmount);
        }
    }

    /// <summary>
    /// Genera o elimina corazones según la vida máxima.
    /// </summary>
    private void UpdateHeartCount(int requiredHearts)
    {
        while (hearts.Count < requiredHearts)
        {
            HeartUI newHeart = Instantiate(
                heartPrefab,
                heartsContainer
            );

            hearts.Add(newHeart);
        }

        while (hearts.Count > requiredHearts)
        {
            int lastIndex = hearts.Count - 1;

            HeartUI heart = hearts[lastIndex];

            hearts.RemoveAt(lastIndex);

            heart.gameObject.SetActive(false);

            Destroy(heart.gameObject);
        }
    }

    #endregion
}