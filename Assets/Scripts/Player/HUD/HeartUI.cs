using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Gestiona la representación visual de un corazón.
/// </summary>
public class HeartUI : MonoBehaviour
{
    #region References

    [Header("References")]

    [SerializeField] private Image heartImage;

    [Header("Heart Sprites")]

    [SerializeField] private Sprite fullHeartSprite;
    [SerializeField] private Sprite halfHeartSprite;
    [SerializeField] private Sprite emptyHeartSprite;

    #endregion

    #region Public Methods

    /// <summary>
    /// Actualiza el sprite según el porcentaje de vida del corazón.
    /// </summary>
    public void SetFill(float amount)
    {
        amount = Mathf.Clamp01(amount);

        if (amount >= 1f)
        {
            heartImage.sprite = fullHeartSprite;
        }
        else if (amount > 0f)
        {
            heartImage.sprite = halfHeartSprite;
        }
        else
        {
            heartImage.sprite = emptyHeartSprite;
        }
    }

    #endregion
}