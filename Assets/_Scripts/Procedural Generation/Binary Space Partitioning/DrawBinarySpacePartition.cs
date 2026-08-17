using UnityEngine;
using System.Collections;

public class DrawBinarySpacePartition : MonoBehaviour {
	/*Private Properties*/
	string randomCell;
	BinarySpacePartitioner binarySpace;

	// Use this for initialization
	void Start () {
		randomCell = Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString ();
		binarySpace = new BinarySpacePartitioner (randomCell);
	}

	// Update is called once per frame
	void Update () {
		if (Input.GetKeyDown (KeyCode.Mouse0)) {
			randomCell = Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString ();
			binarySpace.cell = randomCell;
			binarySpace.ConstructGrid ();
		}
	}

	void OnDrawGizmos(){
		//POST: draws the cellularAutomata

		//Ending if we've exited
		if (binarySpace == null) {
			return;
		}

		//Printing
		for (int x = 0; x < binarySpace.grid.Length; x++) {
			for (int y = 0; y < binarySpace.grid [x].Length; y++) {
				//Determining color
				if (binarySpace.grid [x] [y]) {
					Gizmos.color = Color.white;
				} else {
					Gizmos.color = Color.black;
				}

				//Drawing cell
				Gizmos.DrawCube (new Vector3 (x * 1.01f, y * 1.01f), Vector3.one);
			}
		}
	}
}
