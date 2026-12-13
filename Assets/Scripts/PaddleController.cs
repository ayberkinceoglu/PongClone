using UnityEngine;
using UnityEngine.InputSystem;

public class PaddleController : MonoBehaviour
{
    [SerializeField] private InputAction paddleMove;
    [SerializeField] private float paddleSpeed;
    [SerializeField] private float minY;
    [SerializeField] private float maxY;

    private Rigidbody2D paddleRb;
    private float paddleAxis;
    private Vector2 paddleStartPos;
    private bool canMove = true;

    private void Awake()
    {
        paddleRb = GetComponent<Rigidbody2D>();
        paddleStartPos = paddleRb.position;
    }

    void Start()
    {
        paddleMove.Enable();
    }

    void Update()
    {
        paddleAxis = canMove ? paddleMove.ReadValue<float>() : 0f;
    }

    private void FixedUpdate()
    {
        float newY = paddleRb.position.y + paddleAxis * paddleSpeed * Time.fixedDeltaTime;
        newY = Mathf.Clamp(newY, minY, maxY);
        paddleRb.MovePosition(new Vector2(paddleRb.position.x, newY));
    }

    public void ResetPosition()
    {
        paddleRb.position = paddleStartPos;
    }

    public void SetCanMove(bool value)
    {
        canMove = value;
    }
}