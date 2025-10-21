using UnityEngine;
using System.Collections;

public class SampleNavigation : MonoBehaviour {
    public Transform target;
    UnityEngine.AI.NavMeshAgent agent;
	// Use this for initialization
	void Start () {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
	}
	
	// Update is called once per frame
	void Update () {
        Vector2 mouspos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        if(Input.GetMouseButton(0))
        agent.SetDestination(target.position);
	}
}
