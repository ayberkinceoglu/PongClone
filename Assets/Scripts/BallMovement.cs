using UnityEngine;

public class BallMovement : MonoBehaviour
{
    [SerializeField] private float startSpeed = 8f;
    [SerializeField] private float speedIncrease = 2f;
    [SerializeField] private float topSpeed = 20f;
    [SerializeField] private GameManager gameManager;

    [SerializeField] private AudioClip paddleHitClip;
    [SerializeField] private AudioClip wallHitClip;
    [SerializeField] private AudioClip goalClip;

    private AudioSource audioSource;

    private Rigidbody2D ballRb;
    private float currentSpeed;

    private void Awake()
    {
        ballRb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    public void LaunchBall()
    {
        currentSpeed = startSpeed;
        float randomX = Random.Range(0, 2) == 0 ? -1f : 1f;
        float randomY = Random.Range(-0.5f, 0.5f);
        Vector2 ballDirection = new Vector2(randomX, randomY).normalized;
        ballRb.linearVelocity = ballDirection * currentSpeed;
    }

    public void StopAndCenter()
    {
        ballRb.linearVelocity = Vector2.zero;
        ballRb.position = Vector2.zero;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Paddle"))
        {
            currentSpeed = Mathf.Min(currentSpeed + speedIncrease, topSpeed);
            ballRb.linearVelocity = ballRb.linearVelocity.normalized * currentSpeed;
            audioSource.PlayOneShot(paddleHitClip);
        }
        else if (collision.gameObject.CompareTag("Wall"))
        {
            audioSource.PlayOneShot(wallHitClip);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("GoalLineLeft"))
        {
            gameManager.AddScoreToRight();
            audioSource.PlayOneShot(goalClip);
        }
        else if (collision.gameObject.CompareTag("GoalLineRight"))
        {
            gameManager.AddScoreToLeft();
            audioSource.PlayOneShot(goalClip);

        }
    }
}