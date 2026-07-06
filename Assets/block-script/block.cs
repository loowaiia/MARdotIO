using UnityEngine;
using System.Collections;

public class block : MonoBehaviour
{
    Vector3 startPos;
    bool isBouncing;

    public float bounceHeight = 0.2f;
    public float bounceSpeed = 10f;

    void Awake()
    {
        startPos = transform.localPosition;
    }

    public void Hit()
    {
        if (!isBouncing)
            StartCoroutine(Bounce());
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