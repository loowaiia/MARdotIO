using UnityEngine;

public class GDcheck : MonoBehaviour
{
    void Update()
    {
        
        
        Collider2D hit = Physics2D.OverlapBox(
            transform.position,
            new Vector2(.5f, .3f), 0);

        if (hit != null)
        {

            monstrer_controler monster = hit.GetComponent<monstrer_controler>();

            //Debug.Log(hit.name);
            if (monster != null)
            {
                //Debug.Log("mon");
                monster.Die();
            }
        }
    }

    
}