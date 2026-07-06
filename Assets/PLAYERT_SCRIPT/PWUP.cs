using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PWUP : MonoBehaviour
{
    public Animator animator;

    public RuntimeAnimatorController smallController;
    public RuntimeAnimatorController bigController;
    public GameObject gameOverImage;
    
    SpriteRenderer spriteRenderer;
    public Transform gdcheck;
    public Transform headcheck;

    bool nohitreturntobase;

    CapsuleCollider2D col;

    bool isBig;

    void Awake()
    {
        col = GetComponent<CapsuleCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Grow()
    {
        if (isBig) return;

        isBig = true;

        


        animator.runtimeAnimatorController = bigController;

        
        col.size = new Vector2(1f, 2f);
        col.offset = new Vector2(0f, 0f);

        gdcheck.localPosition = new Vector2(0f, -1f);
        headcheck.localPosition = new Vector2(0f, 1.125f);
    }

    public void hit()
    {
        //if (!isBig) return; //this is gmae over u know wa .
        if (isBig)
        {
            isBig = false;
            animator.runtimeAnimatorController = smallController;
            col.size = new Vector2(0.75f, 1f);
            col.offset = new Vector2(0f, 0f);
            gdcheck.localPosition = new Vector2(0f, -.5f);
            headcheck.localPosition = new Vector2(0f, .5f);

            StartCoroutine(hold());

            return;
        }
        if (isBig == false)
        {
            //GameManager.instance.GameOver();
            if (nohitreturntobase == false)
            {
                Debug.Log("Game Over");
                gameOverImage.SetActive(true);
                StartCoroutine(WaitForSeconds(1f));
                
                
                return;
            }
        }
    }

    
    IEnumerator WaitForSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        gameOverImage.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    }
    
    IEnumerator hold()
    {
        nohitreturntobase = true;
        Physics2D.IgnoreLayerCollision(
            LayerMask.NameToLayer("player1"),
            LayerMask.NameToLayer("enemy1"),
            true
        );
        spriteRenderer.enabled = false;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.enabled = true;
        yield return new WaitForSeconds(.1f);
        spriteRenderer.enabled = false;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.enabled = true;
        yield return new WaitForSeconds(.1f);
        spriteRenderer.enabled = false;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.enabled = true;
        yield return new WaitForSeconds(.1f);
        spriteRenderer.enabled = false;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.enabled = true;
        yield return new WaitForSeconds(.1f);
        spriteRenderer.enabled = false;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.enabled = true;
        yield return new WaitForSeconds(.1f);
        spriteRenderer.enabled = false;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.enabled = true;
        yield return new WaitForSeconds(.1f);

        Physics2D.IgnoreLayerCollision(
            LayerMask.NameToLayer("player1"),
            LayerMask.NameToLayer("enemy1"),
            false
        );
        nohitreturntobase = false;
    }
}