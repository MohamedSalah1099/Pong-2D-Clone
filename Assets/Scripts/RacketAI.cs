using UnityEngine;

public class RacketAI : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Ball ball;

    public int score = 0;           // track AI score

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void Update()
    {
        if (ball == null) return;

        float move = 0f;
        if (ball.transform.position.y > transform.position.y + 0.1f) move = 1f;
        else if (ball.transform.position.y < transform.position.y - 0.1f) move = -1f;

        rb.linearVelocity = new Vector2(0f, move * moveSpeed);

        if (transform.position.y > 4.5f) transform.position = new Vector3(transform.position.x, 4.5f, 0f);
        if (transform.position.y < -4.5f) transform.position = new Vector3(transform.position.x, -4.5f, 0f);
    }

    public void GetScore()
    {
        score++;
    }
}
