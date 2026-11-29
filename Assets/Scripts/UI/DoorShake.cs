
using UnityEngine;
using DG.Tweening;
using System.Collections;

public class DoorShake : MonoBehaviour
{
    [Header("Shake Settings")]
    [SerializeField] private float shakeDuration;
    [SerializeField] private float shakeStrength;
    [SerializeField] private int vibrato;

    [Header("Time Between Shakes")]
    [SerializeField] private float minWaitTime;
    [SerializeField] private float maxWaitTime;

    private Tween shakeTween;

    private void Start()
    {
        StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine()
    {
        while (true)
        {
            // Esperar un tiempo random
            yield return new WaitForSeconds(Random.Range(minWaitTime, maxWaitTime));

            // Hacer temblar la puerta
            shakeTween = transform.DOShakeRotation(shakeDuration,new Vector3(0, 0, shakeStrength), vibrato, 90, false);
        }
    }

    private void OnDestroy()
    {
        shakeTween?.Kill();
    }
}
