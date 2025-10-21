using UnityEngine;
using System.Collections;

public class BackGroundScroll : MonoBehaviour
{
    void Update()
    {
        gameObject.GetComponent<Renderer>().material.mainTextureOffset = new Vector2(Time.time * .09f * BuildingMove.SkySpeed, 0f);
    }
}