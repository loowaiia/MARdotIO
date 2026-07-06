using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class movemanayplayer : MonoBehaviour
{
    
    
    public bool canMove = true;
    public bool fakeanimeskill = false;
    
    
    Rigidbody2D rb;
    Vector2 moveInput;
    Animator anim;
    public Transform gdck;
    SpriteRenderer sr;

    public float speed = 10f;

    public float jumpPower = 17f;

    public LayerMask groundLayer;

    [SerializeField] private Transform Head_;
    [SerializeField] private LayerMask blockLayer;


    

    bool isGrounded = true;


    bool IsGround()
    {
        return Physics2D.Raycast(gdck.position, Vector2.down, 0.1f, groundLayer );
    }


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (canMove == false)
        {
            return;
        }
        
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
        if (transform.position.y < -10f)
        {
            gameObject.GetComponent<PWUP>().hit();
        }
        
        
        
        if (canMove == false)
        {
            if (fakeanimeskill == true)
            {
                anim.SetFloat("SPEED", 1f);
                
            }
            return;
        }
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
        if (canMove == false)
        {
            if (fakeanimeskill == true)
            {
                anim.SetFloat("SPEED", 1f);
                
            }
            return;
        }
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