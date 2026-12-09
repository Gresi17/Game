using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    private float horizontal;
    public float MoveSpeed = 5f;
    public float jumpForce = 5f;
    public float groundCheckRadius = 0.2f;
    private bool isFacingRight = true;
    public bool isGrounded;
    [SerializeField] public Transform groundCheck;
    [SerializeField] public LayerMask CollisionBox;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); //Gets the rigidbody2D, the character collisonbox
    }

    // Update is called once per frame
    void Update()
    {
        horizontal = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(horizontal * MoveSpeed, rb.linearVelocity.y);
        

        Flip();
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        if(Input.GetKeyUp(KeyCode.Space) && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }

        if (horizontal != 0)
        {
            animator.SetBool("isRunning", true);

        } else
        {
            animator.SetBool("isRunning", false);
        }
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, CollisionBox);  //Determines if the player is on the ground
    }

    private void Flip()
    {
        if(isFacingRight && horizontal < 0f || !isFacingRight && horizontal > 0f)
        {
            isFacingRight = !isFacingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }
}
