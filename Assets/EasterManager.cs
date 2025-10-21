using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EasterManager : MonoBehaviour
{
    Vector3 startPos;
    bool Collided;
    // Use this for initialization
    public bool Stop;
    bool StartedNextStep;
    void Start()
    {
        Collided = false;
        Moving = false;
        Stop = true;
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (!StartedNextStep)
        {
            if (LearnToCountManager.THIS.NextQuistion)
            {
                transform.position = startPos;

            }
        }
    }
    private void OnMouseDrag()
    {
        if (Stop)
        {
            Moving = false;
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0f;
            transform.position = mousePos;
        }
    }
    bool Moving;
    private void OnMouseUp()
    {
        if (!Moving)
        {
            if (!Collided)
            {
                StartCoroutine(Move());
                Stop = false;
            }
            Moving = true;
        }
    }
  
    IEnumerator Move()
    {
        float t = 0;
        // Debug.Log("Stop");
        while (t < 1.0f)
        {
            t += Time.deltaTime / 1.8f;
            transform.position = Vector3.Lerp(transform.position, startPos, t);
            yield return 0;
        }

        if ((transform.position == startPos))
        {
            Stop = true;
            StartedNextStep = true;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "CountingArea")
        {
            LearnToCountManager.THIS.counter += 1;
            Debug.Log("Counter: " + LearnToCountManager.THIS.counter);
            Collided = true;
            Stop = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "CountingArea")
        {
            LearnToCountManager.THIS.counter -= 1;
            if (LearnToCountManager.THIS.counter < 0)
            {
                LearnToCountManager.THIS.counter = 0;
            }
            Debug.Log("Counter: " + LearnToCountManager.THIS.counter);
            Collided = false;
        }
    }


}
