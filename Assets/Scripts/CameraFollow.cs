using UnityEngine;
using System.Collections;

public class CameraFollow : MonoBehaviour
{

    private BoxCollider2D groundCollider;
    private float groundHorizontalLength;
    public Transform target;
    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = new Vector3(target.position.x + 2,
            transform.position.y,
            transform.position.z);
    }

}
