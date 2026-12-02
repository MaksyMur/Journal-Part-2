using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerVisuals : MonoBehaviour
{
    public Animator animator;
    public SpriteRenderer bodyRenderer;
    public PlayerController playerController;



    // private readonly int isWalkingHash = Animator.StringToHash("IsWalking");
    // private readonly int isGroundedHash = Animator.StringToHash("IsGrounded");
    // private readonly int dieHash = Animator.StringToHash("Die");

    private readonly int idleStateHash = Animator.StringToHash("Idle");
    private readonly int walkingStateHash = Animator.StringToHash("Walking");
    private readonly int jumpingStateHash = Animator.StringToHash("Jumping");
    private readonly int fallingStateHash = Animator.StringToHash("Falling");
    private readonly int deathStateHash = Animator.StringToHash("Death");

    private void OnEnable()
    {
        playerController.OnStateChanged += UpdateAnimationState; // Subscribe to the OnStateChange event when the script is enabled
    }

    void Update()
    {
        // if(Keyboard.current.rKey.wasPressedThisFrame)
        // {
        //     animator.SetTrigger(dieHash);
        // }

        // animator.SetBool(isWalkingHash, playerController.IsWalking());
        // animator.SetBool(isGroundedHash, playerController.IsGrounded());

        switch (playerController.GetFacingDirection())
        {
            case PlayerController.FacingDirection.left:
                bodyRenderer.flipX = true;
                break;
            case PlayerController.FacingDirection.right:
                bodyRenderer.flipX = false;
                break;
        }
    }


    private void UpdateAnimationState()
    {
        switch (playerController.CurrentState)
        {
            case CharacterState.idle:
            animator.Play(idleStateHash);
                break;
            case CharacterState.walking:
                animator.Play(walkingStateHash);
                break;
            case CharacterState.jumping:
                animator.Play(jumpingStateHash);
                break;
            case CharacterState.falling:
                animator.Play(fallingStateHash);
                break;
            case CharacterState.dead:
                animator.Play(deathStateHash);
                break;
        }
        Debug.Log($"Animation state updated to: {playerController.CurrentState}");
    }

    private void OnDisable()
    {
        playerController.OnStateChanged -= UpdateAnimationState; // Unsubscribe from the OnStateChange event when the script is disabled
    }
}
