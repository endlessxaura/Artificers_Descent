using UnityEngine;
using System.Collections;

[RequireComponent(typeof(MeshCollider))]
public class BSPMapGenerator : MonoBehaviour {
	/*Public Properties*/
	public BSPMeshGenerator meshGenerator;

	/*Private Propertes*/
	HilbertMapGenerator hilbertMap;

	// Use this for initialization
	void Start () {
		//Initializing the map
		hilbertMap = new HilbertMapGenerator();

		//For the individual squares...
		for (int x = 0; x < hilbertMap.map.Length; x++) {
			for (int y = 0; y < hilbertMap.map [x].Length; y++) {

				//Checking that the cell is viable
				if (!hilbertMap.map [x] [y].Equals("")) {

					//Creating a binary space map
					BSPMeshGenerator cellMap = Instantiate (meshGenerator);
					cellMap.cell = hilbertMap.map [x] [y];
					cellMap.transform.position = new Vector3 (cellMap.size * x, 0, cellMap.size * y);
					cellMap.MakeMap ();

					//Populating the binary space map

				}
			}
		}

		//Spawning objects
		GameObject [] spawnedObjects = GameObject.FindGameObjectsWithTag("Spawned Object");
		foreach (GameObject spawnedObject in spawnedObjects) {
			ObjectSpawner spawner = spawnedObject.GetComponent<ObjectSpawner> ();
			spawner.Spawn ();
		}
	}

	// Update is called once per frame
	void Update () {

	}
}
