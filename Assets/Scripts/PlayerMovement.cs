using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;
    private float moveSpeed = 5f;
    private float jumpForce = 5f;
    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction jumpAction;
    private Vector2 moveInput;
    private bool isGrounded = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();
        moveAction = playerInput.actions["Move"];
        jumpAction = playerInput.actions["Jump"];
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(moveAction != null)
        {
            moveInput = moveAction.ReadValue<Vector2>();
        }

        // Fires ONCE when the key is first pressed
        if(Input.GetKeyDown(KeyCode.Space))
        {
            // Jump()
        }

        // Fires Every Frame while held
        if(Input.GetKey(KeyCode.W))
        {
            // MoveForward()
        }

        // Fires when key is released
        if(Input.GetKeyUp(KeyCode.Space))
        {
            // Release
        }
        
        float moving = Input.GetAxis("Horizontal");

        if(Input.GetMouseButton(0))
        {
            /// Fire()
        }
    }

    void FixedUpdate()
    {
        Vector3 move = new Vector3(moveInput.x, 0f, moveInput.y);
        rb.AddForce(move * moveSpeed, ForceMode.Acceleration);
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if(!isGrounded) return;
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        isGrounded = false;
    }

    private void OnEnable()
    {
        jumpAction.performed += OnJump;
    }

    private void OnDisable()
    {
        jumpAction.performed -= OnJump;
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Collided with:" + collision.gameObject.name);
        if(collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    
    }

    void OnTriggerEnter(Collider other)
    {
        other.CompareTag("Player");
    }

    // public void OnJump(InputValue value)
    // {
    //     rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    // }
}
