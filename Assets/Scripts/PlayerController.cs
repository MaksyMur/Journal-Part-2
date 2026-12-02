using UnityEngine;
using UnityEngine.InputSystem;
using System;

public enum CharacterState
{
    idle, walking, jumping, falling, dead
   
}


public class PlayerController : MonoBehaviour
{
    
    private FacingDirection facingDirection = FacingDirection.left;// Variable to track the current facing direction of the player
    public CharacterState CurrentState { get; private set; } 

    public Action OnStateChanged; // Event to notify when the character state changes
    public float moveSpeed = 5f;

    



    
    public float apexHeight = 3f; // Height at which the player reaches the apex of the jump
    public float apexTime = 0.5f; // Time it takes for the player to reach the apex of the jump
    private float terminalVelocity; // Maximum downward speed of the player
    private bool isJumping = false; // Variable to track if the player is currently jumping
    private float jumpForce;
    private float gravity;

    private Rigidbody2D rb;

    public Vector2 groundCheckSize; // Size of the box used for ground checking
    public Vector2 groundCheckOffset; // Offset of the box used for ground checking relative to the player's position

    public float terminalSpeed = 10f;

    public float coyoteTime = 0.3f; //how much extra time the player has to jump
    private float coyoteTimeCounter = 0f; //how much of that time is currently remaining



    public enum FacingDirection
    {
        left, right
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.gravityScale = 0f;

        gravity = -2 * apexHeight / Mathf.Pow(apexTime, 2);
        jumpForce = 2 * apexHeight / apexTime;

        ChangeState(CharacterState.idle); // Set the initial state to idle
    }

    void Update()
    {
        if (CurrentState == CharacterState.dead) return; // If the player is dead, do not process input
        
        Vector2 playerInput = new Vector2();


    if (Keyboard.current.aKey.isPressed)
    {
        playerInput.x += -1;
        facingDirection = FacingDirection.left; // Update facing direction when moving left
    }

    if (Keyboard.current.dKey.isPressed)
    {
        playerInput.x += 1;
        facingDirection = FacingDirection.right; // Update facing direction when moving right
    }

    if (Keyboard.current.wKey.wasPressedThisFrame)
    {
        playerInput.y = 1;
    }

        MovementUpdate(playerInput);
        UpdateCharacterState();
        
    }

    public void MovementUpdate(Vector2 playerInput)
{
    rb.linearVelocity = new Vector2(
        playerInput.x * moveSpeed,
        rb.linearVelocity.y
    );

//Coyote Time
    if (IsGrounded() && rb.linearVelocity.y <= 0 && !isJumping)
    {
        coyoteTimeCounter = coyoteTime;
    }
    else
    {
        coyoteTimeCounter -= Time.deltaTime;
    }

    if (playerInput.y > 0 && coyoteTimeCounter > 0)
    {
        isJumping = true;
        coyoteTimeCounter = 0f;
    }

    //Limit the maximum falling speed
    if (rb.linearVelocity.y < -terminalSpeed)
    {
        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            -terminalSpeed
        );
    }
}

    public bool IsWalking()
    {
        // Check if the absolute value of the horizontal velocity is greater than a small threshold to determine if the player is walking
        //return Mathf.Abs(rb.linearVelocity.x) > 0.01f;
        return CurrentState == CharacterState.walking;
        
    }

    public bool IsJumping()
    {
        return isJumping;
    }

    public bool IsGrounded()
    {
        //Calculate the position to check for ground based on the player's position and the ground check offset
       Vector2 checkPosition = (Vector2)transform.position + groundCheckOffset;

    //Perform an overlap box check at the calculated position with the specified size to determine if the player is grounded
    Collider2D[] results = Physics2D.OverlapBoxAll(checkPosition, groundCheckSize, 0f);

    //Iterate through the results of the overlap check to see if any of the colliders belong to the ground tilemap
    foreach (Collider2D other in results)
    {
        if (other.gameObject.name == "GroundTilemap")
        {
            return true;
        }
    }

    return false;
    }

    public FacingDirection GetFacingDirection()
    {
        if (rb.linearVelocity.x < -0.01f) 
    {
        facingDirection = FacingDirection.left;
    }
    else if (rb.linearVelocity.x > 0.01f)
    {
        facingDirection = FacingDirection.right;
    }
        return facingDirection;
    }

    private void UpdateCharacterState()
    {
        if (CurrentState == CharacterState.dead)
        return;

    if (isJumping || rb.linearVelocity.y > 0.01f)
    {
        ChangeState(CharacterState.jumping);
    }
    else if (!IsGrounded())
    {
        ChangeState(CharacterState.falling);
    }
    else if (Mathf.Abs(rb.linearVelocity.x) > 0.01f)
    {
        ChangeState(CharacterState.walking);
    }
    else
    {
        ChangeState(CharacterState.idle);
    }
    }

    private void FixedUpdate()
    {
    if (CurrentState == CharacterState.dead)
        return;

    if (isJumping)
    {
        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            jumpForce
        );

        isJumping = false;
    }
    else if (!IsGrounded() || rb.linearVelocity.y > 0)
    {
        rb.linearVelocity += Vector2.up * gravity * Time.fixedDeltaTime;
    }

    if (rb.linearVelocity.y < -terminalSpeed)
    {
        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            -terminalSpeed
        );
    }
    }

    private void ChangeState(CharacterState State) // Method to change the current state of the player
    {
        if (CurrentState == State) return;

       CurrentState = State;
       OnStateChanged?.Invoke();

    }

    private void OnDrawGizmosSelected()
{
    Gizmos.color = Color.green;

    Vector2 checkPosition = (Vector2)transform.position + groundCheckOffset; 

    Gizmos.DrawWireCube(checkPosition, groundCheckSize);
}

}
