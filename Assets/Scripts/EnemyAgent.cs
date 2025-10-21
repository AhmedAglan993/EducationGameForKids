using UnityEngine;
using System.Collections;
public class EnemyAgent : MonoBehaviour
{
    public Transform player;
    private UnityEngine.AI.NavMeshAgent agent;
    private int PlayerTransformId;
    // Use this for initialization    
    void Start()
    {
        try
        {
            agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        }
        catch (System.Exception)
        {
            throw;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (AgentWalking.moving && !AgentWalking.Win && !AgentWalking.isDead)
        {
            StartCoroutine(WaitForPlayer());
            // AgentWalking.moving = false;
        }
        if (AgentWalking.isDead || AgentWalking.Win)
        {
            agent.Stop();
        }
    }
    IEnumerator WaitForPlayer()
    {
        yield return new WaitForSeconds(2f);
        agent.destination = player.position;
    }
}