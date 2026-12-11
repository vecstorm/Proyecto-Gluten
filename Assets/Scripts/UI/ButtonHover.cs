
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class ButtonHover : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    ISelectHandler,
    IDeselectHandler
{
    [Header("Hover")]
    [SerializeField] private float scaleMultiplier = 1.1f;
    [SerializeField] private float animationDuration = 0.2f;

    [Header("Punch Scale")]
    [SerializeField] private float punchScale = 0.1f;
    [SerializeField] private float punchDuration = 0.3f;

    private Vector3 originalScale;
    private Tween scaleTween;

    private bool isPointerOver;
    private bool isSelected;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    private void OnEnable()
    {
        isPointerOver = false;
        isSelected = false;
    }

    // MOUSE ENTER
    public void OnPointerEnter(PointerEventData eventData)
    {
        AudioController.Instance.PlayUI(UISFX.ButtonHover);

        isPointerOver = true;
        PlayHoverAnimation();
    }

    // MOUSE EXIT
    public void OnPointerExit(PointerEventData eventData)
    {
        isPointerOver = false;
        UpdateVisualState();
    }

    // CLICK
    public void OnPointerDown(PointerEventData eventData)
    {
        AudioController.Instance.PlayUI(UISFX.ButtonClick);

        scaleTween?.Kill();

        scaleTween = transform
            .DOPunchScale(Vector3.one * punchScale, punchDuration, 8, 0.8f)
            .SetUpdate(true);
    }

    // EVENTSYSTEM SELECT
    public void OnSelect(BaseEventData eventData)
    {
        if (isSelected) return;

        isSelected = true;

        if (!isPointerOver)
            AudioController.Instance.PlayUI(UISFX.ButtonHover);

        PlayHoverAnimation();
    }

    // EVENTSYSTEM DESELECT
    public void OnDeselect(BaseEventData eventData)
    {
        isSelected = false;
        UpdateVisualState();
    }

    private void PlayHoverAnimation()
    {
        scaleTween?.Kill();

        scaleTween = transform
            .DOScale(originalScale * scaleMultiplier, animationDuration)
            .SetEase(Ease.OutBack)
            .SetUpdate(true);
    }

    private void UpdateVisualState()
    {
        scaleTween?.Kill();

        Vector3 targetScale = (isPointerOver || isSelected)
            ? originalScale * scaleMultiplier
            : originalScale;

        scaleTween = transform
            .DOScale(targetScale, animationDuration)
            .SetEase(Ease.OutBack)
            .SetUpdate(true);
    }

    private void OnDisable()
    {
        scaleTween?.Kill();
        transform.localScale = originalScale;

        isPointerOver = false;
        isSelected = false;
    }
}
