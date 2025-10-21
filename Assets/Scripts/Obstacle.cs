using UnityEngine;
using System.Collections;

public class Obstacle : MonoBehaviour {
	public float speed = 0;
	public float switchTime = 2;
	// Use this for initialization
	void Start () {
		GetComponent<Rigidbody2D>().linearVelocity = Vector2.up * speed;
		InvokeRepeating ("switch", 0, switchTime);
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void Switch(){
		GetComponent<Rigidbody2D> ().linearVelocity *= -1;
	}
}
