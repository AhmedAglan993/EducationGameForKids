using UnityEngine;
using System.Collections;

public class CameraController : MonoBehaviour
{
    private Transform lookAT;
    private Vector3 startOffset;
    Vector3 moveVector;
    private float transition = 0.0f;
    private float animationDuration = 2.0f;
    private Vector3 animationOffset = new Vector3(0, 5, 5);
    // Use this for initialization
    void Start()
    {
        lookAT = GameObject.FindGameObjectWithTag("Holder").transform;
        startOffset = transform.position - lookAT.position;
    }
    // Update is called once per frame
    void Update()
    {
        moveVector = lookAT.position + startOffset;
        moveVector.x = 42.1f;
        moveVector.y = Mathf.Clamp(moveVector.y, 1, .5f);
        if (transition > 1)
        {
            transform.position = moveVector;
        }
        else
        {
            transition += Time.deltaTime * 1 / animationDuration;
            transform.position = Vector3.Lerp(moveVector + animationOffset, moveVector, 2 * transition);
        }
    }
}