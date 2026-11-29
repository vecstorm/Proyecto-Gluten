
using UnityEngine;
using DG.Tweening;

public class TitleAnimation : MonoBehaviour
{
    [Header("Floating")]
    [SerializeField] private float floatAmount;
    [SerializeField] private float floatDuration;

    [Header("Rotation")]
    [SerializeField] private float rotationAmount;
    [SerializeField] private float rotationDuration;

    private Vector3 originalPosition;
    private Quaternion originalRotation;

    private Tween floatTween;
    private Tween rotationTween;

    private void Start()
    {
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;

        // Hace como q flota el titulo
        floatTween = transform.DOLocalMoveY(originalPosition.y + floatAmount, floatDuration).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);

        // Balanceo del titulo
        rotationTween = transform.DOLocalRotate(
            new Vector3(originalRotation.eulerAngles.x,originalRotation.eulerAngles.y,originalRotation.eulerAngles.z + rotationAmount),rotationDuration).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }

    private void OnDestroy()
    {
        floatTween?.Kill();
        rotationTween?.Kill();
    }
}
