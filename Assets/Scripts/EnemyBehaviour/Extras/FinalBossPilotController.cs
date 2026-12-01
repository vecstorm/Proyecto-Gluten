using UnityEngine;

public class FinalBossPilotController : MonoBehaviour
{
    [SerializeField] private float impulseForce = 5f;

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        Vector3 direction = Random.value > 0.5f ? (Vector3.up + Vector3.right).normalized : (Vector3.up + Vector3.left).normalized;

        rb.AddForce(direction * impulseForce, ForceMode2D.Impulse);
    }
}
