using UnityEngine;
using System.Collections;

public class ProceduralObjectVolume : MonoBehaviour {
	//Public Properties
	public Vector3 bottomLeft;
	public Vector3 bottomRight;
	public Vector3 topLeft;
	public Vector3 topRight;
	public ObjectSpawner[] objects;

	//Private Properties

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	//Accessors
	public Vector2 GetSize(){
		return new Vector2 (Mathf.Abs (topLeft.y - bottomLeft.y), Mathf.Abs (topLeft.x - bottomLeft.x));
	}
}
