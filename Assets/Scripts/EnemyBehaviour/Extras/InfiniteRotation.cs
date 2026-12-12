using UnityEngine;

public class InfiniteRotation : MonoBehaviour
{
    [Header("Axis Affected: ")]
    [SerializeField] private bool axisX = false;
    [SerializeField] private bool axisY = false;
    [SerializeField] private bool axisZ = true;

    [Header("Rotation Speed: ")]
    [SerializeField] private float speed = 6f;

    void Update()
    {
        float rotationSpeed = speed * Time.deltaTime;

        transform.Rotate(axisX ? rotationSpeed : 0, axisY ? rotationSpeed : 0, axisZ ? rotationSpeed : 0);
    }
}
