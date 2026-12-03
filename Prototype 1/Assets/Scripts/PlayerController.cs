using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    // Movement tuning (editable in inspector)
    public float speed = 5.0f;
    public float turnSpeed;
   
    // Input System action exposed in Inspector for binding (WASD/ Arrow Keys)
    public InputAction moveAction;
   
    // Current input value (x = left/right, y = forward/back), kept private for internal use
    private Vector2 moveInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Enables the MoveAction so it starts reading input
        moveAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        // Read 2d vector from the MoveAction (x: horziontal, y: vertical)
        moveInput = moveAction.ReadValue<Vector2>();

        // Move the vehicle forward/back along Local Z using the y component
        transform.Translate(Vector3.forward * Time.deltaTime * speed * moveInput.y);
        
        // Rotate around local Y (yaw) using the x componentS
        transform.Rotate(Vector3.up, Time.deltaTime * turnSpeed * moveInput.x);
    }
}
