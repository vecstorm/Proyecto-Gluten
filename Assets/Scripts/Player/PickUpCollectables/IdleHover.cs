using System.Threading;
using UnityEngine;

public class IdleHover : MonoBehaviour
{
    private enum HOVER_STATE { UPWARDS, DOWNWARDS }

    [SerializeField] private float distance = 1f;
    [SerializeField] private float minDuration = 0.5f;
    [SerializeField] private float maxDuration = 1f;

    private HOVER_STATE state;

    private Vector3 originPosition;

    private Vector3 startPosition;

    private float time = 0f;

    private float duration;

    private void Start()
    {
        originPosition = transform.position;
        startPosition = originPosition;

        duration = Random.Range(minDuration, maxDuration);

        state = Random.value > 0.5f ? HOVER_STATE.UPWARDS : HOVER_STATE.DOWNWARDS;
    }

    private void Update()
    {
        Vector3 targetPosition;

        time += Time.deltaTime;

        float timer = time / duration;

        switch (state)
        {
            case HOVER_STATE.UPWARDS:
                targetPosition = new Vector3(originPosition.x, originPosition.y + distance, originPosition.z);
                transform.position = Vector3.Lerp(startPosition, targetPosition, timer);

                if (timer >= 1f)
                {
                    ChangeDirection(HOVER_STATE.DOWNWARDS);
                }

                break;

            case HOVER_STATE.DOWNWARDS:
                targetPosition = new Vector3(originPosition.x, originPosition.y - distance, originPosition.z);
                transform.position = Vector3.Lerp(startPosition, targetPosition, timer);

                if (timer >= 1f)
                {
                    ChangeDirection(HOVER_STATE.UPWARDS);
                }

                break;
        }
    }

    private void ChangeDirection(HOVER_STATE newState)
    {
        time = 0f;
        state = newState;
        startPosition = transform.position;
    }
}
