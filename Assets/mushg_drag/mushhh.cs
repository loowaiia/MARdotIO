using UnityEngine;
using System.Collections;

public class mushhh : MonoBehaviour
{
    
    float lastposwheere;
    float imstuckbaging;

    SpriteRenderer spriteRenderer;
    Rigidbody2D monsterRb;
    bool isRight = false;
    
    void Start()
    {
        
        spriteRenderer = GetComponent<SpriteRenderer>();
        monsterRb = GetComponent<Rigidbody2D>();
    }

    

    void FixedUpdate()
    {
        Move();
        /*
        Vector2 dir = isRight ? Vector2.right : Vector2.left;
        Vector2 start = (Vector2)transform.position + dir * 0.25f;

        if (Physics2D.Raycast(start, dir, 0.1f, blockLayer))
        {
            isRight = !isRight;
            transform.position += (Vector3)(dir * -0.05f);
        }
        */

        if (Mathf.Abs(transform.position.x - lastposwheere) < .01f)
        {
            imstuckbaging += Time.fixedDeltaTime;
            if (imstuckbaging > .05f)
            {
                isRight = !isRight;
                imstuckbaging = 0f;
            }
        }
        else
        {
            imstuckbaging = 0f;
        }
        lastposwheere = transform.position.x;





    }

    void Move()
    {
        //Animator anim = GetComponent<Animator>();
        //anim.SetBool("isMoving", true);
        float direction = isRight ? 1f : -1f;
        monsterRb.linearVelocity = new Vector2(direction * 2f, monsterRb.linearVelocity.y);
    }












    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PWUP>().Grow();

            Destroy(gameObject);
        }
    }































































}
