using UnityEngine;

public class FinalBossPilotController : MonoBehaviour
{
    [SerializeField] private float impulseForce = 5f;
    [SerializeField] private LayerMask groundLayer;
    
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private bool hitGround;
    private Animator animator;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        float randomValue = Random.value;

        Vector3 direction = randomValue > 0.5f ? (Vector3.up + Vector3.right).normalized : (Vector3.up + Vector3.left).normalized;

        if (randomValue < 0.5)
        {
            spriteRenderer.flipX = true;
        }

        rb.AddForce(direction * impulseForce, ForceMode2D.Impulse);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 1f);
    }

    private void FixedUpdate()
    {
        if (!hitGround)
        {
            if(Physics2D.OverlapCircle(transform.position, 1f, groundLayer))
            {
                hitGround = true;

                animator.SetTrigger("Land");
            }
        }
    }
}
