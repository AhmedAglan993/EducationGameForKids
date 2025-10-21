using UnityEngine;
using System.Collections;

public class EnemyWalk : MonoBehaviour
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
            animator.SetInteger("State", 0);
        }
        catch (System.Exception)
        {
            throw;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if (AgentWalking.isDead)
        {
            animator.SetInteger("State", 1);
        }
        else if (AgentWalking.Win)
        {
            animator.SetInteger("State", 0);
        }

        else if (myAgent.velocity.x > 0f)
        {
            animator.SetInteger("State", 2);
        }
        else if (myAgent.velocity.x < 0f)
        {
            animator.SetInteger("State", 3);
        }
    }
    void LateUpdate()
    {
        transform.localPosition = new Vector3(target.transform.localPosition.x, transform.localPosition.y, target.transform.localPosition.z);
    }
}
