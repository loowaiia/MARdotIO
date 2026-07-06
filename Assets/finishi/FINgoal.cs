using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class FINgoal : MonoBehaviour
{
    

    public Transform rock;
    public Transform flagBottom;

    public GameObject clearcanvas;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            StartCoroutine(Clear(collision.gameObject));
            
        }
    }

    IEnumerator Clear(GameObject player)
    {
        var move = player.GetComponent<movemanayplayer>();
        move.canMove = false;
        

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;
        /*
        while (player.transform.position.y > flagBottom.position.y)
        {
            player.transform.position = Vector2.MoveTowards(player.transform.position,flagBottom.position,3f * Time.deltaTime);

            yield return null;
        }   
        rb.gravityScale = 1;
        player.transform.position += Vector3.right * 0.8f;
        while (Vector2.Distance(player.transform.position, rock.position) > 0.1f)
        {
            player.transform.position = Vector2.MoveTowards(
                player.transform.position,
                rock.position,
                2f * Time.deltaTime);

            yield return null;
        }
        */
        
        while (player.transform.position.y > flagBottom.position.y)
        {
            rb.linearVelocity = new Vector2(0f, -2f);
            yield return null;
        }

        rb.gravityScale = 1;

        
        move.fakeanimeskill = true;
        while (player.transform.position.x < rock.position.x)
        {
            rb.linearVelocity = new Vector2(2f, rb.linearVelocity.y);
            yield return null;
        }

        rb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(1f);
        clearcanvas.SetActive(true);
        yield return new WaitForSeconds(1f);
        Application.Quit();
    }
}
