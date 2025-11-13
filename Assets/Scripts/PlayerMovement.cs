using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpHeight = 2f;
    public float gravity = 20f;

    private CharacterController characterController;
    private Vector3 moveVector;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    void Update()
    {
        HandleMovement();
        HandleJump();
        ApplyGravity();
        
        characterController.Move(moveVector * Time.deltaTime);
    }

    void HandleMovement()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        Vector3 moveDirection = new Vector3(horizontalInput, 0f, verticalInput);
        moveDirection = transform.TransformDirection(moveDirection);
        moveDirection.Normalize();

        moveVector.x = moveDirection.x * moveSpeed;
        moveVector.z = moveDirection.z * moveSpeed;
    }

    void HandleJump()
    {
        if (characterController.isGrounded && Input.GetButtonDown("Jump"))
        {
            moveVector.y = jumpHeight;
        }
    }

    void ApplyGravity()
    {
        if (!characterController.isGrounded)
        {
            moveVector.y -= gravity * Time.deltaTime;
        }
        else if (moveVector.y < 0)
        {
            moveVector.y = -0.5f;
        }
    }
}
