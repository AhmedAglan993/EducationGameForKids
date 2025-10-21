using UnityEngine;
using System.Collections;

public class EnemyMovements : MonoBehaviour {
    public GameObject target;
    private UnityEngine.AI.NavMeshAgent agent;
	// Use this for initialization
	void Start () {

        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
	}
	
	// Update is called once per frame
	void Update () {
        agent.SetDestination(agent.transform.position);
	}
}
