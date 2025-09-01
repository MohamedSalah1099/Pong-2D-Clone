using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(AudioSource))]
public class Ball : MonoBehaviour
{
    public Racket LeftRacket;
    public RacketAI RightRacket;
    public Rigidbody2D ballRb;
    public float moveSpeed = 5f;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private LayerMask racketLayer;

    private AudioSource audioSource;

    void Awake()
    {
        if (ballRb == null) ballRb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();

        ballRb.gravityScale = 0f;
        ballRb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        ballRb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

  void Start() 
    {
        Vector2 initialDir = new Vector2(Random.value < 0.5f ? -1f : 1f, Random.Range(-0.5f, 0.5f)).normalized;
        ballRb.linearVelocity = initialDir * moveSpeed;
    }

    public void ServeBall(bool toRight = true)
    {
        Vector2 initialDir = new Vector2(toRight ? 1f : -1f, Random.Range(-0.5f, 0.5f)).normalized;
        ballRb.linearVelocity = initialDir * moveSpeed;
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (audioSource != null)
            audioSource.Play();

        int colLayer = collision.gameObject.layer;

        if (((1 << colLayer) & wallLayer.value) != 0)
        {
            if (collision.transform.position.x < 0f)
                RightRacket?.GetScore();
            else
                LeftRacket?.GetScore();

            ResetBall(collision.transform.position.x < 0f);
            return;
        }

        if (((1 << colLayer) & racketLayer.value) != 0)
            ReflectBall(collision);
    }

    private void ReflectBall(Collision2D collision)
    {
        float yOffset = transform.position.y - collision.transform.position.y;
        float racketHeight = collision.collider.bounds.size.y;
        float yNormalized = Mathf.Clamp(yOffset / racketHeight, -0.5f, 0.5f);

        float directionX = Mathf.Sign(ballRb.linearVelocity.x) * -1f;
        ballRb.linearVelocity = new Vector2(directionX, yNormalized) * moveSpeed;
    }

    private void ResetBall(bool serveRight)
    {
        transform.position = Vector3.zero;
        Vector2 dir = new Vector2(serveRight ? 1f : -1f, Random.Range(-0.5f, 0.5f)).normalized;
        ballRb.linearVelocity = dir * moveSpeed;
    }
}
