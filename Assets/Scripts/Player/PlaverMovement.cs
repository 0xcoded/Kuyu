using UnityEngine;
using UnityEngine.InputSystem;

public class PlaverMovement : MonoBehaviour
{
    public Rigidbody2D rigidBodyPlayer;
    public float speed = 5f;
    float horizontalMovement;
    void Start()
    {
        rigidBodyPlayer = GetComponent<Rigidbody2D>();
    }

    public void PlayerMove(InputAction.CallbackContext context)
    {
        horizontalMovement = context.ReadValue<Vector2>().x;
    }

    private void FixedUpdate()
    {
        rigidBodyPlayer.linearVelocity = new Vector2(horizontalMovement * speed, rigidBodyPlayer.linearVelocity.y);
    }

}
