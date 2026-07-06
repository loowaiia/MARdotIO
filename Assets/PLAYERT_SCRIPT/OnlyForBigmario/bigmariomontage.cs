using UnityEngine;
using UnityEngine.InputSystem;

public class bigmariomontage : MonoBehaviour
{
    Rigidbody2D rb;
    Vector2 moveInput;
    Animator anim;

    SpriteRenderer sr;

    public float speed = 10f;

    public float jumpPower = 17f;

    public LayerMask groundLayer;

    [SerializeField] private Transform Head_;
    [SerializeField] private LayerMask blockLayer;
    

    bool isGrounded = true;


    bool IsGround()
    {
        return Physics2D.Raycast(transform.position, Vector2.down, 1.0f, groundLayer);
    }


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded == true)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
            isGrounded = false;
        }
    }



    void Update()
    {
        anim.SetFloat("SPEED", Mathf.Abs(moveInput.x));
        
        if (moveInput.x > 0)
        {
            sr.flipX = false;
        }
        else if (moveInput.x < 0)
        {
            sr.flipX = true;
        }

        isGrounded = IsGround();
        
        anim.SetBool("GROUD", isGrounded);


        
    }



    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * speed, rb.linearVelocity.y);

        if (rb.linearVelocity.y <= 0)
            return;

        Collider2D hit = Physics2D.OverlapCircle(
            Head_.position,
            0.08f,
            blockLayer);

        if (hit != null)
        {
            block brick = hit.GetComponent<block>();

            if (brick != null)
            {
                brick.Hit();
            }

            wa1 question = hit.GetComponent<wa1>();

            if (question != null)
            {
                question.Hit();
            }
        }
    }
}