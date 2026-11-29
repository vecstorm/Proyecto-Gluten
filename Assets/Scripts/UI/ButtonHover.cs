
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    [Header("Hover")]
    [SerializeField] private float scaleMultiplier;
    [SerializeField] private float animationDuration;

    [Header("Punch Scale")]
    [SerializeField] private float punchScale;
    [SerializeField] private float punchDuration;

    private Vector3 originalScale;
    private Tween scaleTween;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        AudioController.Instance.PlayUI(UISFX.ButtonHover);

        scaleTween?.Kill();

        scaleTween = transform.DOScale(originalScale * scaleMultiplier, animationDuration).SetEase(Ease.OutBack).SetUpdate(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        scaleTween?.Kill();

        scaleTween = transform.DOScale(originalScale, animationDuration).SetEase(Ease.OutBack).SetUpdate(true);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        AudioController.Instance.PlayUI(UISFX.ButtonClick);

        scaleTween?.Kill();

        scaleTween = transform.DOPunchScale(Vector3.one * punchScale, punchDuration,8, 0.8f).SetUpdate(true);
    }

    private void OnDisable()
    {
        scaleTween?.Kill();
        transform.localScale = originalScale;
    }
}
