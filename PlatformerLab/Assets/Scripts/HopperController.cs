using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class HopperController : MonoBehaviour
{
    [Header("Hopping")]
    [SerializeField] private float waitTime = 1.2f;       // pause between hops
    [SerializeField] private float hopForce = 9f;         // upward speed
    [SerializeField] private float hopSpeed = 3f;         // forward speed during the hop

    [Header("Sensors")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float edgeCheckForward = 1.5f;  // how far ahead to look for ground
    [SerializeField] private float wallCheckDistance = 0.6f;

    [Header("Stomp")]
    [SerializeField] private float stompBounce = 10f;
    [SerializeField] private int stompPoints = 200;
    [SerializeField] private AudioClip stompClip;

    private Rigidbody2D rb;
    private BoxCollider2D col;
    private SpriteRenderer spriteRenderer;
    private int direction = 1;
    private float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        timer = waitTime;
    }

    void FixedUpdate()
    {
        bool grounded = Physics2D.Raycast(
            col.bounds.center, Vector2.down, col.bounds.extents.y + 0.1f, groundLayer).collider != null;

        // Only act when standing on the ground and not rising.
        if (!grounded || rb.linearVelocity.y > 0.01f) return;

        // Stand still while waiting.
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        timer -= Time.fixedDeltaTime;
        if (timer > 0f) return;

        timer = waitTime;

        // Turn around if there is a wall in front or no ground where we would land.
        Vector2 origin = col.bounds.center;
        bool wallAhead = Physics2D.Raycast(
            origin, Vector2.right * direction, wallCheckDistance, groundLayer).collider != null;
        bool groundAhead = Physics2D.Raycast(
            origin + new Vector2(direction * edgeCheckForward, 0f), Vector2.down, 3f, groundLayer).collider != null;

        if (wallAhead || !groundAhead)
        {
            direction *= -1;
            spriteRenderer.flipX = direction < 0;
        }

        rb.linearVelocity = new Vector2(direction * hopSpeed, hopForce);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player")) return;

        if (collision.transform.position.y > transform.position.y + 0.5f)
        {
            Rigidbody2D playerBody = collision.rigidbody;
            playerBody.linearVelocity = new Vector2(playerBody.linearVelocity.x, stompBounce);
            GameManager.Instance.AddScore(stompPoints);
            AudioManager.Instance.PlaySfx(stompClip);
            Destroy(gameObject);
        }
        else
        {
            GameManager.Instance.PlayerDied();
        }
    }
}