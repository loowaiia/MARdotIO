using UnityEngine;
using System.Collections;

public class wa1 : MonoBehaviour
{
    public Sprite emptySprite;
    public GameObject OBJprepab;

    bool used = false;
    bool isBouncing;

    SpriteRenderer sr;

    Vector3 startPos;

    public float bounceHeight = 0.2f;
    public float bounceSpeed = 10f;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        startPos = transform.localPosition;
    }

    public void Hit()
    {
        if (used || isBouncing)
            return;

        used = true;

        StartCoroutine(Bounce());

        Instantiate(OBJprepab,
            transform.position + Vector3.up * 0.8f,
            Quaternion.identity);

        sr.sprite = emptySprite;
    }

    IEnumerator Bounce()
    {
        isBouncing = true;

        Vector3 upPos = startPos + Vector3.up * bounceHeight;

        while (Vector3.Distance(transform.localPosition, upPos) > 0.001f)
        {
            transform.localPosition = Vector3.MoveTowards(
                transform.localPosition,
                upPos,
                bounceSpeed * Time.deltaTime);

            yield return null;
        }

        while (Vector3.Distance(transform.localPosition, startPos) > 0.001f)
        {
            transform.localPosition = Vector3.MoveTowards(
                transform.localPosition,
                startPos,
                bounceSpeed * Time.deltaTime);

            yield return null;
        }

        transform.localPosition = startPos;
        isBouncing = false;
    }
}