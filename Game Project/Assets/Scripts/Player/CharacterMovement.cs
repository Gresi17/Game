using System;
using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    private float horizontal;
    private bool isFacingRight = true;
    private bool isGrounded;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator animator;
    [SerializeField] public float MoveSpeed = 5f;
    [SerializeField] public float jumpForce = 5f;
    [SerializeField] public Transform groundCheck;
    [SerializeField] public LayerMask CollisionBox;
    [SerializeField] public float groundCheckRadius = 0.2f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); //Gets the rigidbody2D, the character collisonbox
    }

    // Update is called once per frame
    void Update()
    {
        //Movement Related
        HorizontalMovement();
        Flip();
        Jump();

        //Animation Related
        AnimatiorController();
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, CollisionBox);  //Determines if the player is on the ground
    }

    private void HorizontalMovement() //Left Right movement
    {
        
        horizontal = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(horizontal * MoveSpeed, rb.linearVelocity.y);
    }

    private void Jump() //Jump and Variable Jump
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        if (Input.GetButtonUp("Jump") && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }
    }

    private void Flip() //Flip
    {
        if(isFacingRight && horizontal < 0f || !isFacingRight && horizontal > 0f)
        {
            isFacingRight = !isFacingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }

    private void AnimatiorController()
    {
        if (horizontal != 0)
        {
            animator.SetBool("isRunning", true);

        }
        else
        {
            animator.SetBool("isRunning", false);
        }

        animator.SetBool("grounded", isGrounded);

        animator.SetFloat("yVelocity", rb.linearVelocity.y);

        if (Input.GetButton("Fire1"))
        {
            animator.SetBool("isAttacking", true);
        }
    }

    private void stopAttack()
    {
        animator.SetBool("isAttacking", false);
    }
}
