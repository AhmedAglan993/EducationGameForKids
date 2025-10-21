using UnityEngine;
using System.Collections;

public class cameraControl : MonoBehaviour
{
    public GameObject CameraObj;
    // Use this for initialization
    void Start()
    {
        //   CameraObj = GameObject.FindGameObjectWithTag("MainCamera");
    }

    // Update is called once per frame
    void Update()
    {
        CameraObj.transform.position = new Vector3(transform.position.x , 0, CameraObj.transform.position.z);
    }
}
