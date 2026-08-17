using UnityEngine;
using System.Collections;

public class ProceduralEnemyVolume : MonoBehaviour {
	//Public Properties
	public Vector3 bottomLeft;
	public Vector3 bottomRight;
	public Vector3 topLeft;
	public Vector3 topRight;
	public ObjectSpawner[] enemies;

	//Private Properties

	// Use this for initialization
	void Start () {

	}

	// Update is called once per frame
	void Update () {

	}

	//Accessors
	public Vector2 GetSize(){
		return new Vector2 (Mathf.Abs (topLeft.x - bottomLeft.x), Mathf.Abs (topLeft.z - bottomLeft.z));
	}

	public Vector3 GetCenter(){
		return new Vector3 (GetSize ().x / 2, bottomLeft.y, GetSize ().y / 2);
	}
}
