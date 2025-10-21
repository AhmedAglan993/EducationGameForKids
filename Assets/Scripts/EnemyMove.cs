using UnityEngine;
using System.Collections;

public class EnemyMove : MonoBehaviour {

    public float moveSpeed = 2f;        // enemy move speed
    public GameObject[] myWaypoints;    // all waypoints
    private int myWaypointId = 0;       // used as index for My_Waypoints
    private Animator animator;
    public static bool Walking;

    void Start()
    {
        Walking = false;
        AgentWalking.isDead = false;
        animator = GetComponent<Animator>();
        animator.SetInteger("State", 0);

    }
    void EnemyMovement()
    {
        // if there isn't anything in My_Waypoints
        if (myWaypoints.Length != 0)
        {
            // if the enemy is close enough to waypoint, make it's new target the next waypoint
            if (Vector3.Distance(myWaypoints[myWaypointId].transform.position, transform.position) <= 2)
            {
                myWaypointId++;
            }

            if (myWaypointId >= myWaypoints.Length)
            {
                myWaypointId = 0;
            }

            // move towards waypoint
            Walking = true;

            transform.position = Vector3.MoveTowards(transform.position, myWaypoints[myWaypointId].transform.position, moveSpeed * Time.deltaTime);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (AgentWalking.moving && !AgentWalking.Win)
        {
            EnemyMovement();
            if (Walking)
            {
                animator.SetInteger("State", 2);
                if (myWaypoints[myWaypointId].transform.position.x < transform.position.x)
                {
                    animator.SetInteger("State", 3);

                }
            }
        }
        if (AgentWalking.isDead)
        {
            animator.SetInteger("State", 1);
        }
        if (!Walking)
        {
            animator.SetInteger("State", 0);

        }


    }
}
