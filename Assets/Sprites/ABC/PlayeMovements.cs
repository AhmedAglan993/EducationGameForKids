using UnityEngine;
using System.Collections;

public class PlayeMovements : MonoBehaviour
{
    private CharacterController controller;
    private float speed = 10.0f;
    Vector3 moveController;
    private float verticalVelocity = 0.0f;
    private float gravity = 12.0f;
    private float animationDuration = 2.0f;
    public bool isDead = false;
    private int adCounter = 0;
    private float JumpFprce = 5.5f;
    // Use this for initialization
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {

        if (isDead)
        {
            return;
        }
        if (Time.time < animationDuration)
        {
            controller.Move(Vector3.forward * Time.deltaTime * speed);
            return;
        }




        if (controller.isGrounded)
        {

            verticalVelocity = -gravity * Time.deltaTime;
            if (Input.GetMouseButtonDown(0))
            {
                verticalVelocity = JumpFprce;
            }

        }
        else
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }
        moveController = Vector3.zero;
        //     moveController.x = Input.acceleration.x *speed;
        moveController.x = Input.GetAxisRaw("Horizontal") * speed;



        moveController.y = verticalVelocity;


        //    moveController.z = Input.acceleration.z* speed*-1 ;
        //  moveController.z = speed;
        controller.Move(moveController * Time.deltaTime);
    }

    public void setSpeed(float modifire)
    {
        speed = 10 + modifire;
    }
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.tag == "Enemy")
            //   Death();
            adCounter++;

    }
    /* private void Death()
     {
         isDead = true;
         GetComponent<EnlessScore>().OnDeath();

     }*/
}
