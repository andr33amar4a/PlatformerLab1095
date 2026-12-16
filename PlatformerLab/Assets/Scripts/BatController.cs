using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BatController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float patrolDistance = 4f;   // how far it flies each way from its start

    [Header("Bobbing")]
    [SerializeField] private float bobHeight = 0.5f;
    [SerializeField] private float bobSpeed = 3f;

    [Header("Stomp")]
    [SerializeField] private float stompBounce = 10f;
    [SerializeField] private int stompPoints = 150;
    [SerializeField] private AudioClip stompClip;

    private Rigidbody2D rb;
    private Collider2D col;
    private Vector2 startPosition;
    private float xOffset;
    private float time;
    private int direction = 1;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
    }

    void Start()
    {
        startPosition = rb.position;
    }

    void FixedUpdate()
    {
        time += Time.fixedDeltaTime;
        xOffset += direction * moveSpeed * Time.fixedDeltaTime;

        if (Mathf.Abs(xOffset) >= patrolDistance)
        {
            xOffset = Mathf.Sign(xOffset) * patrolDistance;
            direction *= -1;
        }

        float y = startPosition.y + Mathf.Sin(time * bobSpeed) * bobHeight;
        rb.MovePosition(new Vector2(startPosition.x + xOffset, y));
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player")) return;

        // Same rule as the Patroller: if the player is above us, it's a stomp.
        if (collision.collider.bounds.min.y > col.bounds.center.y)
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

    void OnDrawGizmosSelected()
    {
        Vector2 center = Application.isPlaying ? startPosition : (Vector2)transform.position;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(center + Vector2.left * patrolDistance, center + Vector2.right * patrolDistance);
    }
}