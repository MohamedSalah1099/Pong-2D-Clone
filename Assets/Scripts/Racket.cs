using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Racket : MonoBehaviour
{
    public float moveSpeed = 5f;
    public KeyCode moveUp = KeyCode.W;
    public KeyCode moveDown = KeyCode.S;
    public int score = 0;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void Update()
    {
        float move = 0f;
        if (Input.GetKey(moveUp)) move = 1f;
        if (Input.GetKey(moveDown)) move = -1f;

        rb.linearVelocity = new Vector2(0f, move * moveSpeed);

        // Keep paddle inside simple fixed vertical range
        if (transform.position.y > 4.5f) transform.position = new Vector3(transform.position.x, 4.5f, 0f);
        if (transform.position.y < -4.5f) transform.position = new Vector3(transform.position.x, -4.5f, 0f);
    }

    public void GetScore()
    {
        score++;
    }
}
