using UnityEngine;
using System.Collections;

public class Node : MonoBehaviour
{
    public static bool isHitted = false;
    public GameObject player;

    Rigidbody rb;
    void Start( )
    {

        
        rb = player.GetComponent<Rigidbody>();
    }
    void OnTriggerEnter(Collider hit)
    {
        if (hit.gameObject.tag == "Obstacles")

        {
            isHitted = true;


            Destroy(gameObject);
            rb.linearVelocity = Vector2.zero;
            
        }
       


    }
    void OnTriggerExit(Collider hit)
    {
        if (hit.gameObject.tag == "Obstacles")
        {
            isHitted = true;

        }
    }
}
