using UnityEngine;
using System.Collections;

public class monstrer_controler : MonoBehaviour
{
    

    

    public Sprite dead;

    public LayerMask blockLayer;

    bool isRight = false;
    
    SpriteRenderer spriteRenderer;
    Rigidbody2D monsterRb;

    Collider2D col;

    float lastposwheere;
    float imstuckbaging;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        monsterRb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        
        StartCoroutine(FlipRoutine());
        //InvokeRepeating("Flip", flipTime, flipTime); 

        lastposwheere = transform.position.x;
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

    IEnumerator FlipRoutine()
    {
        while (true)
        {
            spriteRenderer.flipX = !spriteRenderer.flipX; 
            yield return new WaitForSeconds(0.25f);
        }
    }

/*
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") ||
            collision.gameObject.CompareTag("Enemy"))
        {
            isRight = !isRight;
            
        }
    }


*/


    public void Die()
    {
        col.enabled = false;

        spriteRenderer.sprite = dead;

        Destroy(gameObject, 0.1f);
    }


    /*
    IEnumerator hold()
    {
        yield return new WaitForSeconds(2f);

        
    }
    */
    
    
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("checkmate");
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y < -0.5f)
                {
                    Debug.Log("strikefromabove");
                    return;
                }
                else
                {
                    collision.gameObject.GetComponent<PWUP>().hit();
                    
                }
            }
        }
    }

}