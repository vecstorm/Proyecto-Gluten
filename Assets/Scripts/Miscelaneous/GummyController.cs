using System.Collections;
using UnityEngine;

[ExecuteAlways]
public class GummyController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private int initialDirection = 1;
    [SerializeField] private float minDeathTime = 3f;
    [SerializeField] private float maxDeathTime = 7f;
    [SerializeField] private LayerMask collisionLayer;

    [Header("Color:")]
    [SerializeField] private bool isPink = true;
    [SerializeField] private bool isMagenta = false;
    [SerializeField] private bool isPurple = false;

    [Header("Animation Color:")]
    [SerializeField] private RuntimeAnimatorController pink;
    [SerializeField] private RuntimeAnimatorController magenta;
    [SerializeField] private RuntimeAnimatorController purple;

    [Header("Inspector Sprite:")]
    [SerializeField] private Sprite pinkSprite;
    [SerializeField] private Sprite magentaSprite;
    [SerializeField] private Sprite purpleSprite;

    private Animator animator;
    private SpriteRenderer sp;
    private Rigidbody2D rb;
    private int direction;
    private bool isDead = false;
    private bool canMove = false;
    private int previousColor = 0;

    private void OnValidate()
    {
        if (sp == null) return;

        if (!isPink && !isMagenta && !isPurple)
        {
            isPink = true;
        }

        if (isPink && previousColor != 0)
        {
            sp.sprite = pinkSprite;

            isMagenta = false;
            isPurple = false;

            previousColor = 0;
        }
        else if (isMagenta && previousColor != 1)
        {
            sp.sprite = magentaSprite;

            isPink = false;
            isPurple = false;

            previousColor = 1;
        }
        else if (isPurple && previousColor != 2)
        {
            sp.sprite = purpleSprite;

            isPink = false;
            isMagenta = false;

            previousColor = 2;
        }
    }

    private void Start()
    {
        animator = GetComponent<Animator>();
        sp = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        direction = initialDirection;

        SetColor();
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

    private void SetColor()
    {
        if (isPink)
        {
            animator.runtimeAnimatorController = pink;
            return;
        }

        if (isMagenta)
        {
            animator.runtimeAnimatorController = magenta;
            return;
        }

        if (isPurple)
        {
            animator.runtimeAnimatorController = purple;
            return;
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
