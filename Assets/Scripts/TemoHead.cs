using UnityEngine;
using System.Collections;

public class TemoHead : MonoBehaviour
{
    public GameObject Temo;


    void OnMouseDown()

    {
        Temo.transform.position = Vector2.Lerp(Temo.transform.position, new Vector2(Temo.transform.position.x, Temo.transform.position.y + 1), .1f);
    }
}
