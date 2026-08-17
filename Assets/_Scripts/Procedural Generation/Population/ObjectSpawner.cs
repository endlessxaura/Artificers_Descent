using UnityEngine;
using System.Collections;

public class ObjectSpawner : MonoBehaviour {
	/// <summary>
	/// Set ready to true when you want to spawn
	/// </summary>

	/*Public Properties*/
	public GameObject[] spawnedObjects;
	public int sizeX;
	public int sizeY;
	public bool moveUp;
	public bool rotate;
	public bool debug;
	[HideInInspector] public bool ready;
	[HideInInspector] public GameObject spawn;
	[HideInInspector] public bool spawned;

	/*Private Properties*/
	int objectIndex;

	// Use this for initialization
	public virtual void Start () {
		objectIndex = Random.Range (0, spawnedObjects.Length);
		spawn = Instantiate(spawnedObjects[Random.Range(0, spawnedObjects.Length)]);
		spawn.transform.position = transform.position;
		spawn.SetActive (false);
		spawned = false;
	}
	
	// Update is called once per frame
	public virtual void Update () {
		if (!spawned && (ready || debug)) {
			Spawn ();
		}
	}

	public virtual void Spawn(){
		//POST: spawns the object
		spawn.SetActive(true);
		spawned = true;
		if (moveUp) {
			Collider[] cols = spawn.GetComponents<Collider> ();
			float upDistance = 0;
			foreach (Collider col in cols) {
				if (!col.isTrigger) {
					Vector3 extents = col.bounds.extents;
					upDistance = extents.y;
				}
			}
			Vector3 newPos = spawn.transform.position;
			newPos.y += upDistance;
			spawn.transform.position = newPos;
		}
		if (rotate) {
			spawn.transform.Rotate (new Vector3 (0, Random.Range (0, 360), 0));
		}
	}
}
