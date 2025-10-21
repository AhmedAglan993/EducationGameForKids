using UnityEngine;
using System.Collections;

public class CoinBehavior : MonoBehaviour
{
    

    void OnTriggerEnter2D(Collider2D hit)
    {
        if (hit.gameObject.tag == "Player")
        {
        }
    }
}
