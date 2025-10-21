using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Items : MonoBehaviour
{
    public int Counter = 0;
    public int itemId = 0;
    Vector3 startPos;
    bool Collided;
    public bool Stop;
    // Use this for initialization
    void Start()
    {
        Collided = false;
        Moving = false;
        startPos = transform.position;
    }
    bool StartedNextStep;
    // Update is called once per frame
    void Update()
    {
        if (!StartedNextStep)
        {
            if (PizzaCounterManager.THIS.nextQuestion)
            {
                transform.position = startPos;

            }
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

    private void OnMouseDrag()
    {
        Stop = false;
        Moving = false;
        //StartedNextStep = false;
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = transform.position.z;
        transform.position = mousePos;
    }
    private void OnMouseDown()
    {

        Debug.Log(itemId);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "PizzaArea")
        {
            Debug.Log("Triggered");
            if (gameObject.tag == "item1")
            {
                PizzaCounterManager.THIS.firstCounter += 1;
                Debug.Log("Counter 1: " + PizzaCounterManager.THIS.firstCounter);
            }
            else if (gameObject.tag == "item2")
            {
                PizzaCounterManager.THIS.secondCounter += 1;
                Debug.Log("Counter 2: " + PizzaCounterManager.THIS.secondCounter);
            }
            Collided = true;

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "PizzaArea")
        {
            if (gameObject.tag == "item1")
            {
                PizzaCounterManager.THIS.firstCounter -= 1;
                Debug.Log("Counter 1: " + PizzaCounterManager.THIS.firstCounter);
            }
            else if (gameObject.tag == "item2")
            {
                PizzaCounterManager.THIS.secondCounter -= 1;
                Debug.Log("Counter 2: " + PizzaCounterManager.THIS.secondCounter);
            }
            Collided = false;
        }
    }
}
