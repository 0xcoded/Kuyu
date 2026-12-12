using UnityEngine;
using UnityEngine.InputSystem;

public class PlaverMovement : MonoBehaviour{
    private Rigidbody2D rigidBodyPlayer;
    public float speed = 5f;
    public float jumpForce = 5f;
    public Transform groundCheck;
    public Vector2 groundCheckSize = new Vector2(0.25f, 0.25f);
    public LayerMask groundLayer;
    private bool isGrounded;
    float xMovement, yVelocity;
    void Start()
    {
        rigidBodyPlayer = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        updateGroundedStatus();
    }

    public void PlayerMove(InputAction.CallbackContext context)
    {
        xMovement = context.ReadValue<Vector2>().x;
    }

    public void PlayerJump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded)
        {
            rigidBodyPlayer.linearVelocity = new Vector2(rigidBodyPlayer.linearVelocity.x, jumpForce);
        }
    }

    private void FixedUpdate()
    {
        yVelocity = rigidBodyPlayer.linearVelocity.y;
        rigidBodyPlayer.linearVelocity = new Vector2(xMovement * speed, yVelocity);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
    }

    void updateGroundedStatus()
    {
        isGrounded = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer);
    }
}
