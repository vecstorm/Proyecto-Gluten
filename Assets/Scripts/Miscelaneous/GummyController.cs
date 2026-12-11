using System.Collections;
using UnityEngine;

public class GummyController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private int initialDirection = 1;
    [SerializeField] private float minDeathTime = 3f;
    [SerializeField] private float maxDeathTime = 7f;
    [SerializeField] private LayerMask collisionLayer;

    private Animator animator;
    private SpriteRenderer sp;
    private Rigidbody2D rb;
    private int direction;
    private bool isDead = false;
    private bool canMove = false;

    private void Start()
    {
        animator = GetComponent<Animator>();
        sp = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        direction = initialDirection;

        ChangeSprite();
    }

    private void FixedUpdate()
    {
        if (isDead || !canMove) return;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction > 0 ? Vector3.right : Vector3.left, 0.5f, collisionLayer);

        if (hit.collider != null)
        {
            direction *= -1;
            ChangeSprite();
        }

        rb.linearVelocity = new Vector3(direction * speed, rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (canMove) return;

        if (collision.CompareTag("Player"))
        {
            canMove = true;
            StartCoroutine(WaitToDie());
            animator.SetTrigger("Walk");
            direction = TargetBehind(collision.transform.position);
            ChangeSprite();
        }
    }

    private void ChangeSprite()
    {
        if (direction > 0)
        {
            sp.flipX = false;
        }
        else
        {
            sp.flipX = true;
        }
    }

    private IEnumerator WaitToDie()
    {
        yield return new WaitForSeconds(Random.Range(minDeathTime, maxDeathTime));

        ActivateDeath();
    }

    private void ActivateDeath()
    {
        animator.SetTrigger("Death");
        isDead = true;
    }

    private void DisableObject()
    {
        gameObject.SetActive(false);
    }

    protected int TargetBehind(Vector3 targetPosition)
    {
        float deltaX = targetPosition.x - transform.position.x;

        return deltaX < 0 ? 1 : -1;
    }
}
