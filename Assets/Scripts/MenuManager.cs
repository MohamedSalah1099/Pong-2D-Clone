using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public Racket playerRacket;
    public RacketAI aiRacket;
    public Ball ball;

    public Text playerScoreText;
    public Text aiScoreText;

    void Update()
    {
        // Update score UI every frame
        if (playerScoreText != null) playerScoreText.text = playerRacket.score.ToString();
        if (aiScoreText != null) aiScoreText.text = aiRacket.score.ToString();
    }

    // Call this to reset ball and paddles (after a score)
    public void ResetGame()
    {
        // Reset ball to center
        ball.transform.position = Vector3.zero;
        ball.ballRb.linearVelocity = Vector2.zero;

        // Reset paddles to initial positions
        playerRacket.transform.position = new Vector3(-7f, 0f, 0f);
        aiRacket.transform.position = new Vector3(7f, 0f, 0f);

        // Serve ball to random side
        ball.ServeBall(Random.value < 0.5f); // random left or right

    }

    // Optional: call this to start a new match
    public void StartGame()
    {
        playerRacket.score = 0;
        aiRacket.score = 0;
        ResetGame();
    }
}
