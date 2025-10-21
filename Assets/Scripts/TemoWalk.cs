using UnityEngine;
using System.Collections;

public class TemoWalk : MonoBehaviour
{
    public Transform target;
    public static Animator animator;
    public UnityEngine.AI.NavMeshAgent myAgent;
    public float zOffset;
    // Use this for initialization
    void Start()
    {
        try
        {
            animator = GetComponent<Animator>();
        }
        catch (System.Exception)
        {

            throw;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (myAgent.velocity.x == 0)
        {
            animator.SetInteger("State", 0);

        }
        else if (myAgent.velocity.x > .5f && myAgent.remainingDistance > myAgent.radius)
        {
            animator.SetInteger("State", 1);
        }
        else if (myAgent.velocity.x < -.5f && myAgent.remainingDistance > myAgent.radius)
        {
            animator.SetInteger("State", 2);
        }
        else if (myAgent.velocity.z < -.5f && myAgent.remainingDistance > myAgent.radius)
        {
            animator.SetInteger("State", 3);
        }
        else if (myAgent.velocity.z > .5f && myAgent.remainingDistance > myAgent.radius)
        {
            animator.SetInteger("State", 4);
        }



    }
    void LateUpdate()
    {
        transform.localPosition = new Vector3(target.transform.localPosition.x, transform.localPosition.y, target.transform.localPosition.z);
    }
}
